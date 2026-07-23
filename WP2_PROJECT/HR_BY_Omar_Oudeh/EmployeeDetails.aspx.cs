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
    public partial class EmployeeDetails : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["STORE_DBConnectionString"].ConnectionString;

        private int PersonalId
        {
            get { return ViewState["PersonalId"] != null ? (int)ViewState["PersonalId"] : 0; }
            set { ViewState["PersonalId"] = value; }
        }
        private string FromPage
        {
            get { return ViewState["FromPage"] != null ? ViewState["FromPage"].ToString() : ""; }
            set { ViewState["FromPage"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if user is logged in
            if (Session["Username"] == null)
            {
                Response.Redirect("~/login.aspx");
            }

            if (!IsPostBack)
            {
                FromPage = Request.QueryString["from"];
                if (Request.QueryString["id"] != null)
                {
                    int personalId;
                    if (int.TryParse(Request.QueryString["id"], out personalId))
                    {
                        PersonalId = personalId;
                        LoadEmployeeDetails(personalId);
                        LoadDropDownData();
                    }
                    else
                    {
                        Response.Redirect("EmployeeStatus.aspx");
                    }
                }
                else
                {
                    Response.Redirect("EmployeeStatus.aspx");
                }
            }
        }

        
        private void LoadEmployeeDetails(int personalId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT p.personal_id, p.firstName, p.lastName, p.father, p.mother,
                                       p.national_number, p.birthday, p.gender, p.phone, p.email, 
                                       p.address, p.salary, p.upload_file,
                                       d.department_name, d.department_id,
                                       es.status, es.employee_status_id,
                                       s.store_name, s.store_id,
                                       w.warehouse_name, w.warehouse_id
                                FROM PERSONAL_INFORMATION p
                                LEFT JOIN DEPARTMENT d ON p.department_id = d.department_id
                                LEFT JOIN EMPLOYEE_STATUS es ON p.employee_status_id = es.employee_status_id
                                LEFT JOIN STORE s ON p.stores_id = s.store_id
                                LEFT JOIN WAREHOUSE w ON p.warehouse_id = w.warehouse_id
                                WHERE p.personal_id = @PersonalId";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PersonalId", personalId);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        
                        lblPersonalID.Text = reader["personal_id"].ToString();
                        lblFirstName.Text = reader["firstName"].ToString();
                        txtFirstName.Text = reader["firstName"].ToString();

                        lblLastName.Text = reader["lastName"].ToString();
                        txtLastName.Text = reader["lastName"].ToString();

                        lblFather.Text = reader["father"] != DBNull.Value ? reader["father"].ToString() : "N/A";
                        txtFather.Text = reader["father"] != DBNull.Value ? reader["father"].ToString() : "";

                        lblMother.Text = reader["mother"] != DBNull.Value ? reader["mother"].ToString() : "N/A";
                        txtMother.Text = reader["mother"] != DBNull.Value ? reader["mother"].ToString() : "";

                        lblNationalID.Text = reader["national_number"].ToString();
                        txtNationalID.Text = reader["national_number"].ToString();

                        if (reader["birthday"] != DBNull.Value)
                        {
                            DateTime birthDate = Convert.ToDateTime(reader["birthday"]);
                            lblBirthDate.Text = birthDate.ToString("yyyy-MM-dd");
                            txtBirthDate.Text = birthDate.ToString("yyyy-MM-dd");

                            int age = CalculateAge(birthDate);
                            lblAge.Text = age + " years";
                        }
                        else
                        {
                            lblBirthDate.Text = "N/A";
                            lblAge.Text = "N/A";
                        }

                        lblGender.Text = reader["gender"].ToString();
                        ddlGender.SelectedValue = reader["gender"].ToString();

                        
                        lblPhone.Text = reader["phone"] != DBNull.Value ? reader["phone"].ToString() : "N/A";
                        txtPhone.Text = reader["phone"] != DBNull.Value ? reader["phone"].ToString() : "";

                        lblEmail.Text = reader["email"] != DBNull.Value ? reader["email"].ToString() : "N/A";
                        txtEmail.Text = reader["email"] != DBNull.Value ? reader["email"].ToString() : "";

                        lblAddress.Text = reader["address"] != DBNull.Value ? reader["address"].ToString() : "N/A";
                        txtAddress.Text = reader["address"] != DBNull.Value ? reader["address"].ToString() : "";

                        
                        lblDepartment.Text = reader["department_name"] != DBNull.Value ? reader["department_name"].ToString() : "N/A";
                        if (reader["department_id"] != DBNull.Value)
                        {
                            ddlDepartment.SelectedValue = reader["department_id"].ToString();
                        }

                        lblStatus.Text = reader["status"] != DBNull.Value ? reader["status"].ToString() : "N/A";
                        lblStatus.CssClass = "value status-badge " + GetStatusClass(reader["status"]);
                        if (reader["employee_status_id"] != DBNull.Value)
                        {
                            ddlStatus.SelectedValue = reader["employee_status_id"].ToString();
                        }

                        lblSalary.Text = reader["salary"] != DBNull.Value ? reader["salary"].ToString() + " $" : "N/A";
                        txtSalary.Text = reader["salary"] != DBNull.Value ? reader["salary"].ToString() : "0";

                        lblStore.Text = reader["store_name"] != DBNull.Value ? reader["store_name"].ToString() : "N/A";
                        if (reader["store_id"] != DBNull.Value)
                        {
                            ddlStore.SelectedValue = reader["store_id"].ToString();
                        }

                        lblWarehouse.Text = reader["warehouse_name"] != DBNull.Value ? reader["warehouse_name"].ToString() : "N/A";
                        if (reader["warehouse_id"] != DBNull.Value)
                        {
                            ddlWarehouse.SelectedValue = reader["warehouse_id"].ToString();
                        }

                        if (reader["upload_file"] != DBNull.Value && !string.IsNullOrEmpty(reader["upload_file"].ToString()))
                        {
                            imgEmployee.ImageUrl = "data:image/jpeg;base64," + reader["upload_file"].ToString();
                        }
                        else
                        {
                            imgEmployee.ImageUrl = "~/images/default-avatar.png";
                        }
                    }
                    else
                    {
                        ShowMessage("Employee not found!", "danger");
                        Response.Redirect("EmployeeStatus.aspx");
                    }

                    reader.Close();
                }
            }
        }

        
        private void LoadDropDownData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                
                string deptQuery = "SELECT department_id, department_name FROM DEPARTMENT ORDER BY department_name";
                SqlCommand deptCmd = new SqlCommand(deptQuery, conn);
                SqlDataReader deptReader = deptCmd.ExecuteReader();
                ddlDepartment.DataSource = deptReader;
                ddlDepartment.DataTextField = "department_name";
                ddlDepartment.DataValueField = "department_id";
                ddlDepartment.DataBind();
                ddlDepartment.Items.Insert(0, new ListItem("-- Select Department --", "0"));
                deptReader.Close();

                
                string statusQuery = "SELECT employee_status_id, status FROM EMPLOYEE_STATUS ORDER BY status";
                SqlCommand statusCmd = new SqlCommand(statusQuery, conn);
                SqlDataReader statusReader = statusCmd.ExecuteReader();
                ddlStatus.DataSource = statusReader;
                ddlStatus.DataTextField = "status";
                ddlStatus.DataValueField = "employee_status_id";
                ddlStatus.DataBind();
                statusReader.Close();

                
                string storeQuery = "SELECT store_id, store_name FROM STORE ORDER BY store_name";
                SqlCommand storeCmd = new SqlCommand(storeQuery, conn);
                SqlDataReader storeReader = storeCmd.ExecuteReader();
                ddlStore.DataSource = storeReader;
                ddlStore.DataTextField = "store_name";
                ddlStore.DataValueField = "store_id";
                ddlStore.DataBind();
                ddlStore.Items.Insert(0, new ListItem("-- Select Store --", "0"));
                storeReader.Close();

                
                string warehouseQuery = "SELECT warehouse_id, warehouse_name FROM WAREHOUSE ORDER BY warehouse_name";
                SqlCommand warehouseCmd = new SqlCommand(warehouseQuery, conn);
                SqlDataReader warehouseReader = warehouseCmd.ExecuteReader();
                ddlWarehouse.DataSource = warehouseReader;
                ddlWarehouse.DataTextField = "warehouse_name";
                ddlWarehouse.DataValueField = "warehouse_id";
                ddlWarehouse.DataBind();
                ddlWarehouse.Items.Insert(0, new ListItem("-- Select Warehouse --", "0"));
                warehouseReader.Close();
            }
        }

        
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            ToggleEditMode(true);
        }

        
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = @"UPDATE PERSONAL_INFORMATION 
                                       SET firstName = @FirstName,
                                           lastName = @LastName,
                                           father = @Father,
                                           mother = @Mother,
                                           national_number = @NationalNumber,
                                           birthday = @Birthday,
                                           gender = @Gender,
                                           phone = @Phone,
                                           email = @Email,
                                           address = @Address,
                                           salary = @Salary,
                                           department_id = @DepartmentId,
                                           employee_status_id = @StatusId,
                                           stores_id = @StoreId,
                                           warehouse_id = @WarehouseId
                                       WHERE personal_id = @PersonalId";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());
                            cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim());
                            cmd.Parameters.AddWithValue("@Father", string.IsNullOrWhiteSpace(txtFather.Text) ? (object)DBNull.Value : txtFather.Text.Trim());
                            cmd.Parameters.AddWithValue("@Mother", string.IsNullOrWhiteSpace(txtMother.Text) ? (object)DBNull.Value : txtMother.Text.Trim());
                            cmd.Parameters.AddWithValue("@NationalNumber", string.IsNullOrWhiteSpace(txtNationalID.Text) ? (object)DBNull.Value : txtNationalID.Text.Trim());
                            cmd.Parameters.AddWithValue("@Birthday", string.IsNullOrWhiteSpace(txtBirthDate.Text) ? (object)DBNull.Value : Convert.ToDateTime(txtBirthDate.Text));
                            cmd.Parameters.AddWithValue("@Gender", ddlGender.SelectedValue);
                            cmd.Parameters.AddWithValue("@Phone", string.IsNullOrWhiteSpace(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim());
                            cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim());
                            cmd.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim());
                            cmd.Parameters.AddWithValue("@Salary", string.IsNullOrWhiteSpace(txtSalary.Text) ? 0 : Convert.ToDecimal(txtSalary.Text));
                            cmd.Parameters.AddWithValue("@DepartmentId", ddlDepartment.SelectedValue == "0" ? (object)DBNull.Value : Convert.ToInt32(ddlDepartment.SelectedValue));
                            cmd.Parameters.AddWithValue("@StatusId", Convert.ToInt32(ddlStatus.SelectedValue));
                            cmd.Parameters.AddWithValue("@StoreId", ddlStore.SelectedValue == "0" ? (object)DBNull.Value : Convert.ToInt32(ddlStore.SelectedValue));
                            cmd.Parameters.AddWithValue("@WarehouseId", ddlWarehouse.SelectedValue == "0" ? (object)DBNull.Value : Convert.ToInt32(ddlWarehouse.SelectedValue));
                            cmd.Parameters.AddWithValue("@PersonalId", PersonalId);

                            conn.Open();
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                ShowMessage("✅ Employee information updated successfully!", "success");
                                LoadEmployeeDetails(PersonalId);
                                ToggleEditMode(false);
                            }
                            else
                            {
                                ShowMessage("❌ Failed to update employee information.", "danger");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage("❌ Error: " + ex.Message, "danger");
                }
            }
        }

        
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            LoadEmployeeDetails(PersonalId);
            ToggleEditMode(false);
        }

        
        private void ToggleEditMode(bool isEditMode)
        {
            
            lblFirstName.Visible = !isEditMode;
            txtFirstName.Visible = isEditMode;

            lblLastName.Visible = !isEditMode;
            txtLastName.Visible = isEditMode;

            lblFather.Visible = !isEditMode;
            txtFather.Visible = isEditMode;

            lblMother.Visible = !isEditMode;
            txtMother.Visible = isEditMode;

            lblNationalID.Visible = !isEditMode;
            txtNationalID.Visible = isEditMode;

            lblBirthDate.Visible = !isEditMode;
            txtBirthDate.Visible = isEditMode;

            lblGender.Visible = !isEditMode;
            ddlGender.Visible = isEditMode;

            // Contact Information
            lblPhone.Visible = !isEditMode;
            txtPhone.Visible = isEditMode;

            lblEmail.Visible = !isEditMode;
            txtEmail.Visible = isEditMode;

            lblAddress.Visible = !isEditMode;
            txtAddress.Visible = isEditMode;

            // Job Information
            lblDepartment.Visible = !isEditMode;
            ddlDepartment.Visible = isEditMode;

            lblStatus.Visible = !isEditMode;
            ddlStatus.Visible = isEditMode;

            lblSalary.Visible = !isEditMode;
            txtSalary.Visible = isEditMode;

            lblStore.Visible = !isEditMode;
            ddlStore.Visible = isEditMode;

            lblWarehouse.Visible = !isEditMode;
            ddlWarehouse.Visible = isEditMode;

            // Toggle button panels
            pnlViewButtons.Visible = !isEditMode;
            pnlEditButtons.Visible = isEditMode;
        }

        // ⭐ Calculate age from birth date
        private int CalculateAge(DateTime birthDate)
        {
            int age = DateTime.Now.Year - birthDate.Year;
            if (DateTime.Now.DayOfYear < birthDate.DayOfYear)
                age--;
            return age;
        }

        // ⭐ Get status CSS class
        private string GetStatusClass(object status)
        {
            if (status == DBNull.Value || status == null)
                return "";

            string statusText = status.ToString().ToLower();

            if (statusText.Contains("active"))
                return "status-active";
            else if (statusText.Contains("resign"))
                return "status-resigned";
            else if (statusText.Contains("fire"))
                return "status-fired";
            else if (statusText.Contains("leave"))
                return "status-unpaid-leave";

            return "";
        }

        // ⭐ Show message
        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            pnlMessage.Visible = true;

            if (type == "success")
            {
                alertBox.Attributes["class"] = "alert alert-success";
            }
            else if (type == "danger")
            {
                alertBox.Attributes["class"] = "alert alert-danger";
            }
        }
        protected void btnBack_Click(object sender, EventArgs e)
        {
            if (FromPage == "ViewEmployees")
            {
                Response.Redirect("ViewEmployees.aspx");
            }
            else
            {
                Response.Redirect("EmployeeRegister.aspx");
            }
        }

    }
}