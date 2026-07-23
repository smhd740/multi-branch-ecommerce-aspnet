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

namespace WP2_PROJECT.Warehouses_BY_Shereen_Shikhalshabab
{
    public partial class AddWarehouse : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["HRConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
                Response.Redirect("~/login.aspx");

            if (Session["RoleName"].ToString() == "warehouse_employee")
                Response.Redirect("AccessDenied.aspx");
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string upload_file = "";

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
                        upload_file = "~/Uploads/" + fileName;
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
                    SqlCommand cmd = new SqlCommand("AddWarehouse", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@city", ddlCity.SelectedValue);
                    cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@file", upload_file);
                    cmd.Parameters.AddWithValue("@manager", Session["UserID"]);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                Response.Redirect("ManageWarehouse.aspx");
            }
            catch (Exception ex)
            {
                alertError.InnerText = "حدث خطأ أثناء الحفظ: " + ex.Message;
                alertError.Visible = true;
                alertSuccess.Visible = false;
            }
        }
    }


}