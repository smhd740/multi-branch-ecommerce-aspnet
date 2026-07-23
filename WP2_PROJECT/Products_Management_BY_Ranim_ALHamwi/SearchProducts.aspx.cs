using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace WP2_PROJECT.Products_Management_BY_Ranim_ALHamwi
{
    public partial class SearchProducts : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] == null)
            {
                Response.Redirect("/login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                ControlButtonsByRole();
            }
        }

        private void ControlButtonsByRole()
        {
            string roleName = Session["RoleName"]?.ToString() ?? "";

            if (!roleName.Contains("Store Manager") && !roleName.Contains("Admin"))
            {
                // يمكنك إضافة كود لإخفاء الأزرار هنا إذا لزم الأمر
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindGridWithStoredProcedure();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            txtName.Text = "";
            txtPriceFrom.Text = "";
            txtPriceTo.Text = "";
            txtQtyFrom.Text = "";
            txtQtyTo.Text = "";
            GridView1.Visible = false;
            lblMessage.Visible = false;
        }

        private void BindGridWithStoredProcedure()
        {
            string connStr = ConfigurationManager.ConnectionStrings["StoreDB"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                try
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand("sp_SearchProducts", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (!string.IsNullOrEmpty(txtName.Text))
                    {
                        cmd.Parameters.Add("@ProductName", SqlDbType.NVarChar, 100).Value = txtName.Text;
                    }
                    else
                    {
                        cmd.Parameters.Add("@ProductName", SqlDbType.NVarChar, 100).Value = DBNull.Value;
                    }

                    if (decimal.TryParse(txtPriceFrom.Text, out decimal priceFrom) && !string.IsNullOrEmpty(txtPriceFrom.Text))
                    {
                        cmd.Parameters.Add("@PriceFrom", SqlDbType.Decimal).Value = priceFrom;
                    }
                    else
                    {
                        cmd.Parameters.Add("@PriceFrom", SqlDbType.Decimal).Value = DBNull.Value;
                    }

                    if (decimal.TryParse(txtPriceTo.Text, out decimal priceTo) && !string.IsNullOrEmpty(txtPriceTo.Text))
                    {
                        cmd.Parameters.Add("@PriceTo", SqlDbType.Decimal).Value = priceTo;
                    }
                    else
                    {
                        cmd.Parameters.Add("@PriceTo", SqlDbType.Decimal).Value = DBNull.Value;
                    }

                    if (int.TryParse(txtQtyFrom.Text, out int qtyFrom) && !string.IsNullOrEmpty(txtQtyFrom.Text))
                    {
                        cmd.Parameters.Add("@QuantityFrom", SqlDbType.Int).Value = qtyFrom;
                    }
                    else
                    {
                        cmd.Parameters.Add("@QuantityFrom", SqlDbType.Int).Value = DBNull.Value;
                    }

                    if (int.TryParse(txtQtyTo.Text, out int qtyTo) && !string.IsNullOrEmpty(txtQtyTo.Text))
                    {
                        cmd.Parameters.Add("@QuantityTo", SqlDbType.Int).Value = qtyTo;
                    }
                    else
                    {
                        cmd.Parameters.Add("@QuantityTo", SqlDbType.Int).Value = DBNull.Value;
                    }
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                    GridView1.Visible = true;

                    if (dt.Rows.Count == 0)
                    {
                        lblMessage.Text = " No products found.";
                        lblMessage.CssClass = "message message-danger";
                        lblMessage.Visible = true;
                    }
                    else
                    {
                        lblMessage.Visible = false;
                    }
                }
                catch (SqlException sqlEx)
                {
                    lblMessage.Text = $" SQL Error: {sqlEx.Message}";
                    lblMessage.CssClass = "message message-danger";
                    lblMessage.Visible = true;
                    GridView1.Visible = false;
                }
                catch (Exception ex)
                {
                    lblMessage.Text = " Error searching products: " + ex.Message;
                    lblMessage.CssClass = "message message-danger";
                    lblMessage.Visible = true;
                    GridView1.Visible = false;
                }
            }
        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string roleName = Session["RoleName"]?.ToString() ?? "";

                if (!roleName.Contains("Store Manager") && !roleName.Contains("Admin"))
                {
                    LinkButton lnkEdit = (LinkButton)e.Row.FindControl("lnkEdit");
                    if (lnkEdit != null) lnkEdit.Visible = false;

                    Button btnDelete = (Button)e.Row.FindControl("btnDelete");
                    if (btnDelete != null) btnDelete.Visible = false;
                }
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            string roleName = Session["RoleName"]?.ToString() ?? "";
            if (!roleName.Contains("Store Manager") && !roleName.Contains("Admin"))
            {
                lblMessage.Text = "❌ You don't have permission to delete products!";
                lblMessage.CssClass = "message message-danger";
                lblMessage.Visible = true;
                return;
            }

            try
            {
                Button btn = (Button)sender;
                int productId = Convert.ToInt32(btn.CommandArgument);

                string connStr = ConfigurationManager.ConnectionStrings["StoreDB"].ConnectionString;

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();

                    // الحصول على اسم المنتج
                    string getProductNameQuery = "SELECT product_name FROM PRODUCT WHERE product_id = @id";
                    SqlCommand getNameCmd = new SqlCommand(getProductNameQuery, con);
                    getNameCmd.Parameters.AddWithValue("@id", productId);
                    string productName = getNameCmd.ExecuteScalar()?.ToString() ?? "Product";

                    // التحقق إذا كان المنتج مرتبط
                    string checkWarehouseQuery = "SELECT COUNT(*) FROM WAREHOUSE_PRODUCT WHERE product_id = @id";
                    SqlCommand checkWarehouseCmd = new SqlCommand(checkWarehouseQuery, con);
                    checkWarehouseCmd.Parameters.AddWithValue("@id", productId);
                    int warehouseCount = (int)checkWarehouseCmd.ExecuteScalar();
                    string checkProductStoreQuery = "SELECT COUNT(*) FROM PRODUCT_STORE WHERE product_id = @id";
                    SqlCommand checkProductStoreCmd = new SqlCommand(checkProductStoreQuery, con);
                    checkProductStoreCmd.Parameters.AddWithValue("@id", productId);
                    int productStoreCount = (int)checkProductStoreCmd.ExecuteScalar();

                    if (warehouseCount > 0  || productStoreCount > 0)
                    {
                        string warningMessage = $"<b>⚠️ Cannot delete '{productName}'</b><br/>";
                        warningMessage += "This product is currently being used.<br/>";
                        warningMessage += "Please remove it from all locations first.";

                        lblMessage.Text = warningMessage;
                        lblMessage.CssClass = "message message-warning";
                        lblMessage.Visible = true;
                        return;
                    }

                    string deleteProductQuery = "DELETE FROM PRODUCT WHERE product_id = @id";
                    SqlCommand deleteProductCmd = new SqlCommand(deleteProductQuery, con);
                    deleteProductCmd.Parameters.AddWithValue("@id", productId);

                    int rowsAffected = deleteProductCmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        lblMessage.Text = $" Product '{productName}' deleted successfully!";
                        lblMessage.CssClass = "message message-success";
                        lblMessage.Visible = true;
                        BindGridWithStoredProcedure();
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                lblMessage.Text = $" Database error: {sqlEx.Message}";
                lblMessage.CssClass = "message message-danger";
                lblMessage.Visible = true;
            }
            catch (Exception ex)
            {
                lblMessage.Text = " Error deleting product: " + ex.Message;
                lblMessage.CssClass = "message message-danger";
                lblMessage.Visible = true;
            }
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            string roleName = Session["RoleName"]?.ToString() ?? "";
            if (!roleName.Contains("Store Manager") && !roleName.Contains("Admin"))
            {
                lblMessage.Text = "❌ You don't have permission to edit products!";
                lblMessage.CssClass = "message message-danger";
                lblMessage.Visible = true;
                return;
            }

            int productId = Convert.ToInt32(GridView1.DataKeys[e.NewEditIndex].Value);
            Response.Redirect("EditProduct.aspx?id=" + productId);
        }

        public string GetImageUrl(object uploadFile)
        {
            if (uploadFile == null || uploadFile == DBNull.Value || string.IsNullOrEmpty(uploadFile.ToString()))
                return "Images/default-product.png";

            return uploadFile.ToString();
        }
    }
}