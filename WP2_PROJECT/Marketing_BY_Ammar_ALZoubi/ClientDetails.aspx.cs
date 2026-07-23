using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WP2_PROJECT.Marketing_BY_Ammar_ALZoubi
{
    public partial class ClientDetails : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["STORE_DBConnectionString"].ConnectionString;

        private int PersonalId
        {
            get { return ViewState["PersonalId"] != null ? (int)ViewState["PersonalId"] : 0; }
            set { ViewState["PersonalId"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                
                if (Request.QueryString["id"] != null)
                {
                    int personalId;
                    if (int.TryParse(Request.QueryString["id"], out personalId))
                    {
                        PersonalId = personalId;
                        LoadDropDownData();
                        LoadEmployeeDetails(personalId);
                        ToggleEditMode(false);
                    }
                    else
                    {
                        ShowMessage("Invalid employee ID", "danger");
                        Response.Redirect("EmployeeStatus.aspx");
                    }
                }
                else
                {
                    ShowMessage("Employee ID is required", "danger");
                    Response.Redirect("EmployeeStatus.aspx");
                }
            }
        }
        private bool IsUserAdmin()
        {
            if (Session["RoleName"] != null)
            {
                string roleName = Session["RoleName"].ToString().ToLower();
                return roleName.Contains("admin");
            }
            return false;
        }
        private void LoadEmployeeDetails(int personalId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"SELECT p.personal_id, p.firstName, p.lastName, p.father, p.mother,
                                           p.national_number, p.birthday, p.gender, p.phone, p.email, 
                                           p.address, p.upload_file,
                                           p.department_id,
                                           p.his_marketer_id,
                                           c.customer_type_id, c.type,
                                           cs.status, cs.customer_status_id
                                    FROM PERSONAL_INFORMATION p
                                    LEFT JOIN CUSTOMER_TYPE c ON p.customer_type_id = c.customer_type_id
                                    LEFT JOIN CUSTOMER_STATUS cs ON p.customer_status_id = cs.customer_status_id
                                    WHERE p.personal_id = @PersonalId";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@PersonalId", personalId);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // Personal Information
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

                        // Birth Date and Age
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

                        // Contact Information
                        lblPhone.Text = reader["phone"] != DBNull.Value ? reader["phone"].ToString() : "N/A";
                        txtPhone.Text = reader["phone"] != DBNull.Value ? reader["phone"].ToString() : "";

                        lblEmail.Text = reader["email"] != DBNull.Value ? reader["email"].ToString() : "N/A";
                        txtEmail.Text = reader["email"] != DBNull.Value ? reader["email"].ToString() : "";

                        lblAddress.Text = reader["address"] != DBNull.Value ? reader["address"].ToString() : "N/A";
                        txtAddress.Text = reader["address"] != DBNull.Value ? reader["address"].ToString() : "";

                        lblType.Text = reader["type"] != DBNull.Value ? reader["type"].ToString() : "N/A";
                        if (reader["customer_type_id"] != DBNull.Value)
                            ddlType.SelectedValue = reader["customer_type_id"].ToString();

                        if (reader["status"] != DBNull.Value)
                        {
                            lblStatus.Text = reader["status"].ToString();
                        }
                        else
                        {
                            lblStatus.Text = "N/A";
                        }

                        if (reader["customer_status_id"] != DBNull.Value)
                        {
                            ddlStatus.SelectedValue = reader["customer_status_id"].ToString();
                        }
                        else
                        {
                            ddlStatus.SelectedValue = "0";
                        }

                        // Marketer
                        if (reader["his_marketer_id"] != DBNull.Value)
                        {
                            int marketerId = Convert.ToInt32(reader["his_marketer_id"]);
                            ddlMarketer.SelectedValue = marketerId.ToString();

                            // للحصول على اسم المسوق للعرض
                            using (SqlConnection conn2 = new SqlConnection(connectionString))
                            {
                                string marketerNameQuery = "SELECT firstname + ' ' + lastname FROM Personal_information WHERE personal_id = @MarketerId";
                                SqlCommand cmdMarketer = new SqlCommand(marketerNameQuery, conn2);
                                cmdMarketer.Parameters.AddWithValue("@MarketerId", marketerId);
                                conn2.Open();
                                object result = cmdMarketer.ExecuteScalar();
                                lblMarketer.Text = result != null ? result.ToString() : "N/A";
                            }
                        }
                        else
                        {
                            lblMarketer.Text = "N/A";
                            ddlMarketer.SelectedValue = "0";
                        }

                        // Photo
                        if (reader["upload_file"] != DBNull.Value && !string.IsNullOrEmpty(reader["upload_file"].ToString()))
                        {
                            imgEmployee.ImageUrl = reader["upload_file"].ToString();
                        }
                        else
                        {
                            imgEmployee.ImageUrl = "~/uploads/no-image.png";
                        }
                    }
                    else
                    {
                        ShowMessage("Employee not found!", "danger");
                        Response.Redirect("SearchClients.aspx");
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                // ✅ رسالة خطأ مثل صاحبي
                ShowMessage("❌ Error loading employee details: " + ex.Message, "danger");
            }
        }

        private void LoadDropDownData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Load Customer Types
                    string typeQuery = "SELECT customer_type_id, type FROM CUSTOMER_TYPE ORDER BY type";
                    SqlCommand typeCmd = new SqlCommand(typeQuery, conn);
                    SqlDataReader typeReader = typeCmd.ExecuteReader();
                    ddlType.DataSource = typeReader;
                    ddlType.DataTextField = "type";
                    ddlType.DataValueField = "customer_type_id";
                    ddlType.DataBind();
                    ddlType.Items.Insert(0, new ListItem("-- Select Type --", "0"));
                    typeReader.Close();

                    // Load Status
                    string statusQuery = "SELECT customer_status_id, status FROM CUSTOMER_STATUS ORDER BY status";
                    SqlCommand statusCmd = new SqlCommand(statusQuery, conn);
                    SqlDataReader statusReader = statusCmd.ExecuteReader();
                    ddlStatus.DataSource = statusReader;
                    ddlStatus.DataTextField = "status";
                    ddlStatus.DataValueField = "customer_status_id";
                    ddlStatus.DataBind();
                    statusReader.Close();

                    // Load Marketers
                    string marketerQuery = @"
                        SELECT personal_id, (firstname + ' ' + lastname) as fullName
                        FROM Personal_information
                        WHERE department_id = (SELECT department_id FROM DEPARTMENT WHERE department_name='Marketing') 
                        AND employee_status_id IS NOT NULL 
                        ORDER BY firstname";

                    SqlCommand marketerCmd = new SqlCommand(marketerQuery, conn);
                    SqlDataReader marketerReader = marketerCmd.ExecuteReader();
                    ddlMarketer.DataSource = marketerReader;
                    ddlMarketer.DataTextField = "fullName";
                    ddlMarketer.DataValueField = "personal_id";
                    ddlMarketer.DataBind();
                    ddlMarketer.Items.Insert(0, new ListItem("-- Select Marketer --", "0"));
                    marketerReader.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("❌ Error loading dropdown data: " + ex.Message, "danger");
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
                                           customer_type_id = @TypeID,
                                           customer_status_id = @StatusId,
                                           his_marketer_id = @MarketerID
                                       WHERE personal_id = @PersonalId";

                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@PersonalId", PersonalId);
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
                        cmd.Parameters.AddWithValue("@TypeID", ddlType.SelectedValue == "0" ? (object)DBNull.Value : Convert.ToInt32(ddlType.SelectedValue));
                        cmd.Parameters.AddWithValue("@MarketerID", ddlMarketer.SelectedValue == "0" ? (object)DBNull.Value : Convert.ToInt32(ddlMarketer.SelectedValue));
                        cmd.Parameters.AddWithValue("@StatusId", ddlStatus.SelectedValue == "0" ? (object)DBNull.Value : Convert.ToInt32(ddlStatus.SelectedValue));

                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            // ✅ رسالة نجاح مثل صاحبي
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

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("SearchClients.aspx");
        }

        private void ToggleEditMode(bool isEditMode)
        {
            // Personal Information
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
            lblType.Visible = !isEditMode;
            ddlType.Visible = isEditMode;
            if (IsUserAdmin())
            {
                lblStatus.Visible = !isEditMode;
                ddlStatus.Visible = isEditMode;
            }
            lblMarketer.Visible = !isEditMode;
            ddlMarketer.Visible = isEditMode;

            // Toggle button panels
            pnlViewButtons.Visible = !isEditMode;
            pnlEditButtons.Visible = isEditMode;
        }

        private int CalculateAge(DateTime birthDate)
        {
            int age = DateTime.Now.Year - birthDate.Year;
            if (DateTime.Now.DayOfYear < birthDate.DayOfYear)
                age--;
            return age;
        }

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

        // ✅ نفس طريقة صاحبي بالضبط لعرض الرسائل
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
    }
}