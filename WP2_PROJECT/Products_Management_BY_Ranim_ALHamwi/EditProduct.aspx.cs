using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using System.Xml.Linq;

namespace WP2_PROJECT.Products_Management_BY_Ranim_ALHamwi
{
    public partial class EditProduct : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["Username"] == null)
            {
                Response.Redirect("/login.aspx");
                return;
            }


            string roleName = Session["RoleName"]?.ToString() ?? "";

            if (!roleName.Contains("Store Manager") && !roleName.Contains("Admin"))
            {
                btnSave.Enabled = false;
                lblMessage.Text = "❌ You don't have permission to edit products!";
                lblMessage.Visible = true;
            }

            if (!IsPostBack && Request.QueryString["id"] != null)
            {
                int productId;
                if (int.TryParse(Request.QueryString["id"], out productId))
                {
                    LoadProduct(productId);
                }
                else
                {
                    ShowMessage(" Invalid product ID!", "danger");
                    btnSave.Enabled = false;
                }
            }
        }

        private void LoadProduct(int productId)
        {
            string connStr = ConfigurationManager.ConnectionStrings["StoreDB"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT product_name, price, quantity, description, upload_file FROM PRODUCT WHERE product_id = @prodId";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@prodId", productId);

                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtName.Text = reader["product_name"].ToString();

                        if (reader["price"] != DBNull.Value)
                        {
                            decimal price = Convert.ToDecimal(reader["price"]);
                            txtPrice.Text = price.ToString("0.00");
                        }

                        if (reader["quantity"] != DBNull.Value)
                        {
                            txtQuantity.Text = reader["quantity"].ToString();
                        }

                        if (reader["description"] != DBNull.Value)
                        {
                            txtDescription.Text = reader["description"].ToString();
                        }
                    }
                    else
                    {
                        ShowMessage(" Product not found!", "danger");
                        btnSave.Enabled = false;
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    ShowMessage(" Error loading product: " + ex.Message, "danger");
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string roleName = Session["RoleName"]?.ToString() ?? "";
            if (!roleName.Contains("Store Manager") && !roleName.Contains("Admin"))
            {
                ShowMessage("❌ You don't have permission to edit products!", "danger");
                return;
            }

            try
            {
                if (!int.TryParse(Request.QueryString["id"], out int productId))
                {
                    ShowMessage("Invalid product ID!", "danger");
                    return;
                }

                string name = txtName.Text.Trim();
                string desc = txtDescription.Text.Trim();
                string priceText = txtPrice.Text.Trim();
                string quantityText = txtQuantity.Text.Trim(); if (string.IsNullOrWhiteSpace(name))
                {
                    ShowMessage("❗️ Product name is required.", "danger");
                    return;
                }

                if (!decimal.TryParse(priceText, out decimal price))
                {
                    ShowMessage(" Invalid price format.", "danger");
                    return;
                }

                if (price < 0)
                {
                    ShowMessage(" Price cannot be negative.", "danger");
                    return;
                }

                if (!int.TryParse(quantityText, out int quantity))
                {
                    ShowMessage(" Invalid quantity format.", "danger");
                    return;
                }

                if (quantity < 0)
                {
                    ShowMessage(" Quantity cannot be negative.", "danger");
                    return;
                }

                string connStr = ConfigurationManager.ConnectionStrings["StoreDB"].ConnectionString;

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string query = @"UPDATE PRODUCT 
                                     SET product_name = @name, 
                                         price = @price, 
                                         quantity = @quantity, 
                                         description = @desc";

                    string newFileName = null;

                    if (fuPhoto.HasFile)
                    {
                        if (fuPhoto.PostedFile.ContentLength > 5 * 1024 * 1024)
                        {
                            ShowMessage("❌ File size must be less than 5MB", "danger");
                            return;
                        }

                        string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".svg" };
                        string fileExtension = Path.GetExtension(fuPhoto.FileName).ToLower();

                        if (Array.IndexOf(allowedExtensions, fileExtension) == -1)
                        {
                            ShowMessage(" Invalid file format.", "danger");
                            return;
                        }

                        string folder = Server.MapPath("~/Images/");
                        if (!Directory.Exists(folder))
                            Directory.CreateDirectory(folder);

                        string fileName = Path.GetFileNameWithoutExtension(fuPhoto.FileName);
                        newFileName = $"{fileName}_{DateTime.Now:yyyyMMddHHmmss}{fileExtension}";
                        string fullPath = Path.Combine(folder, newFileName);

                        fuPhoto.SaveAs(fullPath);
                        query += ", upload_file = @photo";
                    }

                    query += " WHERE product_id = @id";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@quantity", quantity);
                    cmd.Parameters.AddWithValue("@desc", string.IsNullOrWhiteSpace(desc) ? (object)DBNull.Value : desc);

                    if (fuPhoto.HasFile)
                    {
                        cmd.Parameters.AddWithValue("@photo", "Images/" + newFileName);
                    }

                    cmd.Parameters.AddWithValue("@id", productId);

                    con.Open();
                    int rows = cmd.ExecuteNonQuery(); if (rows > 0)
                    {
                        ShowMessage(" Product updated successfully!", "success");
                    }
                    else
                    {
                        ShowMessage(" No changes were made.", "warning");
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                ShowMessage($" Database error: {sqlEx.Message}", "danger");
            }
            catch (Exception ex)
            {
                ShowMessage($"Error: {ex.Message}", "danger");
            }
        }

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            lblMessage.Visible = true;

            if (type == "success")
            {
                lblMessage.Style.Add("color", "green");
                lblMessage.CssClass = "message message-success";
            }
            else if (type == "danger")
            {
                lblMessage.Style.Add("color", "red");
                lblMessage.CssClass = "message message-danger";
            }
            else if (type == "warning")
            {
                lblMessage.Style.Add("color", "orange");
                lblMessage.CssClass = "message message-warning";
            }
        }
    }
}