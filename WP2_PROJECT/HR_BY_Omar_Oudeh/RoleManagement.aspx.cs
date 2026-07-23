using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WP2_PROJECT.HR_BY_Omar_Oudeh
{
    public partial class RoleManagement : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["STORE_DBConnectionString"].ConnectionString;

        private int EditRoleId
        {
            get { return ViewState["EditRoleId"] != null ? (int)ViewState["EditRoleId"] : 0; }
            set { ViewState["EditRoleId"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // التحقق من تسجيل الدخول
            if (Session["Username"] == null)
            {
                Response.Redirect("~/login.aspx");
                return;
            }

            // ✅ التحقق من صلاحية المدير فقط
            if (!HR.IsHRManager())
            {
                ShowMessage("⛔ Access Denied - Only HR Managers can manage roles", "danger");
                Response.Redirect("~/Dashboard.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadRoles();
            }
        }

        // ✅ Load all roles
        private void LoadRoles()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT role_id, type FROM ROLE ORDER BY type";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    gvRoles.DataSource = dt;
                    gvRoles.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("❌ Error loading roles: " + ex.Message, "danger");
            }
        }

        // ✅ Save button click
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                ShowMessage("❌ Please fix validation errors", "danger");
                return;
            }

            try
            {
                string roleType = txtRoleType.Text.Trim();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    if (EditRoleId > 0)
                    {
                        // ✅ Update existing role
                        string updateQuery = "UPDATE ROLE SET type = @Type WHERE role_id = @RoleId";
                        SqlCommand cmd = new SqlCommand(updateQuery, conn);
                        cmd.Parameters.AddWithValue("@Type", roleType);
                        cmd.Parameters.AddWithValue("@RoleId", EditRoleId);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            ShowMessage($"✅ Role '{roleType}' updated successfully!", "success");
                            ResetForm();
                            LoadRoles();
                        }
                        else
                        {
                            ShowMessage("❌ Failed to update role", "danger");
                        }
                    }
                    else
                    {
                        // ✅ Insert new role
                        string insertQuery = "INSERT INTO ROLE (type) VALUES (@Type)";
                        SqlCommand cmd = new SqlCommand(insertQuery, conn);
                        cmd.Parameters.AddWithValue("@Type", roleType);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            ShowMessage($"✅ Role '{roleType}' added successfully!", "success");
                            ResetForm();
                            LoadRoles();
                        }
                        else
                        {
                            ShowMessage("❌ Failed to add role", "danger");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("❌ Error: " + ex.Message, "danger");
            }
        }

        // ✅ Cancel button click
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        // ✅ GridView Row Command
        protected void gvRoles_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int roleId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditRole")
            {
                EditRole(roleId);
            }
            else if (e.CommandName == "DeleteRole")
            {
                DeleteRole(roleId);
            }
        }

        // ✅ Edit Role
        private void EditRole(int roleId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT type FROM ROLE WHERE role_id = @RoleId";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@RoleId", roleId);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtRoleType.Text = reader["type"].ToString();
                        EditRoleId = roleId;
                        lblFormTitle.Text = "✏️ Edit Role";
                        btnSave.Text = "💾 Update";

                        ShowMessage("ℹ️ Editing role. Modify the type and click Update.", "info");
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("❌ Error: " + ex.Message, "danger");
            }
        }

        // ✅ Delete Role
        private void DeleteRole(int roleId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // ✅ Check if role has employees
                    string checkQuery = "SELECT COUNT(*) FROM PERSONAL_INFORMATION WHERE role_id = @RoleId";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@RoleId", roleId);

                    int employeeCount = (int)checkCmd.ExecuteScalar();

                    if (employeeCount > 0)
                    {
                        ShowMessage($"❌ Cannot delete role. It has {employeeCount} employee(s) assigned. Please reassign them first.", "danger");
                        return;
                    }

                    // ✅ Delete role
                    string deleteQuery = "DELETE FROM ROLE WHERE role_id = @RoleId";
                    SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn);
                    deleteCmd.Parameters.AddWithValue("@RoleId", roleId);

                    int result = deleteCmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        ShowMessage("✅ Role deleted successfully!", "success");
                        LoadRoles();
                    }
                    else
                    {
                        ShowMessage("❌ Failed to delete role", "danger");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("❌ Error: " + ex.Message, "danger");
            }
        }

        // ✅ CustomValidator - Check duplicate role type
        protected void cvRoleType_ServerValidate(object source, ServerValidateEventArgs args)
        {
            string roleType = args.Value.Trim();

            if (string.IsNullOrEmpty(roleType))
            {
                args.IsValid = true;
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT COUNT(*) FROM ROLE WHERE type = @Type AND role_id != @RoleId";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Type", roleType);
                    cmd.Parameters.AddWithValue("@RoleId", EditRoleId);

                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();

                    args.IsValid = (count == 0);
                }
            }
            catch
            {
                args.IsValid = false;
            }
        }

        // ✅ Get employee count for role
        protected string GetEmployeeCount(object roleId)
        {
            if (roleId == null || roleId == DBNull.Value)
                return "0";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT COUNT(*) FROM PERSONAL_INFORMATION WHERE role_id = @RoleId";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@RoleId", roleId);

                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();

                    return count.ToString() + " employee(s)";
                }
            }
            catch
            {
                return "0";
            }
        }

        // ✅ Reset form
        private void ResetForm()
        {
            txtRoleType.Text = string.Empty;
            EditRoleId = 0;
            lblFormTitle.Text = "➕ Add New Role";
            btnSave.Text = "💾 Save";
            pnlMessage.Visible = false;
        }

        // ✅ Show message
        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            pnlMessage.Visible = true;

            if (type == "success")
                alertBox.Attributes["class"] = "alert alert-success";
            else if (type == "danger")
                alertBox.Attributes["class"] = "alert alert-danger";
            else
                alertBox.Attributes["class"] = "alert alert-info";
        }
    }
}