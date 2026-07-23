using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.EnterpriseServices.CompensatingResourceManager;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WP2_PROJECT.Marketing_BY_Ammar_ALZoubi
{
    public partial class SearchClients : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["STORE_DBConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["Username"] == null)
                {
                    Response.Redirect("~/login.aspx");
                    return;
                }
                // Hide alerts on initial load
                HideAllAlerts();

                // Load all employees initially
                BindGridView();
            }
        }

        // البحث المتقدم مع فلاتر متعددة
        private void BindGridView()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = BuildSearchQuery();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    AddSearchParameters(cmd);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    GridView1.DataSource = dt;
                    GridView1.DataBind();

                    // Update result count
                    lblResultCount.Text = dt.Rows.Count.ToString();

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                ShowAlert(alertError, "Error loading data: " + ex.Message);
            }
        }

        // بناء استعلام البحث الديناميكي
        private string BuildSearchQuery()
        {
            string baseQuery = @"
                SELECT p.personal_id, p.firstname, p.lastname, p.national_number, 
                        p.birthday, p.phone, p.email, p.address, p.upload_file,
                        c.type, cs.status,
                        p.his_marketer_id,
                        m.firstname AS marketer_firstname, 
                        m.lastname AS marketer_lastname
                FROM personal_information p
                INNER JOIN role r ON p.role_id = r.role_id
                INNER JOIN customer_type c ON p.customer_type_id = c.customer_type_id
                INNER JOIN customer_status cs ON p.customer_status_id = cs.customer_status_id
                LEFT JOIN personal_information m ON p.his_marketer_id = m.personal_id
                WHERE r.type = 'Customer'";


            // إضافة فلاتر البحث
            if (!string.IsNullOrEmpty(txtFirstName.Text.Trim()))
                baseQuery += " AND p.firstname LIKE '%' + @FirstName + '%'";

            if (!string.IsNullOrEmpty(txtLastName.Text.Trim()))
                baseQuery += " AND p.lastname LIKE '%' + @LastName + '%'";

            if (!string.IsNullOrEmpty(txtNationalID.Text.Trim()))
                baseQuery += " AND p.national_number LIKE '%' + @NationalID + '%'";

            if (!string.IsNullOrEmpty(txtEmail.Text.Trim()))
                baseQuery += " AND p.email LIKE '%' + @Email + '%'";

            if (!string.IsNullOrEmpty(txtPhone.Text.Trim()))
                baseQuery += " AND p.phone LIKE '%' + @Phone + '%'";

            if (!string.IsNullOrEmpty(ddlCustomer_type.SelectedValue))
                baseQuery += " AND c.type = @Type";

            if (!string.IsNullOrEmpty(ddlStatus.SelectedValue))
                baseQuery += " AND cs.status = @Status";

            //if (!string.IsNullOrEmpty(ddlStore.SelectedValue))
            //    baseQuery += " AND s.store_name = @Store";

            //if (!string.IsNullOrEmpty(ddlWarehouse.SelectedValue))
            //    baseQuery += " AND w.warehouse_name = @Warehouse";

            baseQuery += " ORDER BY p.personal_id DESC";
            return baseQuery;
        }

        // إضافة المعاملات للاستعلام (Prepared Statements)
        private void AddSearchParameters(SqlCommand cmd)
        {
            if (!string.IsNullOrEmpty(txtFirstName.Text.Trim()))
                cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());

            if (!string.IsNullOrEmpty(txtLastName.Text.Trim()))
                cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim());

            if (!string.IsNullOrEmpty(txtNationalID.Text.Trim()))
                cmd.Parameters.AddWithValue("@NationalID", txtNationalID.Text.Trim());

            if (!string.IsNullOrEmpty(txtEmail.Text.Trim()))
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());

            if (!string.IsNullOrEmpty(txtPhone.Text.Trim()))
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());

            if (!string.IsNullOrEmpty(ddlCustomer_type.SelectedValue))
                cmd.Parameters.AddWithValue("@Customer", ddlCustomer_type.SelectedValue);
            if (!string.IsNullOrEmpty(ddlStatus.SelectedValue))
                cmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue);

            if (!string.IsNullOrEmpty(ddlCustomer_type.SelectedValue))
                cmd.Parameters.AddWithValue("@Type", ddlCustomer_type.SelectedValue);

            //if (!string.IsNullOrEmpty(ddlStore.SelectedValue))
            //    cmd.Parameters.AddWithValue("@Store", ddlStore.SelectedValue);

            //if (!string.IsNullOrEmpty(ddlWarehouse.SelectedValue))
            //    cmd.Parameters.AddWithValue("@Warehouse", ddlWarehouse.SelectedValue);
        }

        // زر البحث
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            HideAllAlerts();
            BindGridView();
            ShowAlert(alertInfo, "Search completed - " + lblResultCount.Text + " results found");
        }

        // زر عرض الكل
        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            ClearSearchFields();
            BindGridView();
            ShowAlert(alertInfo, "Showing all Customers - " + lblResultCount.Text + " total");
        }

        // زر مسح الفلاتر
        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearSearchFields();
            BindGridView();
            ShowAlert(alertInfo, "Search filters cleared");
        }

        // مسح حقول البحث
        private void ClearSearchFields()
        {
            txtFirstName.Text = string.Empty;
            txtLastName.Text = string.Empty;
            txtNationalID.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtPhone.Text = string.Empty;
            ddlCustomer_type.SelectedIndex = 0;
            ddlStatus.SelectedIndex = 0;

        }

        // تفعيل وضع التعديل
        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            BindGridView();
            ShowAlert(alertInfo, "Edit mode activated - You can now modify the customer data");
        }

        // إلغاء التعديل
        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            BindGridView();
            ShowAlert(alertInfo, "Edit cancelled");
        }

        // تحديث بيانات الموظف
        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                int personId = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);

                // الحصول على القيم من الـ TextBoxes
                string firstName = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("txtFirstName")).Text.Trim();
                string lastName = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("txtLastName")).Text.Trim();
                string nationalID = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("txtNationalID")).Text.Trim();
                string phone = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("txtPhone")).Text.Trim();
                string email = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("txtEmail")).Text.Trim();

                DropDownList ddlType = (DropDownList)GridView1.Rows[e.RowIndex].FindControl("ddlClientType");
                int typeId = Convert.ToInt32(ddlType.SelectedValue);
                DropDownList ddlMarketer = (DropDownList)GridView1.Rows[e.RowIndex].FindControl("ddlMarketer");
                object marketerId = string.IsNullOrEmpty(ddlMarketer.SelectedValue) ? DBNull.Value : (object)Convert.ToInt32(ddlMarketer.SelectedValue);

                DropDownList ddlStatus = (DropDownList)GridView1.Rows[e.RowIndex].FindControl("ddlClientStatus");
                int statusId = Convert.ToInt32(ddlStatus.SelectedValue);

                // التحقق من الحقول المطلوبة
                if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(nationalID))
                {
                    ShowAlert(alertError, "First Name, Last Name and National ID are required");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // استخدام Prepared Statement
                    string query = @"UPDATE personal_information 
                                   SET firstname = @FirstName, 
                                       lastname = @LastName, 
                                       national_number = @NationalID,
                                       phone = @Phone, 
                                       email = @Email,
                                       customer_type_id = @cti,
                                       customer_status_id = @csi,
                                       his_marketer_id = @MarketerID

                                   WHERE personal_id = @PersonID";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@FirstName", firstName);
                    cmd.Parameters.AddWithValue("@LastName", lastName);
                    cmd.Parameters.AddWithValue("@NationalID", nationalID);
                    cmd.Parameters.AddWithValue("@csi", statusId);
                    cmd.Parameters.AddWithValue("@cti", typeId);
                    cmd.Parameters.AddWithValue("@Phone", string.IsNullOrEmpty(phone) ? DBNull.Value : (object)phone);
                    cmd.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(email) ? DBNull.Value : (object)email);
                    cmd.Parameters.AddWithValue("@PersonID", personId);
                    cmd.Parameters.AddWithValue("@MarketerID", marketerId);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        GridView1.EditIndex = -1;
                        BindGridView();
                        ShowAlert(alertSuccess, $"Employee {firstName} {lastName} updated successfully!");
                    }
                    else
                    {
                        ShowAlert(alertError, "No changes were made");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert(alertError, "Update error: " + ex.Message);
            }
        }

        // حذف الموظف
        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (!IsUserAdmin())
            {
                lblMessage.Text = "❌ Access Denied! Only managers can delete customers.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                e.Cancel = true;
                BindGridView();
                return;
            }

            try
            {
                int personId = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // ✅ فحص his_marketer_id
                    string checkQuery = "SELECT his_marketer_id FROM personal_information WHERE personal_id = @PersonID";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@PersonID", personId);
                    object result = checkCmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        ShowAlert(alertError,
                            "Cannot delete - This customer is assigned to a marketing employee.");
                        return;
                    }

                    // ✅ **فحص Offers المرتبطة**
                    string checkOffersQuery = "SELECT COUNT(*) FROM OFFER_PERSONALINFORMATION WHERE personal_id = @PersonID";
                    SqlCommand checkOffersCmd = new SqlCommand(checkOffersQuery, conn);
                    checkOffersCmd.Parameters.AddWithValue("@PersonID", personId);
                    int offersCount = (int)checkOffersCmd.ExecuteScalar();

                    if (offersCount > 0)
                    {
                        ShowAlert(alertError,
                            $"Cannot delete - This customer has {offersCount} offer(s) linked. Delete offers first.");
                        return;
                    }

                    // ✅ الحذف مسموح الآن
                    string deleteQuery = "DELETE FROM personal_information WHERE personal_id = @PersonID";
                    SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn);
                    deleteCmd.Parameters.AddWithValue("@PersonID", personId);

                    int rowsAffected = deleteCmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        BindGridView();
                        ShowAlert(alertSuccess, "Customer deleted successfully");
                    }
                    else
                    {
                        ShowAlert(alertError, "Delete failed - Customer not found");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert(alertError, "Delete error: " + ex.Message);
            }
        }
        private bool IsUserAdmin()
        {
            if (Session["RoleName"] != null)
            {
                string roleName = Session["RoleName"].ToString().ToLower();
                return roleName.Contains("admin");
            }
            return false;
        }


        // تنسيق الصفوف
        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {



            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton btnDelete = (LinkButton)e.Row.FindControl("lnkDelete");
                if (btnDelete != null)
                {
                    if (!IsUserAdmin())
                    {
                        btnDelete.Visible = false;
                    }
                    string first = DataBinder.Eval(e.Row.DataItem, "firstname")?.ToString();
                    string last = DataBinder.Eval(e.Row.DataItem, "lastname")?.ToString();

                    btnDelete.OnClientClick =
                        $"return confirm('Are you sure you want to delete client {first} {last}?');";
                }
            }
            if (e.Row.RowType == DataControlRowType.DataRow &&
                (e.Row.RowState & DataControlRowState.Edit) > 0)
            {
                DropDownList ddl = (DropDownList)e.Row.FindControl("ddlMarketer");

                if (ddl != null)
                {
                    // 1) جلب المسوقين من الداتا
                    string sql = @"SELECT personal_id,
                           (firstName + ' ' + lastName) AS FullName
                           FROM personal_information
                           WHERE department_id = (SELECT department_id FROM DEPARTMENT WHERE department_name='Marketing')";

                    SqlConnection conn = new SqlConnection(
                        ConfigurationManager.ConnectionStrings["STORE_DBConnectionString"].ConnectionString);

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // 2) ربط البيانات
                    ddl.DataSource = dt;
                    ddl.DataTextField = "FullName";
                    ddl.DataValueField = "personal_id";
                    ddl.DataBind();

                    // 3) إضافة خيار None
                    ddl.Items.Insert(0, new ListItem("-- None --", ""));

                    // 4) الحصول على القيمة الحالية من الداتا
                    object marketerId = DataBinder.Eval(e.Row.DataItem, "his_marketer_id");

                    if (marketerId != DBNull.Value && marketerId != null)
                    {
                        ddl.SelectedValue = marketerId.ToString();
                    }
                }
            }
        }


        // التنقل بين الصفحات
        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            BindGridView();
        }

        // Helper Methods لإظهار وإخفاء الرسائل
        private void ShowAlert(System.Web.UI.HtmlControls.HtmlGenericControl alert, string message)
        {
            HideAllAlerts();
            alert.InnerHtml = message;
            alert.Style["display"] = "block";
        }
        protected string GetImageUrl(object uploadFile)
        {
            if (uploadFile == null || uploadFile == DBNull.Value)
                return "~/uploads/no-image.png";

            string fileValue = uploadFile.ToString();

            if (string.IsNullOrWhiteSpace(fileValue))
                return "~/uploads/no-image.png";

            // القيمة مخزنة كـ Base64 string مباشرة
            return fileValue;
        }
        private void HideAllAlerts()
        {
            alertSuccess.Style["display"] = "none";
            alertError.Style["display"] = "none";
            alertInfo.Style["display"] = "none";
        }
    }
}