using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace WP2_PROJECT.Products_Management_BY_Ranim_ALHamwi
{
    public partial class DetailsProduct : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Request.QueryString["id"] != null)
            {
                if (int.TryParse(Request.QueryString["id"], out int productId))
                {
                    LoadDetailsWithStoredProcedure(productId);
                }
                else
                {
                    lblDetails.Text = "Invalid product ID!";
                }
            }
        }

        private void LoadDetailsWithStoredProcedure(int productId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["StoreDB"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetProductById", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProductId", productId);

                    con.Open();
                    cmd.Prepare();

                    try
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string name = reader["product_name"].ToString();
                                string price = reader["price"].ToString();
                                string qty = reader["quantity"].ToString();
                                string desc = reader["description"].ToString();
                                string photo = reader["upload_file"] != DBNull.Value ?
                                    reader["upload_file"].ToString() : "";

                                lblDetails.Text = $"<div class='detail-item'><b>Name:</b> {name}</div>" +
                                                  $"<div class='detail-item'><b>Price:</b> {price}</div>" +
                                                  $"<div class='detail-item'><b>Quantity:</b> {qty}</div>" +
                                                  $"<div class='detail-item'><b>Description:</b> {desc}</div>";

                                if (!string.IsNullOrEmpty(photo))
                                {
                                    lblDetails.Text += $"<div class='detail-item'><b>Photo:</b><br/>" +
                                                       $"<img src='{photo}' class='product-image' " +
                                                       $"onerror=\"this.src='Images/default-product.png'\" /></div>";
                                }
                            }
                            else
                            {
                                lblDetails.Text = "Product not found!";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        lblDetails.Text = "Error loading product: " + ex.Message;
                    }
                }
            }
        }

        public string GetImageUrl(object uploadFile)
        {
            return uploadFile == DBNull.Value ?
                   "Images/default-product.png" :
                   uploadFile.ToString();
        }
    }
}