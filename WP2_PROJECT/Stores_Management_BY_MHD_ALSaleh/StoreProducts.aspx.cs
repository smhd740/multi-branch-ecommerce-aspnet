using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WP2_PROJECT.Stores_Management_BY_MHD_ALSaleh
{
    public partial class StoreProducts : System.Web.UI.Page
    {
        string connString = ConfigurationManager.ConnectionStrings["StoreDB"].ConnectionString;
        private int storeId = 0;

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


                if (Request.QueryString["id"] != null && int.TryParse(Request.QueryString["id"], out storeId))
                {
                    LoadStoreInfo(storeId);
                    LoadAvailableProducts(storeId);
                    LoadStoreProducts(storeId);
                    ViewState["StoreId"] = storeId;
                }
                else
                {
                    ShowError("Store ID is required");
                }
            }
        }

        private void LoadStoreInfo(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"
                        SELECT 
                            s.store_name,
                            ISNULL(p.firstName + ' ' + p.lastName, 'Not Specified') AS manager_name
                        FROM STORE s
                        LEFT JOIN PERSONAL_INFORMATION p ON s.manager_id = p.personal_id
                        WHERE s.store_id = @store_id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@store_id", id);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        lblStoreName.Text = reader["store_name"].ToString();
                        lblManagerName.Text = reader["manager_name"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Error loading store info: " + ex.Message);
            }
        }

        private void LoadAvailableProducts(int storeId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    // جيب المنتجات اللي مانها مرتبطة بهاد المتجر
                    string query = @"
                        SELECT 
                            product_id, 
                            product_name,
                            ISNULL(price, 0) AS price
                        FROM PRODUCT
                        WHERE product_id NOT IN (
                            SELECT product_id 
                            FROM PRODUCT_STORE 
                            WHERE store_id = @store_id
                        )
                        ORDER BY product_name";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@store_id", storeId);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    ddlProducts.Items.Clear();
                    ddlProducts.Items.Add(new ListItem("-- Select Product --", ""));

                    while (reader.Read())
                    {
                        string displayText = reader["product_name"].ToString() +
                                           " ($" + Convert.ToDecimal(reader["price"]).ToString("N2") + ")";
                        ddlProducts.Items.Add(new ListItem(
                            displayText,
                            reader["product_id"].ToString()
                        ));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Error loading products: " + ex.Message);
            }
        }

        private void LoadStoreProducts(int storeId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"
                        SELECT 
                            p.product_id,
                            p.product_name,
                            ISNULL(p.price, 0) AS price,
                            ISNULL(p.description, 'No description') AS description
                        FROM PRODUCT p
                        INNER JOIN PRODUCT_STORE ps ON p.product_id = ps.product_id
                        WHERE ps.store_id = @store_id
                        ORDER BY p.product_name";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@store_id", storeId);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvProducts.DataSource = dt;
                    gvProducts.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowError("Error loading store products: " + ex.Message);
            }
        }

        protected void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlProducts.SelectedValue))
            {
                ShowError("Please select a product");
                return;
            }

            int storeId = (int)ViewState["StoreId"];
            int productId = int.Parse(ddlProducts.SelectedValue);

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    // تحقق إذا المنتج مربوط مسبقاً
                    string checkQuery = @"
                        SELECT COUNT(*) 
                        FROM PRODUCT_STORE 
                        WHERE store_id = @store_id AND product_id = @product_id";

                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@store_id", storeId);
                    checkCmd.Parameters.AddWithValue("@product_id", productId);

                    conn.Open();
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        ShowError("This product is already linked to this store");
                        return;
                    }

                    // أضف المنتج للمتجر
                    string insertQuery = @"
                        INSERT INTO PRODUCT_STORE (product_id, store_id)
                        VALUES (@product_id, @store_id)";

                    SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                    insertCmd.Parameters.AddWithValue("@product_id", productId);
                    insertCmd.Parameters.AddWithValue("@store_id", storeId);
                    insertCmd.ExecuteNonQuery();

                    ShowSuccess("Product added to store successfully");
                    LoadAvailableProducts(storeId);
                    LoadStoreProducts(storeId);
                }
            }
            catch (Exception ex)
            {
                ShowError("Error adding product: " + ex.Message);
            }
        }

        protected void gvProducts_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "RemoveProduct")
            {
                int productId = Convert.ToInt32(e.CommandArgument);
                int storeId = (int)ViewState["StoreId"];

                try
                {
                    using (SqlConnection conn = new SqlConnection(connString))
                    {
                        string query = @"
                            DELETE FROM PRODUCT_STORE 
                            WHERE store_id = @store_id AND product_id = @product_id";

                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@store_id", storeId);
                        cmd.Parameters.AddWithValue("@product_id", productId);

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        ShowSuccess("Product removed from store successfully");
                        LoadAvailableProducts(storeId);
                        LoadStoreProducts(storeId);
                    }
                }
                catch (Exception ex)
                {
                    ShowError("Error removing product: " + ex.Message);
                }
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["id"] != null)
            {
                Response.Redirect($"StoreDetails.aspx?id={Request.QueryString["id"]}");
            }
        }

        private void ShowSuccess(string message)
        {
            lblMessage.Text = "✅ " + message;
            lblMessage.ForeColor = System.Drawing.Color.Green;
        }

        private void ShowError(string message)
        {
            lblMessage.Text = "❌ " + message;
            lblMessage.ForeColor = System.Drawing.Color.Red;
        }
    }
}