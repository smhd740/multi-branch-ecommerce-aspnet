using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using System.Xml.Linq;

namespace WP2_PROJECT.Products_Management_BY_Ranim_ALHamwi
{
    public partial class insertProduct : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["Username"] == null)
            {
                Response.Redirect("/login.aspx");
                return;
            }

            // التحقق من الصلاحية
            string roleName = Session["RoleName"]?.ToString() ?? "";


            if (!roleName.Contains("Store Manager") && !roleName.Contains("Admin"))
            {

                btnSave.Enabled = false;
                lblMessage.Text = " You don't have permission to add products!";
                lblMessage.Visible = true;
                return;
            }

            if (!IsPostBack)
            {
                txtQuantity.Text = "0";
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

            string roleName = Session["RoleName"]?.ToString() ?? "";
            if (!roleName.Contains("Store Manager") && !roleName.Contains("Admin"))
            {
                ShowMessage("❌ You don't have permission to add products!", "danger");
                return;
            }

            string name = txtName.Text.Trim();
            string desc = txtDesc.Text.Trim();
            string priceText = txtPrice.Text.Trim();
            string quantityText = txtQuantity.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                ShowMessage("❗️ Please fill in product name.", "danger");
                return;
            }

            if (!decimal.TryParse(priceText, out decimal price))
            {
                ShowMessage(" Invalid price format.", "danger");
                return;
            }

            if (price < 0)
            {
                ShowMessage("Price cannot be negative.", "danger");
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

            string photoPath = null;
            if (filePhoto.HasFile)
            {
                if (filePhoto.PostedFile.ContentLength > 5 * 1024 * 1024)
                {
                    ShowMessage(" File size must be less than 5MB", "danger");
                    return;
                }

                string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".svg" };
                string fileExtension = Path.GetExtension(filePhoto.FileName).ToLower();

                if (Array.IndexOf(allowedExtensions, fileExtension) == -1)
                {
                    ShowMessage(" Invalid file format.", "danger");
                    return;
                }

                string folder = Server.MapPath("~/Images/");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = Path.GetFileNameWithoutExtension(filePhoto.FileName);
                string newName = $"{fileName}_{DateTime.Now:yyyyMMddHHmmss}{fileExtension}";
                filePhoto.SaveAs(Path.Combine(folder, newName));

                photoPath = "Images/" + newName;
            }

            string connStr = ConfigurationManager.ConnectionStrings["StoreDB"].ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand("sp_InsertProduct", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure; cmd.Parameters.Add("@ProductName", SqlDbType.NVarChar, 100).Value = name;
                    cmd.Parameters.Add("@Description", SqlDbType.NVarChar, -1).Value =
                        string.IsNullOrWhiteSpace(desc) ? (object)DBNull.Value : desc;
                    cmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = price;
                    cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;
                    cmd.Parameters.Add("@UploadFile", SqlDbType.NVarChar, 255).Value =
                        (object)photoPath ?? DBNull.Value;

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            bool success = Convert.ToBoolean(reader["Success"]);
                            string message = reader["Message"].ToString();

                            if (success)
                            {
                                ShowMessage(" Product added successfully!", "success");
                                ClearForm();
                            }
                            else
                            {
                                ShowMessage($" {message}", "danger");
                            }
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                ShowMessage($" Database error: {sqlEx.Message}", "danger");
            }
            catch (Exception ex)
            {
                ShowMessage($" Error: {ex.Message}", "danger");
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
        }

        private void ClearForm()
        {
            txtName.Text = "";
            txtDesc.Text = "";
            txtPrice.Text = "";
            txtQuantity.Text = "0";
        }
    }
}