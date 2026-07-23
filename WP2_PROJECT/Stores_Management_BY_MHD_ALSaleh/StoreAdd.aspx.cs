using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WP2_PROJECT.Stores_Management_BY_MHD_ALSaleh
{
    public partial class StoreAdd : System.Web.UI.Page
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
                LoadCities();
                LoadManagers();
            }
        }

        private void LoadCities()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = "SELECT province_id, province_name FROM PROVINCE ORDER BY province_name";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    ddlCity.Items.Clear();
                    ddlCity.Items.Add(new ListItem("-- Select City (Optional) --", ""));

                    while (reader.Read())
                    {
                        ddlCity.Items.Add(new ListItem(reader["province_name"].ToString(), reader["province_id"].ToString()));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Error loading cities: " + ex.Message);
            }
        }

        private void LoadManagers()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"
                SELECT 
                    p.personal_id, 
                    p.firstName + ' ' + p.lastName AS full_name
                FROM PERSONAL_INFORMATION p
                INNER JOIN ROLE r ON p.role_id = r.role_id
                WHERE r.type LIKE '%admin%'
  AND (p.personal_id NOT IN (
      SELECT manager_id 
      FROM STORE 
      WHERE manager_id IS NOT NULL
  ))
                ORDER BY p.firstName";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    ddlManager.Items.Clear();
                    ddlManager.Items.Add(new ListItem("-- Select Manager (Optional) --", ""));

                    while (reader.Read())
                    {
                        ddlManager.Items.Add(new ListItem(
                            reader["full_name"].ToString(),
                            reader["personal_id"].ToString()
                        ));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Error loading managers: " + ex.Message);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {

                    // ✅ تحقق من أن الـ Admin مش مرتبط بمتجر تاني (Double Check)
                    if (!string.IsNullOrEmpty(ddlManager.SelectedValue))
                    {
                        if (IsManagerAlreadyAssigned(int.Parse(ddlManager.SelectedValue)))
                        {
                            ShowError("This admin is already assigned to another store. Please choose a different admin.");
                            return;
                        }
                    }

                    // التحقق من الاسم فقط
                    if (string.IsNullOrWhiteSpace(txtStoreName.Text))
                    {
                        ShowError("Store name is required");
                        return;
                    }

                    // التحقق من رقم التلفون
                    if (!string.IsNullOrWhiteSpace(txtPhone.Text))
                    {
                        if (!Regex.IsMatch(txtPhone.Text.Trim(), @"^09[0-9]{8}$"))
                        {
                            ShowError("Invalid Syrian phone number. Format: 09XXXXXXXX (10 digits starting with 09)");
                            return;
                        }

                        //التحقق من تكرار رقم التلفون
                        if (IsPhoneExists(txtPhone.Text.Trim()))
                        {
                            ShowError("Phone number already exists. Please use a different number.");
                            return;
                        }
                    }

                    //  تحقق من تكرار اسم المتجر
                    if (IsStoreNameExists(txtStoreName.Text.Trim()))
                    {
                        ShowError("Store name already exists. Please choose a different name.");
                        return;
                    }

                    string brochureFileName = "";

                    if (fuBrochure.HasFile)
                    {
                        string fileExtension = Path.GetExtension(fuBrochure.FileName).ToLower();

                        if (fileExtension != ".pdf")
                        {
                            ShowError("Please upload PDF file only");
                            return;
                        }

                        if (fuBrochure.PostedFile.ContentLength > 5242880)
                        {
                            ShowError("File size is too large. Maximum 5 MB");
                            return;
                        }

                        brochureFileName = "Store_" + DateTime.Now.ToString("yyyyMMddHHmmss") + fileExtension;
                        string uploadPath = Server.MapPath("~/Uploads/Brochures/");

                        if (!Directory.Exists(uploadPath))
                        {
                            Directory.CreateDirectory(uploadPath);
                        }

                        fuBrochure.SaveAs(uploadPath + brochureFileName);
                    }

                    using (SqlConnection conn = new SqlConnection(connString))
                    {
                        string storedProcedureName = "InsertNewStore1";

                        SqlCommand cmd = new SqlCommand(storedProcedureName, conn);
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@store_name", txtStoreName.Text.Trim());

                        //  NULL if not selected
                        if (string.IsNullOrEmpty(ddlCity.SelectedValue))
                            cmd.Parameters.AddWithValue("@city", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@city", ddlCity.SelectedItem.Text);

                        //  NULL if empty
                        if (string.IsNullOrWhiteSpace(txtAddress.Text))
                            cmd.Parameters.AddWithValue("@address", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());

                        //  NULL if empty
                        if (string.IsNullOrWhiteSpace(txtPhone.Text))
                            cmd.Parameters.AddWithValue("@phone", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());

                        //   NULL if not uploaded
                        cmd.Parameters.AddWithValue("@upload_file", string.IsNullOrEmpty(brochureFileName) ? (object)DBNull.Value : brochureFileName);

                        //  NULL if not selected
                        if (string.IsNullOrEmpty(ddlManager.SelectedValue))
                            cmd.Parameters.AddWithValue("@manager_id", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@manager_id", int.Parse(ddlManager.SelectedValue));

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }


                    ShowSuccess("Store added successfully!");
                    // LoadManagers();
                    ClearForm();

                    ScriptManager.RegisterStartupScript(this, GetType(), "redirect",
                        "setTimeout(function(){ window.location='StoreManagement.aspx'; }, 1000);", true);
                }
                catch (Exception ex)
                {
                    ShowError("Error while saving: " + ex.Message);
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("StoreManagement.aspx");
        }

        private bool IsStoreNameExists(string storeName)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = "SELECT COUNT(*) FROM STORE WHERE store_name = @store_name";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@store_name", storeName);

                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        private bool IsPhoneExists(string phone)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = "SELECT COUNT(*) FROM STORE WHERE phone = @phone";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@phone", phone);

                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        private void ClearForm()
        {
            txtStoreName.Text = "";
            txtAddress.Text = "";
            txtPhone.Text = "";
            ddlCity.SelectedIndex = 0;
            ddlManager.SelectedIndex = 0;
        }

        private void ShowSuccess(string message)
        {
            alertSuccess.Visible = true;
            lblSuccessMsg.Text = message;
            alertError.Visible = false;
        }

        private void ShowError(string message)
        {
            alertError.Visible = true;
            lblErrorMsg.Text = message;
            alertSuccess.Visible = false;
        }
        private bool IsManagerAlreadyAssigned(int managerId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = "SELECT COUNT(*) FROM STORE WHERE manager_id = @manager_id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@manager_id", managerId);

                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}