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
    public partial class DepartmentManagement : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["STORE_DBConnectionString"].ConnectionString;
        private int EditDepartmentId
        {
            get { return ViewState["EditDepartmentId"] != null ? (int)ViewState["EditDepartmentId"] : 0; }
            set { ViewState["EditDepartmentId"] = value; }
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
                ShowMessage("⛔ Access Denied - Only HR Managers can manage departments", "danger");
                Response.Redirect("~/Dashboard.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadDepartments();
            }
        }

        // ✅ Load all departments
        private void LoadDepartments()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT department_id, department_name FROM DEPARTMENT ORDER BY department_name";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    gvDepartments.DataSource = dt;
                    gvDepartments.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("❌ Error loading departments: " + ex.Message, "danger");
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
                string departmentName = txtDepartmentName.Text.Trim();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    if (EditDepartmentId > 0)
                    {
                        // ✅ Update existing department
                        string updateQuery = @"UPDATE DEPARTMENT 
                                             SET department_name = @DepartmentName 
                                             WHERE department_id = @DepartmentId";

                        SqlCommand cmd = new SqlCommand(updateQuery, conn);
                        cmd.Parameters.AddWithValue("@DepartmentName", departmentName);
                        cmd.Parameters.AddWithValue("@DepartmentId", EditDepartmentId);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            ShowMessage($"✅ Department '{departmentName}' updated successfully!", "success");
                            ResetForm();
                            LoadDepartments();
                        }
                        else
                        {
                            ShowMessage("❌ Failed to update department", "danger");
                        }
                    }
                    else
                    {
                        // ✅ Insert new department
                        string insertQuery = "INSERT INTO DEPARTMENT (department_name) VALUES (@DepartmentName)";
                        SqlCommand cmd = new SqlCommand(insertQuery, conn);
                        cmd.Parameters.AddWithValue("@DepartmentName", departmentName);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            ShowMessage($"✅ Department '{departmentName}' added successfully!", "success");
                            ResetForm();
                            LoadDepartments();
                        }
                        else
                        {
                            ShowMessage("❌ Failed to add department", "danger");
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
        protected void gvDepartments_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int departmentId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditDept")
            {
                EditDepartment(departmentId);
            }
            else if (e.CommandName == "DeleteDept")
            {
                DeleteDepartment(departmentId);
            }
        }

        // ✅ Edit Department
        private void EditDepartment(int departmentId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT department_name FROM DEPARTMENT WHERE department_id = @DepartmentId";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@DepartmentId", departmentId);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtDepartmentName.Text = reader["department_name"].ToString();
                        EditDepartmentId = departmentId;
                        lblFormTitle.Text = "✏️ Edit Department";
                        btnSave.Text = "💾 Update";

                        ShowMessage("ℹ️ Editing department. Modify the name and click Update.", "info");
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("❌ Error: " + ex.Message, "danger");
            }
        }

        // ✅ Delete Department
        private void DeleteDepartment(int departmentId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // ✅ Check if department has employees
                    string checkQuery = "SELECT COUNT(*) FROM PERSONAL_INFORMATION WHERE department_id = @DepartmentId";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@DepartmentId", departmentId);

                    int employeeCount = (int)checkCmd.ExecuteScalar();

                    if (employeeCount > 0)
                    {
                        ShowMessage($"❌ Cannot delete department. It has {employeeCount} employee(s) assigned. Please reassign them first.", "danger");
                        return;
                    }

                    // ✅ Delete department
                    string deleteQuery = "DELETE FROM DEPARTMENT WHERE department_id = @DepartmentId";
                    SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn);
                    deleteCmd.Parameters.AddWithValue("@DepartmentId", departmentId);

                    int result = deleteCmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        ShowMessage("✅ Department deleted successfully!", "success");
                        LoadDepartments();
                    }
                    else
                    {
                        ShowMessage("❌ Failed to delete department", "danger");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("❌ Error: " + ex.Message, "danger");
            }
        }

        // ✅ CustomValidator - Check duplicate department name
        protected void cvDepartmentName_ServerValidate(object source, ServerValidateEventArgs args)
        {
            string departmentName = args.Value.Trim();

            if (string.IsNullOrEmpty(departmentName))
            {
                args.IsValid = true;
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT COUNT(*) FROM DEPARTMENT WHERE department_name = @DepartmentName AND department_id != @DepartmentId";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@DepartmentName", departmentName);
                    cmd.Parameters.AddWithValue("@DepartmentId", EditDepartmentId);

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

        // ✅ Get employee count for department
        protected string GetEmployeeCount(object departmentId)
        {
            if (departmentId == null || departmentId == DBNull.Value)
                return "0";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT COUNT(*) FROM PERSONAL_INFORMATION WHERE department_id = @DepartmentId";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@DepartmentId", departmentId);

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
            txtDepartmentName.Text = string.Empty;
            EditDepartmentId = 0;
            lblFormTitle.Text = "➕ Add New Department";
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