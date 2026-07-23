using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WP2_PROJECT.Stores_Management_BY_MHD_ALSaleh
{
    public partial class StoreDetails : System.Web.UI.Page
    {
        string connString = ConfigurationManager.ConnectionStrings["StoreDB"].ConnectionString;
        private int storeId = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                // ✅ تحقق من Session
                if (Session["Username"] == null)
                {
                    Response.Redirect("~/login.aspx");
                    return;
                }

                if (Request.QueryString["id"] != null)
                {
                    if (int.TryParse(Request.QueryString["id"], out storeId))
                    {
                        LoadStoreDetails(storeId);
                        LoadManagerInfo(storeId);
                        LoadEmployees(storeId);
                        LoadWarehouses(storeId);
                        LoadProducts(storeId);
                    }
                    else
                    {
                        ShowError("Invalid store ID");
                    }
                }
                else
                {
                    ShowError("Store ID is required");
                }
            }
        }

        private void LoadStoreDetails(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"
                        SELECT store_id, store_name, city, address, phone, upload_file, manager_id
                        FROM STORE
                        WHERE store_id = @store_id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@store_id", id);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        lblStoreId.Text = reader["store_id"].ToString();
                        lblStoreName.Text = reader["store_name"].ToString();
                        lblCity.Text = reader["city"].ToString();
                        lblAddress.Text = reader["address"].ToString();
                        lblPhone.Text = reader["phone"].ToString();

                        if (reader["upload_file"] != DBNull.Value && !string.IsNullOrEmpty(reader["upload_file"].ToString()))
                        {
                            string brochureFileName = reader["upload_file"].ToString();
                            ViewState["BrochureFile"] = brochureFileName;
                            divBrochure.Visible = true;
                        }

                        ViewState["ManagerId"] = reader["manager_id"] != DBNull.Value ? reader["manager_id"].ToString() : "";
                    }
                    else
                    {
                        ShowError("Store not found");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Error loading store details: " + ex.Message);
            }
        }

        private void LoadManagerInfo(int id)
        {
            try
            {
                string managerId = ViewState["ManagerId"]?.ToString();

                if (!string.IsNullOrEmpty(managerId))
                {
                    using (SqlConnection conn = new SqlConnection(connString))
                    {
                        string query = @"
                            SELECT 
                                firstName + ' ' + lastName AS full_name,
                                phone,
                                email
                            FROM PERSONAL_INFORMATION
                            WHERE personal_id = @manager_id";

                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@manager_id", int.Parse(managerId));

                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            lblManagerName.Text = reader["full_name"].ToString();
                            lblManagerPhone.Text = reader["phone"] != DBNull.Value ? reader["phone"].ToString() : "Not specified";
                            lblManagerEmail.Text = reader["email"] != DBNull.Value ? reader["email"].ToString() : "Not specified";
                            divManager.Visible = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Error loading manager info: " + ex.Message);
            }
        }

        private void LoadEmployees(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"
                        SELECT 
                            personal_id AS employee_id,
                            firstName + ' ' + lastName AS full_name,
                            ISNULL(phone, 'Not specified') AS phone,
                            ISNULL(email, 'Not specified') AS email
                        FROM PERSONAL_INFORMATION
                        WHERE stores_id = @store_id
                        ORDER BY firstName";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@store_id", id);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvEmployees.DataSource = dt;
                    gvEmployees.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowError("Error loading employees: " + ex.Message);
            }
        }

        private void LoadWarehouses(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"
                        SELECT 
                            w.warehouse_id,
                            w.warehouse_name,
                            w.city,
                            w.address
                        FROM WAREHOUSE w
                        INNER JOIN WAREHOUSE_STORE ws ON w.warehouse_id = ws.warehouse_id
                        WHERE ws.store_id = @store_id
                        ORDER BY w.warehouse_name";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@store_id", id);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvWarehouses.DataSource = dt;
                    gvWarehouses.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowError("Error loading warehouses: " + ex.Message);
            }
        }

        private void LoadProducts(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"
                        SELECT 
                            p.product_id,
                            p.product_name,
                            ISNULL(p.price, 0) AS price,
                            ISNULL(p.description, 'No description') AS description
                        FROM PRODUCT p
                        INNER JOIN PRODUCT_STORE ps ON p.product_id = ps.product_id
                        WHERE ps.store_id = @store_id
                        ORDER BY p.product_name";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@store_id", id);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvProducts.DataSource = dt;
                    gvProducts.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowError("Error loading products: " + ex.Message);
            }
        }

        protected void btnDownloadBrochure_Click(object sender, EventArgs e)
        {
            try
            {
                string fileName = ViewState["BrochureFile"]?.ToString();
                if (!string.IsNullOrEmpty(fileName))
                {
                    string filePath = Server.MapPath("~/Uploads/Brochures/" + fileName);

                    if (File.Exists(filePath))
                    {
                        Response.ContentType = "application/pdf";
                        Response.AppendHeader("Content-Disposition", "attachment; filename=" + fileName);
                        Response.TransmitFile(filePath);
                        Response.End();
                    }
                    else
                    {
                        ShowError("File not found");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Error downloading file: " + ex.Message);
            }
        }

        protected void btnManageEmployees_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["id"] != null)
            {
                Response.Redirect($"StoreEmployees.aspx?id={Request.QueryString["id"]}");
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("StoreManagement.aspx");
        }

        private void ShowError(string message)
        {
            alertError.Visible = true;
            lblErrorMsg.Text = message;
        }
        protected void btnManageProducts_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["id"] != null)
            {
                Response.Redirect($"StoreProducts.aspx?id={Request.QueryString["id"]}");
            }
        }
        protected void gvProducts_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewStores")
            {
                int productId = Convert.ToInt32(e.CommandArgument);
                Response.Redirect($"ProductStores.aspx?product_id={productId}&store_id={storeId}");
            }
        }
    }
}