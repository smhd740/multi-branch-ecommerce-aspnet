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
    public partial class StoreEmployees : System.Web.UI.Page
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
                    LoadAvailableEmployees();
                    LoadStoreEmployees(storeId);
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

        private void LoadAvailableEmployees()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    // جيب الموظفين اللي مش مربوطين بأي متجر (stores_id IS NULL)
                    //واستثني  Managers
                    string query = @"
                        SELECT 
                            p.personal_id, 
                            p.firstName + ' ' + p.lastName AS full_name,
                            r.type AS role_name
                        FROM PERSONAL_INFORMATION p
                        INNER JOIN ROLE r ON p.role_id = r.role_id
                        WHERE p.stores_id IS NULL
                          AND r.type NOT LIKE '%admin%'
                          AND r.type NOT LIKE '%customer%'
                        ORDER BY p.firstName";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    ddlEmployees.Items.Clear();
                    ddlEmployees.Items.Add(new ListItem("-- Select Employee --", ""));

                    while (reader.Read())
                    {
                        string displayText = reader["full_name"].ToString() + " (" + reader["role_name"].ToString() + ")";
                        ddlEmployees.Items.Add(new ListItem(
                            displayText,
                            reader["personal_id"].ToString()
                        ));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Error loading employees: " + ex.Message);
            }
        }

        private void LoadStoreEmployees(int storeId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"
                        SELECT 
                            p.personal_id,
                            p.firstName + ' ' + p.lastName AS full_name,
                            ISNULL(p.phone, 'Not specified') AS phone,
                            ISNULL(p.email, 'Not specified') AS email,
                            r.type AS role_name
                        FROM PERSONAL_INFORMATION p
                        INNER JOIN ROLE r ON p.role_id = r.role_id
                        WHERE p.stores_id = @store_id
                        ORDER BY p.firstName";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@store_id", storeId);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvEmployees.DataSource = dt;
                    gvEmployees.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowError("Error loading store employees: " + ex.Message);
            }
        }

        protected void btnAssign_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlEmployees.SelectedValue))
            {
                ShowError("Please select an employee");
                return;
            }

            int storeId = (int)ViewState["StoreId"];
            int employeeId = int.Parse(ddlEmployees.SelectedValue);

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    // تحقق إذا الموظف مو مربوط من قبل بمتجر تاني
                    string checkQuery = "SELECT stores_id FROM PERSONAL_INFORMATION WHERE personal_id = @employee_id";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@employee_id", employeeId);

                    conn.Open();
                    object result = checkCmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        ShowError("This employee is already assigned to another store");
                        return;
                    }

                    // اربط الموظف بالمتجر
                    string query = @"
                        UPDATE PERSONAL_INFORMATION
                        SET stores_id = @store_id
                        WHERE personal_id = @employee_id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@store_id", storeId);
                    cmd.Parameters.AddWithValue("@employee_id", employeeId);
                    cmd.ExecuteNonQuery();

                    ShowSuccess("Employee assigned to store successfully");
                    LoadAvailableEmployees();
                    LoadStoreEmployees(storeId);
                }
            }
            catch (Exception ex)
            {
                ShowError("Error assigning employee: " + ex.Message);
            }
        }

        protected void gvEmployees_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "RemoveEmployee")
            {
                int employeeId = Convert.ToInt32(e.CommandArgument);

                try
                {
                    using (SqlConnection conn = new SqlConnection(connString))
                    {
                        // فك ربط الموظف من المتجر
                        string query = @"
                            UPDATE PERSONAL_INFORMATION
                            SET stores_id = NULL
                            WHERE personal_id = @employee_id";

                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@employee_id", employeeId);

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        ShowSuccess("Employee removed from store successfully");
                        LoadAvailableEmployees();
                        LoadStoreEmployees((int)ViewState["StoreId"]);
                    }
                }
                catch (Exception ex)
                {
                    ShowError("Error removing employee: " + ex.Message);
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