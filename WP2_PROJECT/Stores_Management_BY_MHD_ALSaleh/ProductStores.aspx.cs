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
    public partial class ProductStores : System.Web.UI.Page
    {
        string connString = ConfigurationManager.ConnectionStrings["StoreDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // ✅ تحقق من Session
            if (Session["Username"] == null)
            {
                Response.Redirect("~/login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                if (Request.QueryString["product_id"] != null)
                {
                    int productId;
                    if (int.TryParse(Request.QueryString["product_id"], out productId))
                    {
                        LoadProductInfo(productId);
                        LoadStores(productId);
                    }
                    else
                    {
                        ShowError("Invalid product ID");
                    }
                }
                else
                {
                    ShowError("Product ID is required");
                }
            }
        }

        private void LoadProductInfo(int productId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"
                        SELECT product_id, product_name
                        FROM PRODUCT
                        WHERE product_id = @product_id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@product_id", productId);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        lblProductId.Text = reader["product_id"].ToString();
                        lblProductName.Text = reader["product_name"].ToString();
                    }
                    else
                    {
                        ShowError("Product not found");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Error loading product info: " + ex.Message);
            }
        }

        private void LoadStores(int productId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"
                        SELECT 
                            s.store_id,
                            s.store_name,
                            ISNULL(s.city, 'Not Specified') AS city,
                            ISNULL(s.address, 'Not Specified') AS address,
                            ISNULL(s.phone, 'Not Specified') AS phone,
                            ISNULL(p.firstName + ' ' + p.lastName, 'Not Specified') AS manager_name
                        FROM STORE s
                        INNER JOIN PRODUCT_STORE ps ON s.store_id = ps.store_id
                        LEFT JOIN PERSONAL_INFORMATION p ON s.manager_id = p.personal_id
                        WHERE ps.product_id = @product_id
                        ORDER BY s.store_name";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@product_id", productId);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvStores.DataSource = dt;
                    gvStores.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowError("Error loading stores: " + ex.Message);
            }
        }

        //protected void btnBack_Click(object sender, EventArgs e)
        //{
        //    if (Request.QueryString["store_id"] != null)
        //    {
        //        Response.Redirect($"StoreDetails.aspx?id={Request.QueryString["store_id"]}");
        //    }
        //    else
        //    {
        //        Response.Redirect("StoreManagement.aspx");
        //    }
        //}

        private void ShowError(string message)
        {
            alertError.Visible = true;
            lblErrorMsg.Text = message;
        }
    }
}