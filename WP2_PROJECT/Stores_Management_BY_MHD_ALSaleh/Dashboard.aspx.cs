using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WP2_PROJECT.Stores_Management_BY_MHD_ALSaleh
{
    public partial class Dashboard : System.Web.UI.Page
    {
        string connString = ConfigurationManager.ConnectionStrings["STORE_DBConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] == null)
            {
                Response.Redirect("~/login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadStatistics();
                LoadRecentStores();
            }
        }

        private void LoadStatistics()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();

                    string storesQuery = "SELECT COUNT(*) FROM STORE";
                    SqlCommand storesCmd = new SqlCommand(storesQuery, conn);
                    int totalStores = (int)storesCmd.ExecuteScalar();
                    lblTotalStores.Text = totalStores.ToString();

                    string employeesQuery = "SELECT COUNT(*) FROM PERSONAL_INFORMATION WHERE role_id IS NOT NULL";
                    SqlCommand employeesCmd = new SqlCommand(employeesQuery, conn);
                    int totalEmployees = (int)employeesCmd.ExecuteScalar();
                    lblTotalEmployees.Text = totalEmployees.ToString();

                    string productsQuery = "SELECT COUNT(*) FROM PRODUCT";
                    SqlCommand productsCmd = new SqlCommand(productsQuery, conn);
                    int totalProducts = (int)productsCmd.ExecuteScalar();
                    lblTotalProducts.Text = totalProducts.ToString();

                    string warehousesQuery = "SELECT COUNT(*) FROM WAREHOUSE";
                    SqlCommand warehousesCmd = new SqlCommand(warehousesQuery, conn);
                    int totalWarehouses = (int)warehousesCmd.ExecuteScalar();
                    lblTotalWarehouses.Text = totalWarehouses.ToString();
                }
            }
            catch (Exception ex)
            {
                lblTotalStores.Text = "0";
                lblTotalEmployees.Text = "0";
                lblTotalProducts.Text = "0";
                lblTotalWarehouses.Text = "0";
            }
        }

        private void LoadRecentStores()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"
                        SELECT TOP 5
                            s.store_id,
                            s.store_name,
                            ISNULL(s.city, 'Not Specified') AS city,
                            ISNULL(s.address, 'Not Specified') AS address,
                            ISNULL(s.phone, '') AS phone,
                            ISNULL(p.firstName + ' ' + p.lastName, 'Not Specified') AS manager_name
                        FROM STORE s
                        LEFT JOIN PERSONAL_INFORMATION p ON s.manager_id = p.personal_id
                        ORDER BY s.store_id DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvRecentStores.DataSource = dt;
                    gvRecentStores.DataBind();
                }
            }
            catch (Exception ex)
            {
                // error
            }
        }

        //  Authorization 

        protected void gvRecentStores_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteStore")
            {
                //  يتحقق من الصلاحيات قبل الحذف
                if (!IsUserManager())
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "accessDenied",
                        "alert('❌ Access Denied! Only managers can delete stores.');", true);
                    return;
                }

                int storeId = Convert.ToInt32(e.CommandArgument);
                DeleteStore(storeId);
            }
        }

        protected void gvRecentStores_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                LinkButton btnDelete = (LinkButton)e.Row.FindControl("btnDelete");

                if (btnDelete != null)
                {
                    if (!IsUserManager())
                    {
                        btnDelete.Visible = false;
                    }
                }
            }
        }


        private bool IsUserManager()
        {
            if (Session["RoleName"] != null)
            {
                string roleName = Session["RoleName"].ToString().ToLower();
                return roleName.Contains("admin");
            }
            return false;
        }



        private void DeleteStore(int storeId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string checkQuery = @"
                        SELECT 
                            (SELECT COUNT(*) FROM WAREHOUSE_STORE WHERE store_id = @store_id) AS warehouse_count,
                            (SELECT COUNT(*) FROM PRODUCT_STORE WHERE store_id = @store_id) AS product_count";

                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@store_id", storeId);

                    conn.Open();
                    SqlDataReader reader = checkCmd.ExecuteReader();

                    if (reader.Read())
                    {
                        int warehouseCount = Convert.ToInt32(reader["warehouse_count"]);
                        int productCount = Convert.ToInt32(reader["product_count"]);

                        reader.Close();

                        if (warehouseCount > 0 || productCount > 0)
                        {
                            ClientScript.RegisterStartupScript(this.GetType(), "alert",
                                "alert('Cannot delete store because it is linked to warehouses or products');", true);
                            return;
                        }
                    }

                    string releaseEmployeesQuery = @"
                        UPDATE PERSONAL_INFORMATION
                        SET stores_id = NULL
                        WHERE stores_id = @store_id";

                    SqlCommand releaseCmd = new SqlCommand(releaseEmployeesQuery, conn);
                    releaseCmd.Parameters.AddWithValue("@store_id", storeId);
                    int employeesReleased = releaseCmd.ExecuteNonQuery();

                    string deleteQuery = "DELETE FROM STORE WHERE store_id = @store_id";
                    SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn);
                    deleteCmd.Parameters.AddWithValue("@store_id", storeId);
                    deleteCmd.ExecuteNonQuery();

                    LoadStatistics();
                    LoadRecentStores();

                    string message = employeesReleased > 0
                        ? $"Store deleted successfully ({employeesReleased} employees released)"
                        : "Store deleted successfully";

                    ClientScript.RegisterStartupScript(this.GetType(), "success",
                        $"alert('{message}');", true);
                }
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "error",
                    "alert('Error while deleting: " + ex.Message.Replace("'", "\\'") + "');", true);
            }
        }
    }
}