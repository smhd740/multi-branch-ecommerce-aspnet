using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WP2_PROJECT.Marketing_BY_Ammar_ALZoubi
{
    public partial class AssignOfferToCustomer : Page
    {
        string cs = ConfigurationManager.ConnectionStrings["STORE_DBConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["Username"] == null)
                {
                    Response.Redirect("~/login.aspx");
                    return;
                }
                LoadVIPClients();
                LoadMarketers();
                LoadOffers();
                LoadGrid();
            }
        }

        private void LoadVIPClients()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    @"SELECT personal_id, firstName + ' ' + lastName AS FullName 
                    FROM PERSONAL_INFORMATION p 
                    INNER JOIN ROLE r ON p.ROLE_ID = r.ROLE_ID
                    INNER JOIN CUSTOMER_TYPE ct ON p.CUSTOMER_TYPE_ID= ct.CUSTOMER_TYPE_ID
                    WHERE r.type ='Customer' AND ct.type = 'VIP'"
                    , con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlEmployee.DataSource = dt;
                ddlEmployee.DataTextField = "FullName";
                ddlEmployee.DataValueField = "personal_id";
                ddlEmployee.DataBind();
            }
        }

        private void LoadMarketers()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlDataAdapter da = new SqlDataAdapter(@"
                      SELECT personal_id, (firstName +' '+ lastName ) AS fullName 
                      FROM PERSONAL_INFORMATION p
                      INNER JOIN DEPARTMENT d ON p.DEPARTMENT_ID = d.DEPARTMENT_ID
                      WHERE d.department_name = 'Marketing' "
                      , con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlDepartment.DataSource = dt;
                ddlDepartment.DataTextField = "fullName";
                ddlDepartment.DataValueField = "personal_id";
                ddlDepartment.DataBind();
            }
        }

        private void LoadOffers()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT offer_id, offer_name FROM OFFER WHERE STATUS = 'Active' ",
                    con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlRole.DataSource = dt;
                ddlRole.DataTextField = "offer_name";
                ddlRole.DataValueField = "offer_id";
                ddlRole.DataBind();
            }
        }

        protected void btnAssign_Click(object sender, EventArgs e)
        {
            int customerId = Convert.ToInt32(ddlEmployee.SelectedValue);
            int offerId = Convert.ToInt32(ddlRole.SelectedValue);
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                string checkQuery = @"
                SELECT COUNT(*) 
                FROM OFFER_PERSONALINFORMATION 
                WHERE personal_id = @customerId 
                AND offer_id = @offerId";
                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@customerId", customerId);
                checkCmd.Parameters.AddWithValue("@offerId", offerId);
                int existingCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (existingCount > 0)
                {
                    lblMessage.Text = "⚠️ This offer is already assigned to the selected customer";
                    return;
                }

                string query = @"
                    INSERT INTO OFFER_PERSONALINFORMATION
                    (personal_id,offer_id)
                    VALUES(@pi,@oi) ";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@pi", ddlEmployee.SelectedValue);
                cmd.Parameters.AddWithValue("@oi", ddlRole.SelectedValue);

                cmd.ExecuteNonQuery();
            }

            lblMessage.Text = "Offer assigned successfully ✅";
            lblMessage.ForeColor = System.Drawing.Color.Green;

            LoadGrid();
            txtSearchCustomer.Text = "";
            txtSearchMarketer.Text = "";
        }
        protected void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearchCustomer.Text = "";
            txtSearchMarketer.Text = "";
            LoadGrid(); // تحميل جميع البيانات
            lblMessage.Text = "Search cleared";
            lblMessage.Visible = true;
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string customerSearch = txtSearchCustomer.Text.Trim();
            string marketerSearch = txtSearchMarketer.Text.Trim();

            LoadGrid(customerSearch, marketerSearch);

            // إظهار رسالة بنتيجة البحث
            if (!string.IsNullOrEmpty(customerSearch) || !string.IsNullOrEmpty(marketerSearch))
            {
                lblMessage.Text = "Search results loaded ✅";
                lblMessage.Visible = true;
            }
        }

        private void LoadGrid(string customerSearch = "", string marketerSearch = "")
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"
            SELECT 
                c.personal_id AS CustomerID,
                c.firstName + ' ' + c.lastName AS CustomerFullName,
                m.firstName + ' ' + m.lastName AS MarketerFullName,
                ct.TYPE AS CustomerType,
                r.type AS RoleName
            FROM PERSONAL_INFORMATION c
            INNER JOIN ROLE r ON c.role_id = r.role_id
            INNER JOIN CUSTOMER_TYPE ct ON c.CUSTOMER_TYPE_ID = ct.CUSTOMER_TYPE_ID
            LEFT JOIN PERSONAL_INFORMATION m ON c.his_marketer_id = m.personal_id
            WHERE r.type = 'Customer' AND ct.TYPE = 'VIP'";

                // إضافة شروط البحث
                if (!string.IsNullOrEmpty(customerSearch))
                {
                    query += " AND (c.firstName LIKE '%' + @CustomerSearch + '%' OR c.lastName LIKE '%' + @CustomerSearch + '%')";
                }

                if (!string.IsNullOrEmpty(marketerSearch))
                {
                    query += " AND (m.firstName LIKE '%' + @MarketerSearch + '%' OR m.lastName LIKE '%' + @MarketerSearch + '%')";
                }

                query += " ORDER BY c.lastName, c.firstName";

                SqlCommand cmd = new SqlCommand(query, con);

                if (!string.IsNullOrEmpty(customerSearch))
                {
                    cmd.Parameters.AddWithValue("@CustomerSearch", customerSearch);
                }

                if (!string.IsNullOrEmpty(marketerSearch))
                {
                    cmd.Parameters.AddWithValue("@MarketerSearch", marketerSearch);
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvEmployees.DataSource = dt;
                gvEmployees.DataBind();
            }
        }
        protected void btnRemoveOffers_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            int customerId = Convert.ToInt32(btn.CommandArgument);

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    // حذف جميع العروض للعميل
                    string deleteQuery = "DELETE FROM OFFER_PERSONALINFORMATION WHERE personal_id = @CustomerID";
                    SqlCommand cmd = new SqlCommand(deleteQuery, con);
                    cmd.Parameters.AddWithValue("@CustomerID", customerId);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        lblMessage.Text = $"✅ {rowsAffected} offer(s) removed successfully from customer";
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                    }
                    else
                    {
                        lblMessage.Text = "⚠️ No offers found for this customer";
                        lblMessage.ForeColor = System.Drawing.Color.Orange;
                    }

                    lblMessage.Visible = true;
                }

                LoadGrid(); // تحديث الجدول
            }
            catch (Exception ex)
            {
                lblMessage.Text = "❌ Error: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Visible = true;
            }
        }
    }
}