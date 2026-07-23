using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WP2_PROJECT.Marketing_BY_Ammar_ALZoubi
{
    public partial class ClientRegister : Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["STORE_DBConnectionString"].ConnectionString;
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
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            string firstname = txtFirstName.Text.Trim();
            string fathername = txtFatherName.Text.Trim();
            string mothername = txtMotherName.Text.Trim();
            string lastname = txtLastName.Text.Trim();
            string nationalID = txtNationalID.Text.Trim();
            string birthDate = txtBirthDate.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            int clientTypeId = int.Parse(ddlClientType.SelectedValue);
            string gender = ddlGender.SelectedValue;
            string address = ddlCity.SelectedValue;
            string status = ddlClientStatus.SelectedValue;
            int marketerId = ddlMarketer.SelectedValue != "0" ? Convert.ToInt32(ddlMarketer.SelectedValue) : 0;


            string photoPath = null;
            if (fuPhoto.HasFile)
            {
                string fileName = Path.GetFileName(fuPhoto.PostedFile.FileName);
                string savePath = Server.MapPath("~/Uploads/Clients/") + fileName;
                fuPhoto.SaveAs(savePath);
                photoPath = "~/Uploads/Clients/" + fileName;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["STORE_DBConnectionString"].ConnectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        @"INSERT INTO personal_information
                        (firstName, father, mother, lastName, national_number, birthday, phone, email, address, customer_type_id, gender, upload_file , role_id , customer_status_id , his_marketer_id) 
                        VALUES (@fn, @fa, @mo, @ln, @nid, @bd, @ph, @em, @ad, @ct, @gd, @photo , @ri , @csi, @hmi)", conn);

                    cmd.Parameters.AddWithValue("@fn", firstname);
                    cmd.Parameters.AddWithValue("@fa", fathername);
                    cmd.Parameters.AddWithValue("@mo", mothername);
                    cmd.Parameters.AddWithValue("@ln", lastname);
                    cmd.Parameters.AddWithValue("@nid", nationalID);
                    cmd.Parameters.AddWithValue("@ri", 3);

                    DateTime? bd = string.IsNullOrEmpty(birthDate) ? (DateTime?)null : DateTime.Parse(birthDate);
                    cmd.Parameters.AddWithValue("@bd", (object)bd ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@hmi", marketerId == 0 ? (object)DBNull.Value : marketerId);

                    cmd.Parameters.AddWithValue("@ph", string.IsNullOrEmpty(phone) ? (object)DBNull.Value : phone);
                    cmd.Parameters.AddWithValue("@em", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email);
                    cmd.Parameters.AddWithValue("@ad", string.IsNullOrEmpty(address) ? (object)DBNull.Value : address);
                    cmd.Parameters.AddWithValue("@ct", clientTypeId);
                    cmd.Parameters.AddWithValue("@gd", string.IsNullOrEmpty(gender) ? (object)DBNull.Value : gender);
                    cmd.Parameters.AddWithValue("@csi", string.IsNullOrEmpty(status) ? (object)DBNull.Value : status);
                    cmd.Parameters.AddWithValue("@photo", string.IsNullOrEmpty(photoPath) ? (object)DBNull.Value : photoPath);

                    cmd.ExecuteNonQuery();
                }

                alertSuccess.Visible = true;
                alertError.Visible = false;
            }
            catch (Exception ex)
            {
                alertSuccess.Visible = false;
                alertError.Visible = true;
                alertError.InnerText = "Error: " + ex.Message;
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Default.aspx");
        }

    }
}