using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace WP2_PROJECT.Warehouses_BY_Shereen_Shikhalshabab
{
    public partial class EditWarehouse : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["HRConnectionString"].ConnectionString;
        int warehouseId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
                Response.Redirect("~/login.aspx");

            if (Session["RoleName"].ToString() == "warehouse_employee")
                Response.Redirect("AccessDenied.aspx");

            if (!int.TryParse(Request.QueryString["id"], out warehouseId))
                Response.Redirect("ManageWarehouse.aspx");

            if (!IsPostBack)
                LoadWarehouse();
        }

        void LoadWarehouse()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WAREHOUSE WHERE warehouse_id=@id", con);
                cmd.Parameters.AddWithValue("@id", warehouseId);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtName.Text = dr["warehouse_name"].ToString();
                    ddlCity.SelectedValue = dr["city"].ToString();
                    txtAddress.Text = dr["address"].ToString();
                    txtPhone.Text = dr["phone"].ToString();
                    txtManager.Text = dr["manager_id"].ToString();
                    lblCurrentFile.Text = dr["upload_file"].ToString();
                }
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                string filePath = lblCurrentFile.Text;

                if (fuFile.HasFile)
                {
                    string ext = Path.GetExtension(fuFile.FileName).ToLower();
                    if (ext == ".pdf" || ext == ".jpg" || ext == ".jpeg" || ext == ".png")
                    {
                        string uploadsFolder = Server.MapPath("~/Uploads/");
                        if (!Directory.Exists(uploadsFolder))
                            Directory.CreateDirectory(uploadsFolder);

                        string fileName = Guid.NewGuid() + ext;
                        string savePath = Path.Combine(uploadsFolder, fileName);
                        fuFile.SaveAs(savePath);
                        filePath = "~/Uploads/" + fileName;
                    }
                    else
                    {
                        alertError.InnerText = "نوع الملف غير مدعوم. الرجاء رفع صورة أو PDF.";
                        alertError.Visible = true;
                        alertSuccess.Visible = false;
                        return;
                    }
                }

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand("UpdateWarehouse", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@id", warehouseId);
                    cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@city", ddlCity.SelectedValue);
                    cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@manager", txtManager.Text.Trim());
                    cmd.Parameters.AddWithValue("@file", filePath);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                Response.Redirect("ManageWarehouse.aspx");
            }
            catch (Exception ex)
            {
                alertError.InnerText = "حدث خطأ أثناء التحديث: " + ex.Message;
                alertError.Visible = true;
                alertSuccess.Visible = false;
            }
        }
    }


}