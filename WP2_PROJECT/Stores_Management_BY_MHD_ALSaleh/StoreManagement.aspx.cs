using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WP2_PROJECT.Stores_Management_BY_MHD_ALSaleh
{
    
        public partial class StoreManagement : System.Web.UI.Page
        {
            string connectionString = ConfigurationManager.ConnectionStrings["STORE_DBConnectionString"].ConnectionString;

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
                    LoadCitiesForSearch();
                    BindGridView();
                    UpdatePageInfo();
                }
            }

            private void LoadCitiesForSearch()
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = "SELECT province_id, province_name FROM PROVINCE ORDER BY province_name";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        ddlCitySearch.Items.Clear();
                        ddlCitySearch.Items.Add(new ListItem("-- All Cities --", ""));

                        while (reader.Read())
                        {
                            ddlCitySearch.Items.Add(new ListItem(
                                reader["province_name"].ToString(),
                                reader["province_name"].ToString()
                            ));
                        }
                    }
                }
                catch (Exception ex)
                {
                    lblMessage.Text = $"❌ Error loading cities: {ex.Message}";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }

            private void BindGridView()
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = BuildSearchQuery();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    AddParameters(cmd);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    GridView1.DataSource = dt;
                    GridView1.DataBind();

                    lblSearchResults.Text = $"Number of results: {dt.Rows.Count} records";
                    UpdatePageInfo();
                }
            }

            private string BuildSearchQuery()
            {
                string baseQuery = @"SELECT 
                            s.store_id,
                            s.store_name,
                            ISNULL(s.city, 'Not Specified') AS city,
                            ISNULL(s.address, 'Not Specified') AS address,
                            ISNULL(s.phone, '') AS phone,
                            ISNULL(p.firstName + ' ' + p.lastName, 'Not Specified') AS manager_name,
                            s.manager_id
                        FROM STORE s
                        LEFT JOIN PERSONAL_INFORMATION p ON s.manager_id = p.personal_id
                        WHERE 1=1";

                if (!string.IsNullOrEmpty(txtStoreName.Text.Trim()))
                    baseQuery += " AND s.store_name LIKE '%' + @StoreName + '%'";

                if (!string.IsNullOrEmpty(ddlCitySearch.SelectedValue))
                    baseQuery += " AND s.city = @City";

                if (!string.IsNullOrEmpty(txtPhone.Text.Trim()))
                    baseQuery += " AND s.phone LIKE '%' + @Phone + '%'";

                if (!string.IsNullOrEmpty(txtManager.Text.Trim()))
                    baseQuery += " AND (p.firstName + ' ' + p.lastName) LIKE '%' + @admin + '%'";   

            baseQuery += " ORDER BY s.store_id DESC";
                return baseQuery;
            }

            private void AddParameters(SqlCommand cmd)
            {
                if (!string.IsNullOrEmpty(txtStoreName.Text.Trim()))
                    cmd.Parameters.AddWithValue("@StoreName", txtStoreName.Text.Trim());

                if (!string.IsNullOrEmpty(ddlCitySearch.SelectedValue))
                    cmd.Parameters.AddWithValue("@City", ddlCitySearch.SelectedValue);

                if (!string.IsNullOrEmpty(txtPhone.Text.Trim()))
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());

                if (!string.IsNullOrEmpty(txtManager.Text.Trim()))
                    cmd.Parameters.AddWithValue("@admin", txtManager.Text.Trim());
        }

            protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
            {
                GridView1.EditIndex = e.NewEditIndex;
                BindGridView();

                DropDownList ddlCityEdit = (DropDownList)GridView1.Rows[e.NewEditIndex].FindControl("ddlCityEdit");
                if (ddlCityEdit != null)
                {
                    LoadCitiesForEdit(ddlCityEdit);

                    object cityValue = GridView1.DataKeys[e.NewEditIndex].Values["city"];
                    if (cityValue != null && cityValue != DBNull.Value && cityValue.ToString() != "Not Specified")
                    {
                        string cityName = cityValue.ToString();
                        if (ddlCityEdit.Items.FindByText(cityName) != null)
                        {
                            ddlCityEdit.SelectedValue = ddlCityEdit.Items.FindByText(cityName).Value;
                        }
                    }
                    else
                    {
                        ddlCityEdit.SelectedValue = "";
                    }
                }

                DropDownList ddlManagerEdit = (DropDownList)GridView1.Rows[e.NewEditIndex].FindControl("ddlManagerEdit");
                if (ddlManagerEdit != null)
                {
                    object managerId = GridView1.DataKeys[e.NewEditIndex].Values["manager_id"];
                    int currentManagerId = (managerId != null && managerId != DBNull.Value) ? Convert.ToInt32(managerId) : 0;

                    LoadManagersForEdit(ddlManagerEdit, currentManagerId);

                    if (currentManagerId > 0)
                    {
                        ddlManagerEdit.SelectedValue = currentManagerId.ToString();
                    }
                    else
                    {
                        ddlManagerEdit.SelectedValue = "";
                    }
                }

                lblMessage.Text = "You can now edit data directly in the table";
                lblMessage.ForeColor = System.Drawing.Color.Blue;
            }

            private void LoadCitiesForEdit(DropDownList ddl)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = "SELECT province_id, province_name FROM PROVINCE ORDER BY province_name";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        ddl.Items.Clear();
                        ddl.Items.Add(new ListItem("-- Select City (Optional) --", ""));

                        while (reader.Read())
                        {
                            ddl.Items.Add(new ListItem(
                                reader["province_name"].ToString(),
                                reader["province_id"].ToString()
                            ));
                        }
                    }
                }
                catch (Exception ex)
                {
                    lblMessage.Text = $"❌ Error loading cities: {ex.Message}";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }

            private void LoadManagersForEdit(DropDownList ddl, int currentManagerId)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = @"
                        SELECT 
                            p.personal_id, 
                            p.firstName + ' ' + p.lastName AS full_name
                        FROM PERSONAL_INFORMATION p
                        INNER JOIN ROLE r ON p.role_id = r.role_id
                        WHERE r.type LIKE '%admin%'
                          AND (
                              p.personal_id NOT IN (SELECT manager_id FROM STORE WHERE manager_id IS NOT NULL)
                              OR p.personal_id = @current_manager_id
                          )
                        ORDER BY p.firstName";

                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@current_manager_id", currentManagerId);

                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        ddl.Items.Clear();
                        ddl.Items.Add(new ListItem("-- Not Specified --", ""));

                        while (reader.Read())
                        {
                            ddl.Items.Add(new ListItem(
                                reader["full_name"].ToString(),
                                reader["personal_id"].ToString()
                            ));
                        }
                    }
                }
                catch (Exception ex)
                {
                    lblMessage.Text = $"❌ Error loading managers: {ex.Message}";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }

            protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
            {
                GridView1.EditIndex = -1;
                BindGridView();
                lblMessage.Text = "Edit cancelled";
                lblMessage.ForeColor = System.Drawing.Color.Orange;
            }

            protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
            {
                try
                {
                    int storeId = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);

                    string storeName = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("txtStoreName")).Text;
                    string cityId = ((DropDownList)GridView1.Rows[e.RowIndex].FindControl("ddlCityEdit")).SelectedValue;
                    string address = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("txtAddress")).Text;
                    string phone = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("txtPhone")).Text;
                    string managerId = ((DropDownList)GridView1.Rows[e.RowIndex].FindControl("ddlManagerEdit")).SelectedValue;

                    if (string.IsNullOrWhiteSpace(storeName))
                    {
                        lblMessage.Text = "❌ Store name is required";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        return;
                    }

                    phone = phone?.Trim();
                    if (phone == "Not Specified" || string.IsNullOrWhiteSpace(phone))
                    {
                        phone = null;
                    }

                    if (!string.IsNullOrEmpty(phone))
                    {
                        if (!Regex.IsMatch(phone, @"^09[0-9]{8}$"))
                        {
                            lblMessage.Text = "❌ Invalid Syrian phone number. Format: 09XXXXXXXX (10 digits starting with 09)";
                            lblMessage.ForeColor = System.Drawing.Color.Red;
                            return;
                        }

                        if (IsPhoneExistsExcept(phone, storeId))
                        {
                            lblMessage.Text = "❌ Phone number already exists. Please use a different number.";
                            lblMessage.ForeColor = System.Drawing.Color.Red;
                            return;
                        }
                    }

                    if (IsStoreNameExistsExcept(storeName.Trim(), storeId))
                    {
                        lblMessage.Text = "❌ Store name already exists. Please choose a different name.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        return;
                    }

                    if (!string.IsNullOrEmpty(managerId))
                    {
                        if (IsManagerAlreadyAssignedExcept(int.Parse(managerId), storeId))
                        {
                            lblMessage.Text = "❌ This manager is already assigned to another store.";
                            lblMessage.ForeColor = System.Drawing.Color.Red;
                            return;
                        }
                    }

                    address = address?.Trim();
                    if (address == "Not Specified" || string.IsNullOrWhiteSpace(address))
                    {
                        address = null;
                    }

                    string cityName = null;
                    if (!string.IsNullOrEmpty(cityId))
                    {
                        cityName = GetCityNameById(cityId);
                    }

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();

                        string getOldManagerQuery = "SELECT manager_id FROM STORE WHERE store_id = @store_id";
                        SqlCommand getOldManagerCmd = new SqlCommand(getOldManagerQuery, conn);
                        getOldManagerCmd.Parameters.AddWithValue("@store_id", storeId);
                        object oldManagerIdObj = getOldManagerCmd.ExecuteScalar();
                        int? oldManagerId = (oldManagerIdObj != null && oldManagerIdObj != DBNull.Value)
                            ? (int?)Convert.ToInt32(oldManagerIdObj)
                            : null;

                        if (oldManagerId.HasValue)
                        {
                            string releaseOldManagerQuery = @"
                            UPDATE PERSONAL_INFORMATION
                            SET stores_id = NULL
                            WHERE personal_id = @old_manager_id";

                            SqlCommand releaseOldManagerCmd = new SqlCommand(releaseOldManagerQuery, conn);
                            releaseOldManagerCmd.Parameters.AddWithValue("@old_manager_id", oldManagerId.Value);
                            releaseOldManagerCmd.ExecuteNonQuery();
                        }

                        string updateStoreQuery = @"UPDATE STORE 
                           SET store_name = @store_name,
                               city = @city, 
                               address = @address,
                               phone = @phone,
                               manager_id = @manager_id 
                           WHERE store_id = @store_id";

                        SqlCommand updateStoreCmd = new SqlCommand(updateStoreQuery, conn);
                        updateStoreCmd.Parameters.AddWithValue("@store_name", storeName.Trim());

                        if (string.IsNullOrEmpty(cityName))
                            updateStoreCmd.Parameters.AddWithValue("@city", DBNull.Value);
                        else
                            updateStoreCmd.Parameters.AddWithValue("@city", cityName);

                        if (string.IsNullOrEmpty(address))
                            updateStoreCmd.Parameters.AddWithValue("@address", DBNull.Value);
                        else
                            updateStoreCmd.Parameters.AddWithValue("@address", address);

                        if (string.IsNullOrEmpty(phone))
                            updateStoreCmd.Parameters.AddWithValue("@phone", DBNull.Value);
                        else
                            updateStoreCmd.Parameters.AddWithValue("@phone", phone);

                        if (string.IsNullOrEmpty(managerId))
                            updateStoreCmd.Parameters.AddWithValue("@manager_id", DBNull.Value);
                        else
                            updateStoreCmd.Parameters.AddWithValue("@manager_id", int.Parse(managerId));

                        updateStoreCmd.Parameters.AddWithValue("@store_id", storeId);
                        int rowsAffected = updateStoreCmd.ExecuteNonQuery();

                        if (!string.IsNullOrEmpty(managerId))
                        {
                            string assignNewManagerQuery = @"
                            UPDATE PERSONAL_INFORMATION
                            SET stores_id = @store_id
                            WHERE personal_id = @manager_id";

                            SqlCommand assignNewManagerCmd = new SqlCommand(assignNewManagerQuery, conn);
                            assignNewManagerCmd.Parameters.AddWithValue("@store_id", storeId);
                            assignNewManagerCmd.Parameters.AddWithValue("@manager_id", int.Parse(managerId));
                            assignNewManagerCmd.ExecuteNonQuery();
                        }

                        if (rowsAffected > 0)
                        {
                            GridView1.EditIndex = -1;
                            BindGridView();
                            lblMessage.Text = $"✅ Store '{storeName}' updated successfully";
                            lblMessage.ForeColor = System.Drawing.Color.Green;
                        }
                    }
                }
                catch (Exception ex)
                {
                    lblMessage.Text = $"❌ Update error: {ex.Message}";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }

            private string GetCityNameById(string provinceId)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = "SELECT province_name FROM PROVINCE WHERE province_id = @province_id";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@province_id", int.Parse(provinceId));

                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        return result != null ? result.ToString() : null;
                    }
                }
                catch
                {
                    return null;
                }
            }

            // ✅ ⭐⭐⭐ الكود الجديد للـ Authorization - بداية ⭐⭐⭐

            protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
            {
                // ✅ تحقق من الصلاحيات قبل الحذف
                if (!IsUserManager())
                {
                    lblMessage.Text = "❌ Access Denied! Only managers can delete stores.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    e.Cancel = true;
                    return;
                }

                try
                {
                    int storeId = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string checkQuery = @"
                        SELECT 
                            (SELECT COUNT(*) FROM WAREHOUSE_STORE WHERE store_id = @store_id) AS warehouse_count,
                            (SELECT COUNT(*) FROM PRODUCT_STORE WHERE store_id = @store_id) AS product_count";

                        SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                        checkCmd.Parameters.AddWithValue("@store_id", storeId);

                        conn.Open();
                        SqlDataReader reader = checkCmd.ExecuteReader();

                        if (reader.Read())
                        {
                            int warehouseCount = Convert.ToInt32(reader["warehouse_count"]);
                            int productCount = Convert.ToInt32(reader["product_count"]);

                            reader.Close();

                            if (warehouseCount > 0 || productCount > 0)
                            {
                                lblMessage.Text = "❌ Cannot delete store because it is linked to warehouses or products";
                                lblMessage.ForeColor = System.Drawing.Color.Red;
                                return;
                            }
                        }

                        string releaseEmployeesQuery = @"
                        UPDATE PERSONAL_INFORMATION
                        SET stores_id = NULL
                        WHERE stores_id = @store_id";

                        SqlCommand releaseCmd = new SqlCommand(releaseEmployeesQuery, conn);
                        releaseCmd.Parameters.AddWithValue("@store_id", storeId);
                        int employeesReleased = releaseCmd.ExecuteNonQuery();

                        string deleteQuery = "DELETE FROM STORE WHERE store_id = @store_id";
                        SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn);
                        deleteCmd.Parameters.AddWithValue("@store_id", storeId);
                        int rowsAffected = deleteCmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            lblMessage.Text = employeesReleased > 0
                                ? $"✅ Store deleted successfully ({employeesReleased} employees released)"
                                : "✅ Store deleted successfully";
                            lblMessage.ForeColor = System.Drawing.Color.Green;
                        }
                    }
                    BindGridView();
                }
                catch (Exception ex)
                {
                    lblMessage.Text = $"❌ Delete error: {ex.Message}";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }

            protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    e.Row.Attributes["onmouseover"] = "this.style.cursor='pointer'; this.style.backgroundColor='#f8f9fa'";
                    e.Row.Attributes["onmouseout"] = "this.style.backgroundColor=''";

                    if (e.Row.RowIndex == GridView1.EditIndex)
                    {
                        e.Row.CssClass = "edit-row";
                    }

                    // ✅ إخفاء زر الحذف للموظفين العاديين
                    LinkButton lnkDelete = (LinkButton)e.Row.FindControl("lnkDelete");
                    if (lnkDelete != null)
                    {
                        if (!IsUserManager())
                        {
                            lnkDelete.Visible = false;
                        }
                        else
                        {
                            object storeNameData = DataBinder.Eval(e.Row.DataItem, "store_name");
                            string storeName = storeNameData != null ? storeNameData.ToString() : "";
                            lnkDelete.Attributes["onclick"] = $"return confirm('Are you sure you want to delete store {storeName}?');";
                        }
                    }
                }
            }

            /// <summary>
            /// ✅ Helper Method: تحقق إذا المستخدم مدير
            /// </summary>
            private bool IsUserManager()
            {
                if (Session["RoleName"] != null)
                {
                    string roleName = Session["RoleName"].ToString().ToLower();
                    return roleName.Contains("admin");
                }
                return false;
            }

            // ✅ ⭐⭐⭐ الكود الجديد للـ Authorization - نهاية ⭐⭐⭐

            protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
            {
                if (e.CommandName == "ViewDetails")
                {
                    int storeId = Convert.ToInt32(e.CommandArgument);
                    Response.Redirect($"StoreDetails.aspx?id={storeId}");
                }
            }

            protected void btnSearch_Click(object sender, EventArgs e)
            {
                GridView1.PageIndex = 0;
                BindGridView();
                lblMessage.Text = "";
            }

            protected void btnShowAll_Click(object sender, EventArgs e)
            {
                ClearSearchFields();
                GridView1.PageIndex = 0;
                BindGridView();
                lblMessage.Text = "All records displayed";
            }

            protected void btnClear_Click(object sender, EventArgs e)
            {
                ClearSearchFields();
                GridView1.PageIndex = 0;
                BindGridView();
                lblMessage.Text = "Search fields cleared";
            }

            protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
            {
                GridView1.PageIndex = e.NewPageIndex;
                BindGridView();
            }

            protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
            {
                GridView1.PageSize = int.Parse(ddlPageSize.SelectedValue);
                GridView1.PageIndex = 0;
                BindGridView();
            }

            private bool IsStoreNameExistsExcept(string storeName, int exceptStoreId)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = "SELECT COUNT(*) FROM STORE WHERE store_name = @store_name AND store_id != @store_id";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@store_name", storeName);
                        cmd.Parameters.AddWithValue("@store_id", exceptStoreId);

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

            private bool IsPhoneExistsExcept(string phone, int exceptStoreId)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = "SELECT COUNT(*) FROM STORE WHERE phone = @phone AND store_id != @store_id";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@phone", phone);
                        cmd.Parameters.AddWithValue("@store_id", exceptStoreId);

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

            private bool IsManagerAlreadyAssignedExcept(int managerId, int exceptStoreId)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = "SELECT COUNT(*) FROM STORE WHERE manager_id = @manager_id AND store_id != @store_id";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@manager_id", managerId);
                        cmd.Parameters.AddWithValue("@store_id", exceptStoreId);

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

            private void UpdatePageInfo()
            {
                if (GridView1.Rows.Count > 0)
                {
                    int currentPage = GridView1.PageIndex + 1;
                    int totalPages = GridView1.PageCount;
                    int startRecord = (GridView1.PageIndex * GridView1.PageSize) + 1;
                    int endRecord = startRecord + GridView1.Rows.Count - 1;

                    lblPageInfo.Text = $"Page {currentPage} of {totalPages} (Records {startRecord}-{endRecord})";
                }
                else
                {
                    lblPageInfo.Text = "No records to display";
                }
            }

            private void ClearSearchFields()
            {
                txtStoreName.Text = "";
                ddlCitySearch.SelectedIndex = 0;
                txtPhone.Text = "";
                txtManager.Text = "";
            }
        }
    }