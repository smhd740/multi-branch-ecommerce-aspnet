using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WP2_PROJECT.HR_BY_Omar_Oudeh
{
    public partial class EmployeeRegister : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["STORE_DBConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
             
                HideAllAlerts();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            
            if (!Page.IsValid)
            {
                ShowAlert(alertError, "❌ Please fix validation errors before saving");
                return;
            }

            
            if (!string.IsNullOrEmpty(txtBirthDate.Text))
            {
                DateTime birthDate = Convert.ToDateTime(txtBirthDate.Text);
                int age = CalculateAge(birthDate);

                if (age < 18 || age > 60)
                {
                    ShowAlert(alertError, "❌ Employee age must be between 18 and 60 years");
                    return;
                }
            }

            
            string departmentName = ddlDepartment.SelectedValue;

            if (departmentName == "Stores" && string.IsNullOrEmpty(ddlStore.SelectedValue))
            {
                ShowAlert(alertError, "❌ Store is required for Stores department");
                return;
            }

            if (departmentName == "Warehouses" && string.IsNullOrEmpty(ddlWarehouse.SelectedValue))
            {
                ShowAlert(alertError, "❌ Warehouse is required for Warehouses department");
                return;
            }

            
            try
            {
                
                string firstName = txtFirstName.Text.Trim();
                string lastName = txtLastName.Text.Trim();
                string father = string.IsNullOrEmpty(txtFather.Text.Trim()) ? null : txtFather.Text.Trim();
                string mother = string.IsNullOrEmpty(txtMother.Text.Trim()) ? null : txtMother.Text.Trim();
                string nationalID = txtNationalID.Text.Trim();
                DateTime birthDate = Convert.ToDateTime(txtBirthDate.Text);
                string gender = ddlGender.SelectedValue;
                string phone = string.IsNullOrEmpty(txtPhone.Text.Trim()) ? null : txtPhone.Text.Trim();
                string email = string.IsNullOrEmpty(txtEmail.Text.Trim()) ? null : txtEmail.Text.Trim();
                string address = string.IsNullOrEmpty(txtAddress.Text.Trim()) ? null : txtAddress.Text.Trim();
                decimal? salary = string.IsNullOrEmpty(txtSalary.Text.Trim()) ? (decimal?)null : Convert.ToDecimal(txtSalary.Text.Trim());

               
                string departmentNameValue = string.IsNullOrEmpty(ddlDepartment.SelectedValue) ? null : ddlDepartment.SelectedValue;
                string status = ddlStatus.SelectedValue;

                
                string storeName = null;
                string warehouseName = null;

                if (departmentNameValue == "Stores" && !string.IsNullOrEmpty(ddlStore.SelectedValue))
                {
                    storeName = ddlStore.SelectedValue;
                }
                else if (departmentNameValue == "Warehouses" && !string.IsNullOrEmpty(ddlWarehouse.SelectedValue))
                {
                    warehouseName = ddlWarehouse.SelectedValue;
                }

                
                string photoBase64 = null;
                if (fuPhoto.HasFile)
                {
                    if (fuPhoto.PostedFile.ContentLength <= 5242880) 
                    {
                        byte[] photoBytes = fuPhoto.FileBytes;
                        photoBase64 = Convert.ToBase64String(photoBytes);
                    }
                    else
                    {
                        ShowAlert(alertError, "❌ Photo size must be less than 5MB");
                        return;
                    }
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                   
                    int roleId = GetRoleId(conn, "employee");

                    
                    int? departmentId = GetDepartmentId(conn, departmentNameValue);

                    
                    int? statusId = GetEmployeeStatusId(conn, status);
                    if (!statusId.HasValue)
                    {
                        ShowAlert(alertError, "❌ Invalid employee status selected");
                        return;
                    }

                    
                    int? storeId = GetStoreId(conn, storeName);

                    
                    int? warehouseId = GetWarehouseId(conn, warehouseName);

                    
                    string insertQuery = @"
                        INSERT INTO PERSONAL_INFORMATION 
                        (firstName, lastName, father, mother, national_number, birthday, gender,
                         phone, email, address, upload_file, salary,
                         role_id, department_id, employee_status_id, stores_id, warehouse_id)
                        VALUES 
                        (@FirstName, @LastName, @Father, @Mother, @NationalNumber, @Birthday, @Gender,
                         @Phone, @Email, @Address, @Photo, @Salary,
                         @RoleId, @DepartmentId, @StatusId, @StoreId, @WarehouseId)";

                    SqlCommand cmd = new SqlCommand(insertQuery, conn);

                    
                    cmd.Parameters.AddWithValue("@FirstName", firstName);
                    cmd.Parameters.AddWithValue("@LastName", lastName);
                    cmd.Parameters.AddWithValue("@NationalNumber", nationalID);
                    cmd.Parameters.AddWithValue("@Birthday", birthDate);
                    cmd.Parameters.AddWithValue("@Gender", gender);
                    cmd.Parameters.AddWithValue("@RoleId", roleId);
                    cmd.Parameters.AddWithValue("@StatusId", statusId.Value);

                    
                    cmd.Parameters.AddWithValue("@Father", (object)father ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Mother", (object)mother ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Phone", (object)phone ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Email", (object)email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Address", (object)address ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Photo", photoBase64 != null ? (object)photoBase64 : DBNull.Value);
                    cmd.Parameters.AddWithValue("@Salary", salary.HasValue ? (object)salary.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@DepartmentId", departmentId.HasValue ? (object)departmentId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@StoreId", storeId.HasValue ? (object)storeId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@WarehouseId", warehouseId.HasValue ? (object)warehouseId.Value : DBNull.Value);

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        ShowAlert(alertSuccess, $"✅ Employee {firstName} {lastName} registered successfully!");
                        ClearForm();
                        GridView2.DataBind();
                    }
                    else
                    {
                        ShowAlert(alertError, "❌ Failed to register employee. Please try again.");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert(alertError, "❌ Error: " + ex.Message);
            }
        }

        
        protected void cvNationalID_ServerValidate(object source, ServerValidateEventArgs args)
        {
            string nationalID = args.Value;

            if (string.IsNullOrEmpty(nationalID))
            {
                args.IsValid = true;
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM PERSONAL_INFORMATION WHERE national_number = @NationalID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@NationalID", nationalID);

                conn.Open();
                int count = (int)cmd.ExecuteScalar();

                args.IsValid = (count == 0);
            }
        }

        
        protected void cvEmail_ServerValidate(object source, ServerValidateEventArgs args)
        {
            string email = args.Value;

            if (string.IsNullOrEmpty(email))
            {
                args.IsValid = true;
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM PERSONAL_INFORMATION WHERE email = @Email";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email);

                conn.Open();
                int count = (int)cmd.ExecuteScalar();

                args.IsValid = (count == 0);
            }
        }

        
        private int CalculateAge(DateTime birthDate)
        {
            int age = DateTime.Now.Year - birthDate.Year;
            if (DateTime.Now.DayOfYear < birthDate.DayOfYear)
                age--;
            return age;
        }

        
        private int GetRoleId(SqlConnection conn, string roleType)
        {
            string query = "SELECT role_id FROM ROLE WHERE type = @Type";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Type", roleType);

            object result = cmd.ExecuteScalar();
            if (result != null)
                return Convert.ToInt32(result);

            throw new Exception($"Role '{roleType}' not found in database");
        }

        
        private int? GetDepartmentId(SqlConnection conn, string departmentName)
        {
            if (string.IsNullOrEmpty(departmentName))
                return null;

            string query = "SELECT department_id FROM DEPARTMENT WHERE department_name = @Name";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Name", departmentName);

            object result = cmd.ExecuteScalar();
            return result != null ? (int?)Convert.ToInt32(result) : null;
        }

        
        private int? GetEmployeeStatusId(SqlConnection conn, string status)
        {
            if (string.IsNullOrEmpty(status))
                return null;

            string query = "SELECT employee_status_id FROM EMPLOYEE_STATUS WHERE status = @Status";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Status", status);

            object result = cmd.ExecuteScalar();
            return result != null ? (int?)Convert.ToInt32(result) : null;
        }

        
        private int? GetStoreId(SqlConnection conn, string storeName)
        {
            if (string.IsNullOrEmpty(storeName))
                return null;

            string query = "SELECT store_id FROM STORE WHERE store_name = @Name";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Name", storeName);

            object result = cmd.ExecuteScalar();
            return result != null ? (int?)Convert.ToInt32(result) : null;
        }

        
        private int? GetWarehouseId(SqlConnection conn, string warehouseName)
        {
            if (string.IsNullOrEmpty(warehouseName))
                return null;

            string query = "SELECT warehouse_id FROM WAREHOUSE WHERE warehouse_name = @Name";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Name", warehouseName);

            object result = cmd.ExecuteScalar();
            return result != null ? (int?)Convert.ToInt32(result) : null;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
            HideAllAlerts();
        }

        
        private void ClearForm()
        {
            txtFirstName.Text = string.Empty;
            txtLastName.Text = string.Empty;
            txtFather.Text = string.Empty;
            txtMother.Text = string.Empty;
            txtNationalID.Text = string.Empty;
            txtBirthDate.Text = string.Empty;
            ddlGender.SelectedIndex = 0;
            txtPhone.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtAddress.Text = string.Empty;
            txtSalary.Text = string.Empty;
            ddlDepartment.SelectedIndex = 0;
            ddlStatus.SelectedIndex = 0;
            ddlStore.SelectedIndex = 0;
            ddlWarehouse.SelectedIndex = 0;
        }

        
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

            
            return "data:image/jpeg;base64," + fileValue;
        }

        private void HideAllAlerts()
        {
            alertSuccess.Style["display"] = "none";
            alertError.Style["display"] = "none";
        }
        
        protected void GridView2_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                
                string roleName = Session["RoleName"] != null ? Session["RoleName"].ToString() : "";

                
                LinkButton btnDelete = (LinkButton)e.Row.FindControl("btnDelete");
                if (btnDelete != null && roleName.ToLower() != "admin")
                {
                    btnDelete.Visible = false;
                }
            }
        }
    }
}