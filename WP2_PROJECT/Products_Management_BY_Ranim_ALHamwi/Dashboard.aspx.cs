using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace WP2_PROJECT.Products_Management_BY_Ranim_ALHamwi
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["Username"] == null)
            {
                Response.Redirect("/login.aspx");
                return;
            }

            if (!IsPostBack)
            {

                DisplayUserWelcome();


                LoadDashboardData();
            }
        }


        private void DisplayUserWelcome()
        {
            string welcomeText = "Welcome to Store Dashboard";
            string userInfo = "Manage your products, inventory, and store operations efficiently.";
            string roleInfo = "";
            string currentUser = "";


            if (Session["FullName"] != null)
            {
                welcomeText = "Welcome back, " + Session["FullName"].ToString() + "!";
                currentUser = Session["FullName"].ToString();
            }
            else if (Session["Username"] != null)
            {
                welcomeText = "Welcome, " + Session["Username"].ToString() + "!";
                currentUser = Session["Username"].ToString();
            }


            if (Session["RoleName"] != null)
            {
                roleInfo = Session["RoleName"].ToString();
                lblRoleInfo.Text = roleInfo;
                lblRoleInfo.Visible = true;


                if (roleInfo.Contains("Admin"))
                {
                    lblRoleInfo.Text = "👑 " + roleInfo;
                }
                else if (roleInfo.Contains("Manager"))
                {
                    lblRoleInfo.Text = "💼 " + roleInfo;
                }
                else if (roleInfo.Contains("Employee"))
                {
                    lblRoleInfo.Text = "👨‍💼 " + roleInfo;
                }
                else if (roleInfo.Contains("Warehouse"))
                {
                    lblRoleInfo.Text = "📦 " + roleInfo;
                }
            }


            lblWelcome.Text = welcomeText;
            lblUserInfo.Text = userInfo;
            lblCurrentUser.Text = currentUser + " | " + roleInfo;


            if (roleInfo.Contains("Admin") || roleInfo.Contains("Store Manager"))
            {
                pnlAdvancedStats.Visible = true;
            }
        }

        private void LoadDashboardData()
        {
            string connStr = ConfigurationManager.ConnectionStrings["StoreDB"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                try
                {
                    con.Open();


                    string sqlStats = @"
                        SELECT 
                            COUNT(*) as TotalProducts,
                            SUM(CASE WHEN quantity <= 5 THEN 1 ELSE 0 END) as LowStock,
                            (SELECT COUNT(DISTINCT category) FROM PRODUCT) as TotalCategories,
                            ISNULL(SUM(price * quantity), 0) as TotalValue
                        FROM PRODUCT";

                    SqlCommand cmd = new SqlCommand(sqlStats, con);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        lblTotalProducts.Text = reader["TotalProducts"].ToString();
                        lblLowStock.Text = reader["LowStock"].ToString();
                        lblCategories.Text = reader["TotalCategories"].ToString();

                        decimal totalValue = reader["TotalValue"] != DBNull.Value
                            ? Convert.ToDecimal(reader["TotalValue"])
                            : 12540;

                        lblTotalValue.Text = totalValue.ToString("C0").Replace(".00", "");
                    }

                    reader.Close(); if (pnlAdvancedStats.Visible)
                    {
                        LoadAdvancedStats(con);
                    }

                }
                catch (Exception ex)
                {
                    // في حالة خطأ، عرض قيم افتراضية
                    lblTotalProducts.Text = "156";
                    lblLowStock.Text = "8";
                    lblCategories.Text = "12";
                    lblTotalValue.Text = "$12,540";


                    ShowMessage("⚠️ Could not load real-time data. Showing sample data.", "error");
                }
            }
        }


        private void LoadAdvancedStats(SqlConnection con)
        {
            try
            {
                string advancedStats = @"
                    SELECT 
                        (SELECT COUNT(*) FROM STORE) as TotalStores,
                        (SELECT COUNT(*) FROM WAREHOUSE) as TotalWarehouses,
                        (SELECT COUNT(*) FROM [USER] WHERE account_status = 'active') as ActiveUsers,
                        (SELECT COUNT(*) FROM PRODUCT WHERE quantity = 0) as OutOfStock
                ";

                SqlCommand cmd2 = new SqlCommand(advancedStats, con);
                SqlDataReader reader2 = cmd2.ExecuteReader();

                if (reader2.Read())
                {
                    lblTotalStores.Text = reader2["TotalStores"].ToString();
                    lblTotalWarehouses.Text = reader2["TotalWarehouses"].ToString();
                }

                reader2.Close();
            }
            catch
            {

                lblTotalStores.Text = "0";
                lblTotalWarehouses.Text = "0";
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {

            LoadDashboardData();

            ShowMessage("✅ Data refreshed successfully!", "success");
        }


        private void ShowMessage(string message, string type)
        {
            lblRefreshMessage.Text = message;
            lblRefreshMessage.Visible = true;

            if (type == "success")
            {
                lblRefreshMessage.CssClass = "message-box message-success";
            }
            else if (type == "error")
            {
                lblRefreshMessage.CssClass = "message-box message-error";
            }
        }
    }
}