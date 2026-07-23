using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace WP2_PROJECT.Products_Management_BY_Ranim_ALHamwi
{
    public partial class ManageProductStores : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["StoreDB"].ConnectionString;
        int productId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null && int.TryParse(Request.QueryString["id"], out productId))
                {
                    LoadProductInfoWithStoredProcedure();
                    BindWarehousesGridWithStoredProcedure();
                    BindStoresGridWithStoredProcedure();
                    CheckEmptyData();
                }
                else
                {
                    Response.Redirect("~/Products/SearchProducts.aspx");
                }
            }
        }

        private void LoadProductInfoWithStoredProcedure()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {

                    using (SqlCommand cmd = new SqlCommand("sp_GetProductById", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        SqlParameter param = new SqlParameter("@ProductId", SqlDbType.Int);
                        param.Value = productId;
                        cmd.Parameters.Add(param);

                        if (con.State != ConnectionState.Open)
                            con.Open();

                        cmd.Prepare();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string productName = reader["product_name"].ToString();
                                decimal price = reader["price"] != DBNull.Value ?
                                    Convert.ToDecimal(reader["price"]) : 0;
                                string description = reader["description"] != DBNull.Value ?
                                    reader["description"].ToString() : "";
                                string uploadFile = reader["upload_file"] != DBNull.Value ?
                                    reader["upload_file"].ToString() : "";

                                lblProductName.Text = productName;

                                string details = "";
                                if (price > 0) details += $"Price: ${price:N2}";
                                if (!string.IsNullOrEmpty(description))
                                    details += $" | {description}";
                                if (!string.IsNullOrEmpty(uploadFile))
                                    details += $" | File: {uploadFile}";

                                lblProductDetails.Text = details;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblProductName.Text = "Product Information";
                lblProductDetails.Text = "Error loading product details";
            }
        }

        private void BindWarehousesGridWithStoredProcedure()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {

                    using (SqlCommand cmd = new SqlCommand("sp_GetProductStoresInfo", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        SqlParameter param = new SqlParameter("@ProductId", SqlDbType.Int);
                        param.Value = productId;
                        cmd.Parameters.Add(param);

                        if (con.State != ConnectionState.Open)
                            con.Open();

                        cmd.Prepare(); SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataSet ds = new DataSet();
                        da.Fill(ds);

                        if (ds.Tables.Count > 1)
                        {
                            GridViewWarehouses.DataSource = ds.Tables[1];
                            GridViewWarehouses.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                DataTable errorTable = new DataTable();
                errorTable.Columns.Add("waterhouse_name", typeof(string));
                errorTable.Columns.Add("city", typeof(string));
                errorTable.Columns.Add("address", typeof(string));
                errorTable.Columns.Add("quantity", typeof(string));

                DataRow row = errorTable.NewRow();
                row["waterhouse_name"] = "Error loading warehouses";
                row["city"] = "";
                row["address"] = ex.Message;
                row["quantity"] = "N/A";
                errorTable.Rows.Add(row);

                GridViewWarehouses.DataSource = errorTable;
                GridViewWarehouses.DataBind();
            }
        }

        private void BindStoresGridWithStoredProcedure()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {

                    using (SqlCommand cmd = new SqlCommand("sp_GetProductStoresInfo", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        SqlParameter param = new SqlParameter("@ProductId", SqlDbType.Int);
                        param.Value = productId;
                        cmd.Parameters.Add(param);

                        if (con.State != ConnectionState.Open)
                            con.Open();

                        cmd.Prepare();

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataSet ds = new DataSet();
                        da.Fill(ds);

                        if (ds.Tables.Count > 2)
                        {
                            GridViewStores.DataSource = ds.Tables[2];
                            GridViewStores.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                DataTable errorTable = new DataTable();
                errorTable.Columns.Add("store_name", typeof(string));
                errorTable.Columns.Add("city", typeof(string));
                errorTable.Columns.Add("address", typeof(string));
                errorTable.Columns.Add("quantity", typeof(string));

                DataRow row = errorTable.NewRow();
                row["store_name"] = "Error loading stores";
                row["city"] = "";
                row["address"] = ex.Message;
                row["quantity"] = "N/A";
                errorTable.Rows.Add(row);

                GridViewStores.DataSource = errorTable;
                GridViewStores.DataBind();
            }
        }
        protected void GridViewWarehouses_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                TableCell quantityCell = e.Row.Cells[3];
                if (quantityCell.Text != "N/A" && int.TryParse(quantityCell.Text, out int quantity))
                {
                    if (quantity == 0)
                    {
                        quantityCell.Text = "<span style='color:red; font-weight:bold;'>Out of Stock</span>";
                    }
                    else if (quantity < 10)
                    {
                        quantityCell.Text = $"<span style='color:orange; font-weight:bold;'>{quantity} (Low)</span>";
                    }
                    else
                    {
                        quantityCell.Text = $"<span style='color:green; font-weight:bold;'>{quantity}</span>";
                    }
                }
            }
        }

        protected void GridViewStores_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                TableCell quantityCell = e.Row.Cells[3];
                if (quantityCell.Text != "N/A" && int.TryParse(quantityCell.Text, out int quantity))
                {
                    if (quantity == 0)
                    {
                        quantityCell.Text = "<span style='color:red; font-weight:bold;'>Out of Stock</span>";
                    }
                    else if (quantity < 5)
                    {
                        quantityCell.Text = $"<span style='color:orange; font-weight:bold;'>{quantity} (Low)</span>";
                    }
                    else
                    {
                        quantityCell.Text = $"<span style='color:green; font-weight:bold;'>{quantity}</span>";
                    }
                }
            }
        }

        private void CheckEmptyData()
        {
            bool warehousesEmpty = GridViewWarehouses.Rows.Count == 0;
            bool storesEmpty = GridViewStores.Rows.Count == 0;

            if (warehousesEmpty && storesEmpty)
            {
                pnlNoData.Visible = true;
            }
        }
    }
}