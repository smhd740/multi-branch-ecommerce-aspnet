using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using WP2_PROJECT.Marketing_BY_Ammar_ALZoubi;

namespace WP2_PROJECT.Marketing_BY_Ammar_ALZoubi
{
    public partial class CustomerOffers : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["STORE_DBConnectionString"].ConnectionString;

        private int CustomerId
        {
            get { return ViewState["CustomerId"] != null ? (int)ViewState["CustomerId"] : 0; }
            set { ViewState["CustomerId"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // التحقق من Session
                if (Session["Username"] == null)
                {
                    Response.Redirect("~/login.aspx");
                    return;
                }

                // التحقق من QueryString
                if (Request.QueryString["CustomerID"] != null || Request.QueryString["id"] != null)
                {
                    string customerIdParam = Request.QueryString["CustomerID"] ?? Request.QueryString["id"];

                    if (int.TryParse(customerIdParam, out int customerId))
                    {
                        CustomerId = customerId;
                        LoadCustomerInfo();
                        LoadCustomerOffers();
                    }
                    else
                    {
                        ShowMessage("Invalid Customer ID format", "danger");
                        Response.Redirect("AssignOfferToCustomer.aspx");
                    }
                }
                else
                {
                    ShowMessage("Customer ID is required", "danger");
                    Response.Redirect("AssignOfferToCustomer.aspx");
                }
            }
        }

        // دالة لتحميل معلومات العميل
        private void LoadCustomerInfo()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT 
                            p.firstName + ' ' + p.lastName AS FullName,
                            ISNULL(p.email, 'N/A') AS Email,
                            ISNULL(p.phone, 'N/A') AS Phone,
                            -- عدد العروض الكلية
                            (SELECT COUNT(*) 
                             FROM OFFER_PERSONALINFORMATION op 
                             WHERE op.personal_id = p.personal_id) AS TotalOffers,
                            -- عدد العروض النشطة
                            (SELECT COUNT(*) 
                             FROM OFFER_PERSONALINFORMATION op 
                             INNER JOIN OFFER o ON op.offer_id = o.offer_id
                             WHERE op.personal_id = p.personal_id 
                             AND o.status = 'Active'
                             AND o.end_date >= GETDATE()) AS ActiveOffers
                        FROM PERSONAL_INFORMATION p
                        WHERE p.personal_id = @CustomerId";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@CustomerId", CustomerId);

                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        lblCustomerName.Text = reader["FullName"].ToString();
                        lblCustomerEmail.Text = reader["Email"].ToString();
                        lblCustomerPhone.Text = reader["Phone"].ToString();
                        lblTotalOffers.Text = reader["TotalOffers"].ToString();
                        lblActiveOffers.Text = reader["ActiveOffers"].ToString();
                    }
                    else
                    {
                        ShowMessage("Customer not found", "danger");
                        Response.Redirect("AssignOfferToCustomer.aspx");
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading customer information: " + ex.Message, "danger");
            }
        }

        // دالة لتحميل عروض العميل
        private void LoadCustomerOffers()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT 
                            o.offer_name,
                            o.offer_details,
                            CONVERT(varchar, o.start_date, 23) AS start_date,
                            CONVERT(varchar, o.end_date, 23) AS end_date,
                            o.status,
                            -- حساب الأيام المتبقية
                            CASE 
                                WHEN o.end_date >= GETDATE() THEN 
                                    DATEDIFF(day, GETDATE(), o.end_date)
                                ELSE -1
                            END AS days_remaining,
                            -- تصنيف حالة العرض
                            CASE 
                                WHEN o.end_date < GETDATE() THEN 'Expired'
                                WHEN DATEDIFF(day, GETDATE(), o.end_date) <= 7 THEN 'Expiring Soon'
                                ELSE 'Active'
                            END AS offer_status
                        FROM OFFER o
                        INNER JOIN OFFER_PERSONALINFORMATION op ON o.offer_id = op.offer_id
                        WHERE op.personal_id = @CustomerId
                        ORDER BY 
                            CASE 
                                WHEN o.end_date < GETDATE() THEN 2
                                WHEN DATEDIFF(day, GETDATE(), o.end_date) <= 7 THEN 1
                                ELSE 0
                            END,
                            o.end_date ASC,
                            o.offer_name";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@CustomerId", CustomerId);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        gvCustomerOffers.DataSource = dt;
                        gvCustomerOffers.DataBind();
                    }
                    else
                    {
                        gvCustomerOffers.DataSource = null;
                        gvCustomerOffers.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading customer offers: " + ex.Message, "danger");
            }
        }

        // دالة لتنسيق صفوف الجدول
        protected void gvCustomerOffers_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DataRowView rowView = (DataRowView)e.Row.DataItem;
                string status = rowView["offer_status"]?.ToString();
                int daysRemaining = Convert.ToInt32(rowView["days_remaining"]);
                string originalStatus = rowView["status"]?.ToString();

                // تطبيق CSS class حسب الحالة
                if (status == "Expired")
                {
                    e.Row.CssClass = "table-row expired-row";
                }
                else if (status == "Expiring Soon")
                {
                    e.Row.CssClass = "table-row expiring-row";
                }

                // تنسيق حالة العرض
                if (e.Row.Cells.Count >= 5) // العمود الخامس هو Status
                {
                    Label lblStatus = (Label)e.Row.FindControl("lblStatus");
                    if (lblStatus != null)
                    {
                        lblStatus.CssClass = GetStatusClass(status);
                        lblStatus.Text = GetStatusText(status, daysRemaining);
                    }
                }

                // تنسيق الأيام المتبقية
                if (e.Row.Cells.Count >= 4) // العمود الرابع هو End Date
                {
                    Label lblDaysLeft = (Label)e.Row.FindControl("lblDaysLeft");
                    if (lblDaysLeft != null && daysRemaining > 0)
                    {
                        lblDaysLeft.Text = $"({daysRemaining} days left)";

                        // تلوين حسب الأيام المتبقية
                        if (daysRemaining <= 3)
                        {
                            lblDaysLeft.Style["color"] = "#dc3545";
                            lblDaysLeft.Style["background"] = "#f8d7da";
                        }
                        else if (daysRemaining <= 7)
                        {
                            lblDaysLeft.Style["color"] = "#e53e3e";
                            lblDaysLeft.Style["background"] = "#fed7d7";
                        }
                    }
                }
            }
            else if (e.Row.RowType == DataControlRowType.Header)
            {
                // تأكد من أن رأس الجدول له التصميم الصحيح
                e.Row.CssClass = "table-header";
            }
        }

        // ===== دوال مساعدة للتنسيق =====

        // دالة مساعدة لتنسيق التاريخ
        public string FormatDate(object date)
        {
            if (date == null || date == DBNull.Value || string.IsNullOrEmpty(date.ToString()))
                return "N/A";

            try
            {
                if (DateTime.TryParse(date.ToString(), out DateTime result))
                {
                    return result.ToString("dd/MM/yyyy");
                }
                return date.ToString();
            }
            catch
            {
                return "N/A";
            }
        }

        // دالة مساعدة للحصول على كلاس الحالة
        public string GetStatusClass(object status)
        {
            if (status == null) return "status-badge";

            string statusText = status.ToString();

            switch (statusText)
            {
                case "Active":
                    return "status-badge status-active";
                case "Expired":
                    return "status-badge status-expired";
                case "Expiring Soon":
                    return "status-badge status-upcoming";
                default:
                    return "status-badge";
            }
        }

        // دالة مساعدة للحصول على نص الحالة
        public string GetStatusText(object status, object daysRemaining)
        {
            if (status == null) return "Unknown";

            string statusText = status.ToString();
            int days = Convert.ToInt32(daysRemaining);

            switch (statusText)
            {
                case "Active":
                    if (days > 0)
                        return $"✅ Active ({days}d)";
                    return "✅ Active";
                case "Expired":
                    return "❌ Expired";
                case "Expiring Soon":
                    if (days > 0)
                        return $"⚠️ Expiring ({days}d)";
                    return "⚠️ Expiring";
                default:
                    return statusText;
            }
        }

        // دالة مساعدة لنص الأيام المتبقية
        public string GetDaysRemainingText(object daysRemaining)
        {
            if (daysRemaining == null || daysRemaining == DBNull.Value)
                return "";

            int days = Convert.ToInt32(daysRemaining);

            if (days > 0)
            {
                if (days == 1)
                    return "(1 day left)";
                return $"({days} days left)";
            }

            return "";
        }

        // دالة لعرض الرسائل
        private void ShowMessage(string message, string type)
        {
            pnlMessage.Visible = true;
            lblMessage.Text = message;

            switch (type.ToLower())
            {
                case "success":
                    pnlMessage.CssClass = "alert alert-success";
                    break;
                case "danger":
                    pnlMessage.CssClass = "alert alert-danger";
                    break;
                case "warning":
                    pnlMessage.CssClass = "alert alert-warning";
                    break;
                case "info":
                    pnlMessage.CssClass = "alert alert-info";
                    break;
            }

            // إخفاء الرسالة بعد 5 ثواني
            string script = @"
                <script>
                    setTimeout(function() {
                        var panel = document.getElementById('" + pnlMessage.ClientID + @"');
                        if (panel) {
                            panel.style.opacity = '0';
                            panel.style.transition = 'opacity 0.5s';
                            setTimeout(function() {
                                panel.style.display = 'none';
                            }, 500);
                        }
                    }, 5000);
                </script>";

            ClientScript.RegisterStartupScript(this.GetType(), "HideMessage", script);
        }
    }
}