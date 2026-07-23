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
    public partial class Dashboard : System.Web.UI.Page
    {
        string connStr = ConfigurationManager
            .ConnectionStrings["STORE_DBConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
                Response.Redirect("Login.aspx");

            if (!IsPostBack)
            {
                LoadStatistics();
                LoadWarehouses();
            }
        }

        void LoadStatistics()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM WAREHOUSE", con);

                con.Open();
                lblTotalWarehouses.Text = cmd.ExecuteScalar().ToString();
            }
        }

        void LoadWarehouses()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT warehouse_id, warehouse_name AS Name, city AS City, address AS Address, phone AS Phone 
                      FROM WAREHOUSE", con);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvWarehouses.DataSource = dt;
                gvWarehouses.DataBind();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand(
                    @"SELECT warehouse_id, warehouse_name AS Name, city AS City, address AS Address, phone AS Phone
                      FROM WAREHOUSE
                      WHERE warehouse_name LIKE '%' + @name + '%'
                      AND city LIKE '%' + @city + '%'", con);

                cmd.Parameters.AddWithValue("@name", txtSearchName.Text.Trim());
                cmd.Parameters.AddWithValue("@city", txtSearchCity.Text.Trim());

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvWarehouses.DataSource = dt;
                gvWarehouses.DataBind();
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearchName.Text = "";
            txtSearchCity.Text = "";
            LoadWarehouses();
        }
    }

}