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
    public partial class EmployeeStatus : System.Web.UI.Page
    {
        // Connection string from Web.config
        string connectionString = ConfigurationManager.ConnectionStrings["STORE_DBConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if user is logged in
            if (Session["Username"] == null)
            {
                Response.Redirect("~/login.aspx");
            }

            if (!IsPostBack)
            {
                LoadDepartments();
                LoadEmployeeStatuses();
                LoadEmployees();
            }
        }

        // ⭐ Load departments using Stored Procedure
        private void LoadDepartments()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetDepartments", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    ddlDepartment.DataSource = reader;
                    ddlDepartment.DataTextField = "department_name";
                    ddlDepartment.DataValueField = "department_id";
                    ddlDepartment.DataBind();
                    ddlDepartment.Items.Insert(0, new ListItem("-- All Departments --", "0"));
                    reader.Close();
                }
            }
        }

        // ⭐ Load employee statuses using Stored Procedure
        private void LoadEmployeeStatuses()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetEmployeeStatuses", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    ddlCurrentStatus.DataSource = reader;
                    ddlCurrentStatus.DataTextField = "status";
                    ddlCurrentStatus.DataValueField = "employee_status_id";
                    ddlCurrentStatus.DataBind();
                    ddlCurrentStatus.Items.Insert(0, new ListItem("-- All Statuses --", "0"));
                    reader.Close();
                }
            }
        }

        // ⭐ Load employees using Stored Procedure with filters
        private void LoadEmployees()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_SearchEmployees", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add parameters for search filters
                    cmd.Parameters.AddWithValue("@FirstName",
                        string.IsNullOrEmpty(txtFirstName.Text) ? (object)DBNull.Value : txtFirstName.Text.Trim());

                    cmd.Parameters.AddWithValue("@LastName",
                        string.IsNullOrEmpty(txtLastName.Text) ? (object)DBNull.Value : txtLastName.Text.Trim());

                    int deptId;
                    cmd.Parameters.AddWithValue("@DepartmentId",
                        int.TryParse(ddlDepartment.SelectedValue, out deptId) && deptId != 0
                        ? (object)deptId
                        : DBNull.Value);

                    int statusId;
                    cmd.Parameters.AddWithValue("@StatusId",
                        int.TryParse(ddlCurrentStatus.SelectedValue, out statusId) && statusId != 0
                        ? (object)statusId
                        : DBNull.Value);

                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    gvEmployees.DataSource = dt;
                    gvEmployees.DataBind();
                }
            }
        }

        // Handle row data bound to populate status dropdown in each row
        protected void gvEmployees_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DropDownList ddlNewStatus = (DropDownList)e.Row.FindControl("ddlNewStatus");

                if (ddlNewStatus != null)
                {
                    // ⭐ Load all available statuses using Stored Procedure
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("sp_GetEmployeeStatuses", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            conn.Open();
                            SqlDataReader reader = cmd.ExecuteReader();
                            ddlNewStatus.DataSource = reader;
                            ddlNewStatus.DataTextField = "status";
                            ddlNewStatus.DataValueField = "employee_status_id";
                            ddlNewStatus.DataBind();
                            reader.Close();
                        }
                    }

                    // Set current status as selected
                    DataRowView drv = (DataRowView)e.Row.DataItem;
                    if (drv["employee_status_id"] != DBNull.Value)
                    {
                        ddlNewStatus.SelectedValue = drv["employee_status_id"].ToString();
                    }
                }
            }
        }

        // Handle update status command
        protected void gvEmployees_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "UpdateStatus")
            {
                int personalId = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = (GridViewRow)((Button)e.CommandSource).NamingContainer;
                DropDownList ddlNewStatus = (DropDownList)row.FindControl("ddlNewStatus");

                if (ddlNewStatus != null)
                {
                    int newStatusId = Convert.ToInt32(ddlNewStatus.SelectedValue);
                    UpdateEmployeeStatus(personalId, newStatusId);
                }
            }
        }

        // ⭐ Update employee status using Stored Procedure
        private void UpdateEmployeeStatus(int personalId, int statusId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_UpdateEmployeeStatus", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@PersonalId", personalId);
                        cmd.Parameters.AddWithValue("@StatusId", statusId);

                        // Return value parameter
                        SqlParameter returnValue = cmd.Parameters.Add("@ReturnVal", SqlDbType.Int);
                        returnValue.Direction = ParameterDirection.ReturnValue;

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        int result = (int)returnValue.Value;

                        if (result == 1)
                        {
                            ShowMessage("Employee status updated successfully!", "success");
                            LoadEmployees();
                        }
                        else if (result == 0)
                        {
                            ShowMessage("Employee not found.", "danger");
                        }
                        else
                        {
                            ShowMessage("Failed to update employee status.", "danger");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
            }
        }

        // Search button click
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        // Clear filters button click
        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtFirstName.Text = string.Empty;
            txtLastName.Text = string.Empty;
            ddlDepartment.SelectedIndex = 0;
            ddlCurrentStatus.SelectedIndex = 0;
            LoadEmployees();
        }

        // Show all employees button click
        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            btnClear_Click(sender, e);
        }

        // Helper method to get image URL
        protected string GetImageUrl(object uploadFile)
        {
            if (uploadFile == null || uploadFile == DBNull.Value)
                return "~/images/default-avatar.png";

            string fileValue = uploadFile.ToString();

            if (string.IsNullOrWhiteSpace(fileValue))
                return "~/images/default-avatar.png";

            return "data:image/jpeg;base64," + fileValue;
        }

        // Helper method to get status CSS class
        protected string GetStatusClass(object status)
        {
            if (status == null || status == DBNull.Value)
                return "status-badge";

            string statusText = status.ToString().ToLower();

            if (statusText.Contains("active") || statusText.Contains("current"))
                return "status-badge status-active";
            else if (statusText.Contains("resigned"))
                return "status-badge status-resigned";
            else if (statusText.Contains("fired"))
                return "status-badge status-fired";
            else if (statusText.Contains("unpaid") || statusText.Contains("leave"))
                return "status-badge status-unpaid-leave";

            return "status-badge";
        }

        // Show message helper method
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