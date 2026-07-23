using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WP2_PROJECT.Warehouses_BY_Shereen_Shikhalshabab
{
    public partial class ManageWarehouse : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["STORE_DBConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null || Session["RoleName"] == null)
                Response.Redirect("~/login.aspx");

            if (!IsPostBack)
                LoadWarehouses();
        }

        void LoadWarehouses()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT warehouse_id, warehouse_name, city FROM WAREHOUSE", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvWarehouses.DataSource = dt;
                gvWarehouses.DataBind();
            }
        }

        protected void gvWarehouses_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow)
                return;

            string role = Session["RoleName"].ToString().Trim().ToLower();

            LinkButton btnDelete = e.Row.FindControl("btnDelete") as LinkButton;
            LinkButton btnEdit = e.Row.FindControl("btnEdit") as LinkButton;

            if (btnDelete != null)
                btnDelete.Visible = (role == "admin");

            if (btnEdit != null)
                btnEdit.Visible = (role != "sales_employee");
        }

        protected void gvWarehouses_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            // لا حاجة لتعديل هنا
        }

        protected void gvWarehouses_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(
                gvWarehouses.DataKeys[Convert.ToInt32(e.CommandArgument)].Value
            );

            if (e.CommandName == "Edit")
            {
                Response.Redirect("EditWarehouse.aspx?id=" + id);
            }
            else if (e.CommandName == "Delete")
            {
                string role = Session["RoleName"].ToString().Trim().ToLower();
                if (role != "admin")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert",
                        "alert('غير مسموح لك بالحذف');", true);
                    return;
                }

                if (HasRelations(id))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "alert",
                        "alert('لا يمكن حذف المخزن لأنه مرتبط بمتجر أو منتج');", true);
                }
                else
                {
                    // ✅ الحذف مباشرةً بدون __doPostBack
                    DeleteWarehouse(id);
                    ScriptManager.RegisterStartupScript(this, GetType(), "success",
                        "alert('تم حذف المخزن بنجاح');", true);
                }
            }
            else if (e.CommandName == "Details")
            {
                ShowDetails(id);
            }
        }

        private void DeleteWarehouse(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM WAREHOUSE WHERE warehouse_id=@id", con);
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadWarehouses();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "error",
                    $"alert('خطأ في الحذف: {ex.Message}');", true);
            }
        }

        bool HasRelations(int id)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(@"
                    SELECT 
                    (SELECT COUNT(*) FROM WAREHOUSE_STORE WHERE warehouse_id=@id) +
                    (SELECT COUNT(*) FROM WAREHOUSE_PRODUCT WHERE warehouse_id=@id)", con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        void ShowDetails(int id)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                // معلومات المخزن
                SqlCommand cmdWarehouse = new SqlCommand(
                    "SELECT warehouse_name, city, address, phone, upload_file FROM WAREHOUSE WHERE warehouse_id=@id", con);
                cmdWarehouse.Parameters.AddWithValue("@id", id);
                SqlDataReader dr = cmdWarehouse.ExecuteReader();

                if (dr.Read())
                {
                    string fileLink = dr["upload_file"].ToString();

                    lblDetails.Text =
                        "<b>Name:</b> " + dr["warehouse_name"] + "<br/>" +
                        "<b>City:</b> " + dr["city"] + "<br/>" +
                        "<b>Address:</b> " + dr["address"] + "<br/>" +
                        "<b>Phone:</b> " + dr["phone"] + "<br/>" +
                        "<b>File:</b> " +
                        (!string.IsNullOrEmpty(fileLink)
                            ? $"<a href='{ResolveUrl(fileLink)}' target='_blank'>اضغط هنا لفتح الملف</a>"
                            : "N/A");
                }
                dr.Close();

                // المتاجر المرتبطة
                SqlDataAdapter daStores = new SqlDataAdapter(@"
                    SELECT s.store_name, s.city
                    FROM WAREHOUSE_STORE ws
                    INNER JOIN STORE s ON ws.store_id = s.store_id
                    WHERE ws.warehouse_id=@id", con);
                daStores.SelectCommand.Parameters.AddWithValue("@id", id);
                DataTable dtStores = new DataTable();
                daStores.Fill(dtStores);
                gvStores.DataSource = dtStores;
                gvStores.DataBind();

                // المنتجات المرتبطة
                SqlDataAdapter daProducts = new SqlDataAdapter(@"
                    SELECT p.product_name, p.price, p.description, p.upload_file
                    FROM WAREHOUSE_PRODUCT wp
                    INNER JOIN PRODUCT p ON wp.product_id = p.product_id
                    WHERE wp.warehouse_id=@id", con);
                daProducts.SelectCommand.Parameters.AddWithValue("@id", id);
                DataTable dtProducts = new DataTable();
                daProducts.Fill(dtProducts);
                gvProducts.DataSource = dtProducts;
                gvProducts.DataBind();
            }

            ScriptManager.RegisterStartupScript(
                this, GetType(), "pop", "openDetails();", true);
        }

        
        protected void gvProducts_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink hlPdf = e.Row.FindControl("hlPdf") as HyperLink;
                string filePath = DataBinder.Eval(e.Row.DataItem, "upload_file").ToString();

                if (!string.IsNullOrEmpty(filePath))
                {
                    hlPdf.NavigateUrl = ResolveUrl(filePath);
                    hlPdf.Text = "اضغط هنا لفتح الملف";
                }
                else
                {
                    hlPdf.Text = "N/A";
                    hlPdf.Enabled = false;
                }
            }
        }
    }

}