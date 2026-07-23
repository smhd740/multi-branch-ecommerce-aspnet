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
    public partial class ViewEmployees : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["STORE_DBConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Hide alerts on initial load
                HideAllAlerts();

                // Load all employees initially
                BindGridView();
            }
        }

        // البحث المتقدم مع فلاتر متعددة
        private void BindGridView()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = BuildSearchQuery();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    AddSearchParameters(cmd);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    GridView1.DataSource = dt;
                    GridView1.DataBind();

                    // Update result count
                    lblResultCount.Text = dt.Rows.Count.ToString();

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                ShowAlert(alertError, "Error loading data: " + ex.Message);
            }
        }

        // بناء استعلام البحث الديناميكي
        private string BuildSearchQuery()
        {
            string baseQuery = @"
                SELECT p.personal_id, p.firstname, p.lastname, p.national_number, 
                       p.birthday, p.phone, p.email, p.address, p.upload_file,
                       d.department_name, es.status, 
                       s.store_name, w.warehouse_name
                FROM personal_information p
                INNER JOIN role r ON p.role_id = r.role_id
                LEFT JOIN department d ON p.department_id = d.department_id
                LEFT JOIN employee_status es ON p.employee_status_id = es.employee_status_id
                LEFT JOIN store s ON p.stores_id = s.store_id
                LEFT JOIN warehouse w ON p.warehouse_id = w.warehouse_id
                WHERE r.type = 'Employee'";

            // إضافة فلاتر البحث
            if (!string.IsNullOrEmpty(txtFirstName.Text.Trim()))
                baseQuery += " AND p.firstname LIKE '%' + @FirstName + '%'";

            if (!string.IsNullOrEmpty(txtLastName.Text.Trim()))
                baseQuery += " AND p.lastname LIKE '%' + @LastName + '%'";

            if (!string.IsNullOrEmpty(txtNationalID.Text.Trim()))
                baseQuery += " AND p.national_number LIKE '%' + @NationalID + '%'";

            if (!string.IsNullOrEmpty(txtEmail.Text.Trim()))
                baseQuery += " AND p.email LIKE '%' + @Email + '%'";

            if (!string.IsNullOrEmpty(txtPhone.Text.Trim()))
                baseQuery += " AND p.phone LIKE '%' + @Phone + '%'";

            if (!string.IsNullOrEmpty(ddlDepartment.SelectedValue))
                baseQuery += " AND d.department_name = @Department";

            if (!string.IsNullOrEmpty(ddlStatus.SelectedValue))
                baseQuery += " AND es.status = @Status";

            if (!string.IsNullOrEmpty(ddlStore.SelectedValue))
                baseQuery += " AND s.store_name = @Store";

            if (!string.IsNullOrEmpty(ddlWarehouse.SelectedValue))
                baseQuery += " AND w.warehouse_name = @Warehouse";

            baseQuery += " ORDER BY p.personal_id DESC";
            return baseQuery;
        }

        // إضافة المعاملات للاستعلام (Prepared Statements)
        private void AddSearchParameters(SqlCommand cmd)
        {
            if (!string.IsNullOrEmpty(txtFirstName.Text.Trim()))
                cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());

            if (!string.IsNullOrEmpty(txtLastName.Text.Trim()))
                cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim());

            if (!string.IsNullOrEmpty(txtNationalID.Text.Trim()))
                cmd.Parameters.AddWithValue("@NationalID", txtNationalID.Text.Trim());

            if (!string.IsNullOrEmpty(txtEmail.Text.Trim()))
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());

            if (!string.IsNullOrEmpty(txtPhone.Text.Trim()))
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());

            if (!string.IsNullOrEmpty(ddlDepartment.SelectedValue))
                cmd.Parameters.AddWithValue("@Department", ddlDepartment.SelectedValue);

            if (!string.IsNullOrEmpty(ddlStatus.SelectedValue))
                cmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue);

            if (!string.IsNullOrEmpty(ddlStore.SelectedValue))
                cmd.Parameters.AddWithValue("@Store", ddlStore.SelectedValue);

            if (!string.IsNullOrEmpty(ddlWarehouse.SelectedValue))
                cmd.Parameters.AddWithValue("@Warehouse", ddlWarehouse.SelectedValue);
        }

        // زر البحث
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            HideAllAlerts();
            BindGridView();
            ShowAlert(alertInfo, "Search completed - " + lblResultCount.Text + " results found");
        }

        // زر عرض الكل
        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            ClearSearchFields();
            BindGridView();
            ShowAlert(alertInfo, "Showing all employees - " + lblResultCount.Text + " total");
        }

        // زر مسح الفلاتر
        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearSearchFields();
            BindGridView();
            ShowAlert(alertInfo, "Search filters cleared");
        }

        // مسح حقول البحث
        private void ClearSearchFields()
        {
            txtFirstName.Text = string.Empty;
            txtLastName.Text = string.Empty;
            txtNationalID.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtPhone.Text = string.Empty;
            ddlDepartment.SelectedIndex = 0;
            ddlStatus.SelectedIndex = 0;
            ddlStore.SelectedIndex = 0;
            ddlWarehouse.SelectedIndex = 0;
        }

        // تفعيل وضع التعديل
        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            BindGridView();
            ShowAlert(alertInfo, "Edit mode activated - You can now modify the employee data");
        }

        // إلغاء التعديل
        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            BindGridView();
            ShowAlert(alertInfo, "Edit cancelled");
        }

        // تحديث بيانات الموظف
        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                int personId = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);

                // الحصول على القيم من الـ TextBoxes
                string firstName = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("txtFirstName")).Text.Trim();
                string lastName = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("txtLastName")).Text.Trim();
                string nationalID = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("txtNationalID")).Text.Trim();
                string phone = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("txtPhone")).Text.Trim();
                string email = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("txtEmail")).Text.Trim();

                // التحقق من الحقول المطلوبة
                if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(nationalID))
                {
                    ShowAlert(alertError, "First Name, Last Name and National ID are required");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // استخدام Prepared Statement
                    string query = @"UPDATE personal_information 
                                   SET firstname = @FirstName, 
                                       lastname = @LastName, 
                                       national_number = @NationalID,
                                       phone = @Phone, 
                                       email = @Email
                                   WHERE personal_id = @PersonID";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@FirstName", firstName);
                    cmd.Parameters.AddWithValue("@LastName", lastName);
                    cmd.Parameters.AddWithValue("@NationalID", nationalID);
                    cmd.Parameters.AddWithValue("@Phone", string.IsNullOrEmpty(phone) ? DBNull.Value : (object)phone);
                    cmd.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(email) ? DBNull.Value : (object)email);
                    cmd.Parameters.AddWithValue("@PersonID", personId);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        GridView1.EditIndex = -1;
                        BindGridView();
                        ShowAlert(alertSuccess, $"Employee {firstName} {lastName} updated successfully!");
                    }
                    else
                    {
                        ShowAlert(alertError, "No changes were made");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert(alertError, "Update error: " + ex.Message);
            }
        }

        // حذف الموظف
        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int personId = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // التحقق من عدم ارتباط الموظف بأي قسم (حسب متطلبات المشروع)
                    string checkQuery = "SELECT department_id FROM personal_information WHERE personal_id = @PersonID";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@PersonID", personId);

                    conn.Open();
                    object deptId = checkCmd.ExecuteScalar();

                    if (deptId != null && deptId != DBNull.Value)
                    {
                        ShowAlert(alertError, "Cannot delete employee - Employee is assigned to a department. Please unassign first.");
                        return;
                    }

                    // حذف الموظف
                    string deleteQuery = "DELETE FROM personal_information WHERE personal_id = @PersonID";
                    SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn);
                    deleteCmd.Parameters.AddWithValue("@PersonID", personId);

                    int rowsAffected = deleteCmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        BindGridView();
                        ShowAlert(alertSuccess, "Employee deleted successfully");
                    }
                    else
                    {
                        ShowAlert(alertError, "Delete failed - Employee not found");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert(alertError, "Delete error: " + ex.Message);
            }
        }

        // تنسيق الصفوف
        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // جلب role من الـ Session
                string roleName = Session["RoleName"] != null ? Session["RoleName"].ToString() : "";

                // إضافة تأكيد للحذف (الكود الموجود عندك)
                LinkButton lnkDelete = (LinkButton)e.Row.FindControl("lnkDelete");
                if (lnkDelete != null && e.Row.RowIndex != GridView1.EditIndex)
                {
                    object firstNameData = DataBinder.Eval(e.Row.DataItem, "firstname");
                    object lastNameData = DataBinder.Eval(e.Row.DataItem, "lastname");

                    string firstName = firstNameData != null ? firstNameData.ToString() : "";
                    string lastName = lastNameData != null ? lastNameData.ToString() : "";

                    lnkDelete.Attributes["onclick"] = $"return confirm('Are you sure you want to delete employee {firstName} {lastName}?');";

                    // 👇 أضف هذا الكود لإخفاء زر الحذف للـ Employee
                    if (roleName.ToLower() != "admin")
                    {
                        lnkDelete.Visible = false;
                    }
                }

                
            }
        }

        // التنقل بين الصفحات
        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            BindGridView();
        }

        // Helper Methods لإظهار وإخفاء الرسائل
        private void ShowAlert(System.Web.UI.HtmlControls.HtmlGenericControl alert, string message)
        {
            HideAllAlerts();
            alert.InnerHtml = message;
            alert.Style["display"] = "block";
        }
        protected string GetImageUrl(object uploadFile)
        {
            if (uploadFile == null || uploadFile == DBNull.Value)
                return "~/images/default-avatar.png";

            string fileValue = uploadFile.ToString();

            if (string.IsNullOrWhiteSpace(fileValue))
                return "~/images/default-avatar.png";

            // القيمة مخزنة كـ Base64 string مباشرة
            return "data:image/jpeg;base64," + fileValue;
        }
        private void HideAllAlerts()
        {
            alertSuccess.Style["display"] = "none";
            alertError.Style["display"] = "none";
            alertInfo.Style["display"] = "none";
        }
    }
}