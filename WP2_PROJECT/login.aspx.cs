using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Web.UI;

namespace WP2_PROJECT
{
    public partial class login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Session["Username"] != null)
            {
                RedirectToDashboard();
            }
        }

        protected void btn_Login_Click(object sender, EventArgs e)
        {
            string username = txt_Username.Text.Trim();
            string password = txt_password.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowMessage("Please enter username and password!", "error");
                return;
            }

            using (SqlConnection conn = new SqlConnection(
                ConfigurationManager.ConnectionStrings["STORE_DBConnectionString"].ConnectionString))
            {
                try
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            u.user_id,
                            u.username,
                            u.account_status,
                            p.personal_id,
                            p.firstName,
                            p.lastName,
                            p.role_id,
                            p.department_id,
                            r.type AS role_type,
                            d.department_name
                        FROM [USER] u
                        LEFT JOIN PERSONAL_INFORMATION p ON u.user_id = p.user_id
                        LEFT JOIN ROLE r ON p.role_id = r.role_id
                        LEFT JOIN DEPARTMENT d ON p.department_id = d.department_id
                        WHERE u.username = @username AND u.password = @password";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    SqlDataReader sdr = cmd.ExecuteReader();

                    if (!sdr.Read())
                    {
                        ShowMessage("Username or Password is incorrect!", "error");
                        return;
                    }

                    if (sdr["account_status"].ToString() != "1")
                    {
                        ShowMessage("Account is inactive!", "error");
                        return;
                    }

                    // ===== Save Session =====
                    Session["UserId"] = sdr["user_id"];
                    Session["Username"] = sdr["username"];
                    Session["PersonalId"] = sdr["personal_id"];
                    Session["FullName"] = sdr["firstName"] + " " + sdr["lastName"];
                    Session["RoleId"] = Convert.ToInt32(sdr["role_id"]);
                    Session["DepartmentId"] = Convert.ToInt32(sdr["department_id"]);
                    Session["DepartmentName"] = sdr["department_name"].ToString();
                    Session["RoleName"] = sdr["role_type"].ToString();

                    RedirectToDashboard();
                }
                catch (Exception ex)
                {
                    ShowMessage("Error: " + ex.Message, "error");
                }
            }
        }

        private void RedirectToDashboard()
        {
            // التأكد من وجود اسم القسم في الجلسة
            if (Session["DepartmentName"] == null)
            {
                ShowMessage("Department information not found!", "error");
                return;
            }

            string departmentName = Session["DepartmentName"].ToString().Trim();
            string dashboardPath = "";

            // المقارنة على أساس اسم القسم
            switch (departmentName.ToLower())
            {
                case "human resources":
                    dashboardPath = "~/HR_BY_Omar_Oudeh/Dashboard.aspx";
                    break;
                case "marketing":
                    dashboardPath = "~/Marketing_BY_Ammar_ALZoubi/Dashboard.aspx";
                    break;
                case "sales":
                    dashboardPath = "~/Stores_Management_BY_MHD_ALSaleh/Dashboard.aspx";
                    break;
                case "warehouses":
                    dashboardPath = "~/Warehouses_BY_Shereen_Shikhalshabab/Dashboard.aspx";
                    break;
                case "product management":
                    dashboardPath = "~/Products_Management_BY_Ranim_ALHamwi/Dashboard.aspx";
                    break;
                default:
                    ShowMessage("Your department (" + departmentName + ") is not linked to a specific dashboard.", "error");
                    return;
            }

            Response.Redirect(dashboardPath, false);
        }

        protected void btn_cancel_Click(object sender, EventArgs e)
        {
            txt_Username.Text = "";
            txt_password.Text = "";
            lblMessage.Visible = false;
        }

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            lblMessage.Visible = true;
            lblMessage.CssClass = type == "error" ? "error-message" : "success-message";
        }
    }
}