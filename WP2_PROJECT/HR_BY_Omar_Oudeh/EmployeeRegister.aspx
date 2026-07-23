<%@ Page Title="" Language="C#" MasterPageFile="~/HR_BY_Omar_Oudeh/HR.Master" AutoEventWireup="true" CodeBehind="EmployeeRegister.aspx.cs" Inherits="WP2_PROJECT.HR_BY_Omar_Oudeh.EmployeeRegister" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Register New Employee - HR Management System
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <style>
        /* Page Header */
        .page-header {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 30px;
            border-radius: 15px;
            margin-bottom: 30px;
            box-shadow: 0 10px 30px rgba(102, 126, 234, 0.2);
        }

        .page-header h1 {
            font-size: 2em;
            font-weight: 700;
            margin-bottom: 5px;
        }

        .page-header p {
            opacity: 0.9;
            font-size: 1em;
        }

        /* Validation Styles */
        .validation-summary {
            background: #fed7d7;
            color: #742a2a;
            padding: 15px 20px;
            border-radius: 10px;
            margin-bottom: 20px;
            border-left: 4px solid #f56565;
            animation: slideDown 0.3s ease;
        }

        .validation-summary ul {
            margin: 10px 0 0 20px;
            padding: 0;
        }

        .validation-summary li {
            margin: 5px 0;
        }

        .validation-error {
            color: #e53e3e;
            font-size: 0.85em;
            margin-top: 5px;
            display: block;
            animation: slideDown 0.3s ease;
        }

        @keyframes slideDown {
            from {
                opacity: 0;
                transform: translateY(-5px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }

        .form-control.error {
            border-color: #e53e3e !important;
            background-color: #fff5f5;
        }

        /* Form Container */
        .form-container {
            background: white;
            border-radius: 15px;
            box-shadow: 0 5px 25px rgba(0, 0, 0, 0.08);
            padding: 40px;
            margin-bottom: 30px;
        }

        /* Section Title */
        .section-title {
            font-size: 1.3em;
            font-weight: 700;
            color: #2d3748;
            margin-bottom: 25px;
            padding-bottom: 12px;
            border-bottom: 3px solid #667eea;
            display: inline-block;
        }

        /* Alerts */
        .alert {
            padding: 15px 20px;
            border-radius: 10px;
            margin-bottom: 25px;
            display: none;
            font-weight: 500;
        }

        .alert-success {
            background: #d4edda;
            color: #155724;
            border: 1px solid #c3e6cb;
        }

        .alert-error {
            background: #f8d7da;
            color: #721c24;
            border: 1px solid #f5c6cb;
        }

        /* Form Grid */
        .form-grid {
            display: grid;
            grid-template-columns: repeat(2, 1fr);
            gap: 25px;
            margin-bottom: 30px;
        }

        .form-group {
            display: flex;
            flex-direction: column;
        }

        .form-group.full-width {
            grid-column: 1 / -1;
        }

        .form-group label {
            font-weight: 600;
            color: #2d3748;
            margin-bottom: 8px;
            font-size: 0.95em;
        }

        .required {
            color: #e53e3e;
            margin-right: 3px;
        }

        .form-control {
            padding: 14px 18px;
            border: 2px solid #e2e8f0;
            border-radius: 12px;
            font-size: 1em;
            font-family: 'Inter', sans-serif;
            transition: all 0.3s ease;
            background: #f7fafc;
        }

        .form-control:focus {
            outline: none;
            border-color: #667eea;
            background: white;
            box-shadow: 0 0 0 4px rgba(102, 126, 234, 0.1);
        }

        .form-control:hover {
            border-color: #cbd5e0;
        }

        /* Photo Upload */
        .photo-upload {
            display: grid;
            grid-template-columns: 220px 1fr;
            gap: 35px;
            align-items: start;
            margin-bottom: 30px;
            padding: 25px;
            background: #f7fafc;
            border-radius: 15px;
            border: 2px dashed #cbd5e0;
        }

        .photo-preview {
            width: 220px;
            height: 220px;
            border: 3px solid #e2e8f0;
            border-radius: 15px;
            display: flex;
            align-items: center;
            justify-content: center;
            background: white;
            overflow: hidden;
            transition: all 0.3s ease;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.05);
        }

        .photo-preview:hover {
            border-color: #667eea;
            box-shadow: 0 6px 20px rgba(102, 126, 234, 0.15);
        }

        .photo-preview img {
            width: 100%;
            height: 100%;
            object-fit: cover;
        }

        .photo-placeholder {
            text-align: center;
            color: #a0aec0;
            font-size: 3em;
        }

        .file-input-wrapper {
            display: flex;
            flex-direction: column;
            gap: 15px;
        }

        .file-input-label {
            padding: 14px 35px;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            border-radius: 12px;
            cursor: pointer;
            transition: all 0.3s ease;
            text-align: center;
            font-weight: 600;
            display: inline-block;
            width: fit-content;
            box-shadow: 0 4px 15px rgba(102, 126, 234, 0.25);
        }

        .file-input-label:hover {
            transform: translateY(-3px);
            box-shadow: 0 8px 25px rgba(102, 126, 234, 0.35);
        }

        /* Conditional Fields */
        .hidden {
            display: none !important;
        }

        .show-field {
            animation: slideDown 0.3s ease-out;
        }

        .info-badge {
            background: #fef3c7;
            color: #92400e;
            padding: 3px 10px;
            border-radius: 6px;
            font-size: 0.75em;
            font-weight: 500;
            margin-left: 8px;
        }

        /* Buttons */
        .button-group {
            display: flex;
            gap: 15px;
            justify-content: flex-start;
            margin-top: 30px;
        }

        .btn {
            padding: 15px 40px;
            border: none;
            border-radius: 12px;
            font-size: 1.05em;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.3s ease;
            font-family: 'Inter', sans-serif;
        }

        .btn-primary {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            box-shadow: 0 5px 18px rgba(102, 126, 234, 0.35);
        }

        .btn-primary:hover {
            transform: translateY(-3px);
            box-shadow: 0 10px 30px rgba(102, 126, 234, 0.45);
        }

        .btn-secondary {
            background: #e2e8f0;
            color: #2d3748;
            box-shadow: 0 3px 10px rgba(0, 0, 0, 0.08);
        }

        .btn-secondary:hover {
            background: #cbd5e0;
            transform: translateY(-3px);
            box-shadow: 0 6px 15px rgba(0, 0, 0, 0.12);
        }

        /* Table Container */
        .table-container {
            background: white;
            border-radius: 15px;
            box-shadow: 0 5px 25px rgba(0, 0, 0, 0.08);
            padding: 25px;
            overflow-x: auto;
            overflow-y: visible;
        }

        .section-title-white {
            font-size: 1.5em;
            font-weight: 700;
            color: #2d3748;
            margin-bottom: 20px;
        }

        .employees-table {
            width: 100%;
            border-collapse: separate;
            border-spacing: 0;
            border-radius: 12px;
            overflow: hidden;
        }

        .employees-table > tbody > tr:first-child,
        .employees-table tr:first-child {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%) !important;
        }

        .employees-table > tbody > tr:first-child th,
        .employees-table tr:first-child th,
        .employees-table > tbody > tr:first-child td,
        .employees-table tr:first-child td {
            background: transparent !important;
            color: white !important;
            font-weight: 600 !important;
            padding: 20px 16px !important;
            text-align: center !important;
            font-size: 0.95em !important;
            border: none !important;
            vertical-align: middle !important;
        }

        .employees-table > tbody > tr:first-child th:first-child,
        .employees-table tr:first-child th:first-child,
        .employees-table > tbody > tr:first-child td:first-child,
        .employees-table tr:first-child td:first-child {
            border-top-left-radius: 12px !important;
        }

        .employees-table > tbody > tr:first-child th:last-child,
        .employees-table tr:first-child th:last-child,
        .employees-table > tbody > tr:first-child td:last-child,
        .employees-table tr:first-child td:last-child {
            border-top-right-radius: 12px !important;
        }

        .table-header {
            background: none !important;
        }

        .table-row {
            border-bottom: 1px solid #e2e8f0;
            transition: all 0.3s ease;
            background: white;
        }

        .table-row:hover {
            background: linear-gradient(90deg, #f7fafc 0%, #edf2f7 100%);
            transform: translateX(5px);
            box-shadow: -5px 0 15px rgba(102, 126, 234, 0.1);
        }

        .table-row-alt {
            background: #fafafa;
        }

        .table-row-alt:hover {
            background: linear-gradient(90deg, #f7fafc 0%, #edf2f7 100%);
            transform: translateX(5px);
            box-shadow: -5px 0 15px rgba(102, 126, 234, 0.1);
        }

        .employees-table td {
            padding: 22px 16px;
            color: #2d3748;
            vertical-align: middle;
            font-size: 0.95em;
            text-align: center;
            border-bottom: 1px solid #f0f0f0;
        }

        .cell-id {
            font-weight: 700;
            color: #667eea;
            font-size: 1.15em;
            width: 70px;
            text-align: center !important;
        }

        .employee-photo {
            width: 70px;
            height: 70px;
            border-radius: 50%;
            object-fit: cover;
            border: 4px solid #667eea;
            box-shadow: 0 4px 15px rgba(102, 126, 234, 0.25);
            transition: all 0.3s ease;
            display: block;
            margin: 0 auto;
        }

        .employee-photo:hover {
            transform: scale(1.2) rotate(5deg);
            box-shadow: 0 8px 25px rgba(102, 126, 234, 0.4);
            border-color: #764ba2;
        }

        .action-buttons {
            display: flex;
            gap: 12px;
            justify-content: center;
            align-items: center;
        }

        .btn-action {
            padding: 14px 18px;
            border-radius: 12px;
            text-decoration: none;
            transition: all 0.3s ease;
            font-size: 1.4em;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.12);
            display: inline-flex;
            align-items: center;
            justify-content: center;
            min-width: 50px;
        }

        .btn-view {
            background: linear-gradient(135deg, #dbeafe 0%, #bfdbfe 100%);
            color: #1e40af;
        }

        .btn-view:hover {
            background: linear-gradient(135deg, #bfdbfe 0%, #93c5fd 100%);
            transform: translateY(-2px) scale(1.05);
            box-shadow: 0 6px 15px rgba(59, 130, 246, 0.4);
        }

        .btn-delete {
            background: linear-gradient(135deg, #fee2e2 0%, #fecaca 100%);
        }

        .btn-delete:hover {
            background: linear-gradient(135deg, #fecaca 0%, #fca5a5 100%);
            transform: translateY(-4px) scale(1.05);
            box-shadow: 0 8px 20px rgba(252, 165, 165, 0.5);
        }

        .pagination {
            text-align: center;
            padding: 20px;
        }

        .pagination a, .pagination span {
            padding: 10px 15px;
            margin: 0 4px;
            border-radius: 8px;
            text-decoration: none;
            color: #2d3748;
            font-weight: 600;
            transition: all 0.3s ease;
            box-shadow: 0 2px 6px rgba(0, 0, 0, 0.08);
        }

        .pagination a:hover {
            background: #667eea;
            color: white;
            transform: translateY(-2px);
            box-shadow: 0 4px 12px rgba(102, 126, 234, 0.3);
        }

        .pagination span {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            box-shadow: 0 4px 12px rgba(102, 126, 234, 0.3);
        }

        @media (max-width: 768px) {
            .form-container, .table-container {
                padding: 20px;
            }

            .form-grid {
                grid-template-columns: 1fr;
            }

            .photo-upload {
                grid-template-columns: 1fr;
            }

            .button-group {
                flex-direction: column;
            }

            .btn {
                width: 100%;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Page Header -->
    <div class="page-header">
        <h1>Register New Employee</h1>
        <p>Add employee personal and job information to the system</p>
    </div>

    <!-- ValidationSummary -->
    <asp:ValidationSummary ID="valSummary" runat="server" 
        CssClass="validation-summary" 
        HeaderText="⚠️ Please fix the following errors:"
        DisplayMode="BulletList"
        ValidationGroup="SaveGroup" />

    <!-- Form Container -->
    <div class="form-container">
        <!-- Alerts -->
        <div id="alertSuccess" class="alert alert-success" runat="server">
            ✓ Employee registered successfully!
        </div>
        <div id="alertError" class="alert alert-error" runat="server">
            ✗ An error occurred during registration. Please try again.
        </div>

        <!-- Personal Information -->
        <div class="section-title">Personal Information</div>
        <div class="form-grid">
            <div class="form-group">
                <label>
                    <span class="required">*</span>
                    First Name
                </label>
                <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control" placeholder="Enter first name" MaxLength="50" />
                <asp:RequiredFieldValidator ID="rfvFirstName" runat="server" ControlToValidate="txtFirstName" ErrorMessage="First name is required" CssClass="validation-error" Display="Dynamic" ValidationGroup="SaveGroup">⚠️ Required</asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="revFirstName" runat="server"
                    ControlToValidate="txtFirstName"
                    ValidationExpression="^[a-zA-Zا-ي\s]{2,50}$"
                    ErrorMessage="⚠️ First name: 2-50 letters only"
                    CssClass="validation-error"
                    Display="Dynamic"
                    ValidationGroup="SaveGroup">
                </asp:RegularExpressionValidator>
            </div>

            <div class="form-group">
                <label>
                    <span class="required">*</span>
                    Last Name
                </label>
                <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control" placeholder="Enter last name" MaxLength="50" />
                <asp:RequiredFieldValidator ID="rfvLastName" runat="server" ControlToValidate="txtLastName" ErrorMessage="Last name is required" CssClass="validation-error" Display="Dynamic" ValidationGroup="SaveGroup">⚠️ Required</asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="revLastName" runat="server"
                    ControlToValidate="txtLastName"
                    ValidationExpression="^[a-zA-Zا-ي\s]{2,50}$"
                    ErrorMessage="⚠️ Last name: 2-50 letters only"
                    CssClass="validation-error"
                    Display="Dynamic"
                    ValidationGroup="SaveGroup">
                </asp:RegularExpressionValidator>
            </div>
            
            <div class="form-group">
                <label>Father Name</label>
                <asp:TextBox ID="txtFather" runat="server" CssClass="form-control" placeholder="Enter father name" MaxLength="50" />
            </div>

            <div class="form-group">
                <label>Mother Name</label>
                <asp:TextBox ID="txtMother" runat="server" CssClass="form-control" placeholder="Enter mother name" MaxLength="50" />
            </div>
            
            <div class="form-group">
                <label>
                    <span class="required">*</span>
                    National ID
                </label>
                <asp:TextBox ID="txtNationalID" runat="server" CssClass="form-control" placeholder="Enter national ID" MaxLength="20" />
                <asp:RequiredFieldValidator ID="rfvNationalID" runat="server" ControlToValidate="txtNationalID" ErrorMessage="National ID is required" CssClass="validation-error" Display="Dynamic" ValidationGroup="SaveGroup">⚠️ Required</asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="revNationalID" runat="server"
                    ControlToValidate="txtNationalID"
                    ValidationExpression="^\d{11}$"
                    ErrorMessage="⚠️ National ID must be exactly 11 digits"
                    CssClass="validation-error"
                    Display="Dynamic"
                    ValidationGroup="SaveGroup">
                </asp:RegularExpressionValidator>
                <asp:CustomValidator ID="cvNationalID" runat="server"
                    ControlToValidate="txtNationalID"
                    OnServerValidate="cvNationalID_ServerValidate"
                    ErrorMessage="⚠️ National ID already exists in system"
                    CssClass="validation-error"
                    Display="Dynamic"
                    ValidationGroup="SaveGroup">
                </asp:CustomValidator>
            </div>

            <div class="form-group">
                <label>
                    <span class="required">*</span>
                    Birth Date
                </label>
                <asp:TextBox ID="txtBirthDate" runat="server" CssClass="form-control" TextMode="Date" />
                <asp:RequiredFieldValidator ID="rfvBirthDate" runat="server" ControlToValidate="txtBirthDate" ErrorMessage="Birth date is required" CssClass="validation-error" Display="Dynamic" ValidationGroup="SaveGroup">⚠️ Required</asp:RequiredFieldValidator>
                <asp:RangeValidator ID="rvBirthDate" runat="server" 
                    ControlToValidate="txtBirthDate" 
                    Type="Date" 
                    MinimumValue="1950-01-01" 
                    MaximumValue="2007-12-31" 
                    ErrorMessage="Employee must be between 18-60 years old" 
                    CssClass="validation-error" 
                    Display="Dynamic"
                    ValidationGroup="SaveGroup">⚠️ Age: 18-60 years
                </asp:RangeValidator>
            </div>
            
            <div class="form-group">
                <label>
                    <span class="required">*</span>
                    Gender
                </label>
                <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-control">
                    <asp:ListItem Text="-- Select Gender --" Value="" />
                    <asp:ListItem Text="Male" Value="Male" />
                    <asp:ListItem Text="Female" Value="Female" />
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="rfvGender" runat="server" 
                    ControlToValidate="ddlGender" InitialValue="" 
                    ErrorMessage="Gender is required" 
                    CssClass="validation-error" Display="Dynamic"
                    ValidationGroup="SaveGroup">⚠️ Required
                </asp:RequiredFieldValidator>
            </div>
            
            <div class="form-group">
                <label>Salary</label>
                <asp:TextBox ID="txtSalary" runat="server" CssClass="form-control" 
                    TextMode="Number" placeholder="Enter salary" 
                    min="0" step="0.01" />
                <asp:RangeValidator ID="rvSalary" runat="server" 
                    ControlToValidate="txtSalary" 
                    Type="Double" 
                    MinimumValue="0" 
                    MaximumValue="999999999" 
                    ErrorMessage="Please enter a valid salary amount" 
                    CssClass="validation-error" 
                    Display="Dynamic"
                    ValidationGroup="SaveGroup">
                </asp:RangeValidator>
            </div>
            
            <div class="form-group">
                <label>Phone Number</label>
                <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" placeholder="+963 xxx xxx xxx" MaxLength="20" />
                <asp:RegularExpressionValidator ID="revPhone" runat="server"
                    ControlToValidate="txtPhone"
                    ValidationExpression="^\d{10,15}$"
                    ErrorMessage="⚠️ Phone: 10-15 digits only"
                    CssClass="validation-error"
                    Display="Dynamic"
                    ValidationGroup="SaveGroup">
                </asp:RegularExpressionValidator>
            </div>

            <div class="form-group">
                <label>Email</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" placeholder="example@company.com" MaxLength="100" />
                <asp:RegularExpressionValidator ID="revEmail" runat="server"
                    ControlToValidate="txtEmail"
                    ValidationExpression="^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$"
                    ErrorMessage="⚠️ Invalid email format (example@domain.com)"
                    CssClass="validation-error"
                    Display="Dynamic"
                    ValidationGroup="SaveGroup">
                </asp:RegularExpressionValidator>
                <asp:CustomValidator ID="cvEmail" runat="server"
                    ControlToValidate="txtEmail"
                    OnServerValidate="cvEmail_ServerValidate"
                    ErrorMessage="⚠️ Email already exists"
                    CssClass="validation-error"
                    Display="Dynamic"
                    ValidationGroup="SaveGroup">
                </asp:CustomValidator>
            </div>

            <div class="form-group full-width">
                <label>Address</label>
                <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" placeholder="Enter full address" MaxLength="500" />
            </div>
        </div>

        <!-- Photo Upload -->
        <div class="section-title">Employee Photo</div>
        <div class="photo-upload">
            <div class="photo-preview" id="photoPreview">
                <div class="photo-placeholder">📷</div>
            </div>
            <div class="file-input-wrapper">
                <asp:FileUpload ID="fuPhoto" runat="server" accept="image/*" style="display:none" onchange="previewPhoto(this)" />
                <label class="file-input-label" onclick="document.getElementById('<%= fuPhoto.ClientID %>').click(); return false;">
                    Choose Photo
                </label>
                <p style="margin-top: 10px; color: #718096; font-size: 0.9em;">
                    JPG, PNG, GIF (Max 5MB)
                </p>
            </div>
        </div>

        <!-- Job Information -->
        <div class="section-title" style="margin-top: 35px;">Job Information</div>
        <div class="form-grid">
            <div class="form-group">
                <label>Department</label>
                <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="form-control"  
                    onchange="handleDepartmentChange()" 
                    DataSourceID="SqlDataSource2" 
                    DataTextField="department_name" 
                    DataValueField="department_name"
                    AppendDataBoundItems="true">
                    <asp:ListItem Text="-- Select Department --" Value="" />
                </asp:DropDownList>
                <asp:SqlDataSource ID="SqlDataSource2" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:STORE_DBConnectionString %>" 
                    SelectCommand="SELECT [department_name] FROM [DEPARTMENT] ORDER BY [department_name]" />
            </div>

            <div class="form-group">
                <label>
                    <span class="required">*</span>
                    Status
                </label>
                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control" 
                    DataSourceID="SqlDataSource4" 
                    DataTextField="status" 
                    DataValueField="status"
                    AppendDataBoundItems="true">
                    <asp:ListItem Text="-- Select Status --" Value="" />
                </asp:DropDownList>
                <asp:SqlDataSource ID="SqlDataSource4" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:STORE_DBConnectionString %>" 
                    SelectCommand="SELECT [status] FROM [EMPLOYEE_STATUS] ORDER BY [status]" />
                <asp:RequiredFieldValidator ID="rfvStatus" runat="server" 
                    ControlToValidate="ddlStatus" InitialValue="" 
                    ErrorMessage="Status is required" 
                    CssClass="validation-error" Display="Dynamic"
                    ValidationGroup="SaveGroup">⚠️ Required
                </asp:RequiredFieldValidator>
            </div>

            <!-- Store - Shows only if Stores department selected -->
            <div class="form-group hidden" id="divStore">
                <label>
                    <span class="required">*</span>
                    Store
                    <span class="info-badge">Required for Stores Department</span>
                </label>
                <asp:DropDownList ID="ddlStore" runat="server" CssClass="form-control" 
                    DataSourceID="SqlDataSource3" 
                    DataTextField="store_name" 
                    DataValueField="store_name"
                    AppendDataBoundItems="true">
                    <asp:ListItem Text="-- Select Store --" Value="" />
                </asp:DropDownList>
                <asp:SqlDataSource ID="SqlDataSource3" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:STORE_DBConnectionString %>" 
                    SelectCommand="SELECT [store_name] FROM [STORE] ORDER BY [store_name]" />
                <asp:RequiredFieldValidator ID="rfvStore" runat="server" 
                    ControlToValidate="ddlStore" InitialValue="" 
                    ErrorMessage="Store is required for Stores department" 
                    CssClass="validation-error" Display="Dynamic" Enabled="false"
                    ValidationGroup="SaveGroup">
                </asp:RequiredFieldValidator>
            </div>

            <!-- Warehouse - Shows only if Warehouses department selected -->
            <div class="form-group hidden" id="divWarehouse">
                <label>
                    <span class="required">*</span>
                    Warehouse
                    <span class="info-badge">Required for Warehouses Department</span>
                    </label>
                    <asp:DropDownList ID="ddlWarehouse" runat="server" CssClass="form-control" 
                        DataSourceID="SqlDataSource1" 
                        DataTextField="warehouse_name" 
                        DataValueField="warehouse_name"
                        AppendDataBoundItems="true">
                        <asp:ListItem Text="-- Select Warehouse --" Value="" />
                    </asp:DropDownList>
                    <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:STORE_DBConnectionString %>" 
                        SelectCommand="SELECT [warehouse_name] FROM [WAREHOUSE] ORDER BY [warehouse_name]" />
                    <asp:RequiredFieldValidator ID="rfvWarehouse" runat="server" 
                        ControlToValidate="ddlWarehouse" InitialValue="" 
                        ErrorMessage="Warehouse is required for Warehouses department" 
                        CssClass="validation-error" Display="Dynamic" Enabled="false"
                        ValidationGroup="SaveGroup">
                    </asp:RequiredFieldValidator>
                </div>
            </div>

            <!-- Buttons -->
            <div class="button-group">
                <asp:Button ID="btnSave" runat="server" Text="Save Employee" 
                    CssClass="btn btn-primary" 
                    OnClick="btnSave_Click" 
                    ValidationGroup="SaveGroup" />
                <asp:Button ID="btnCancel" runat="server" Text="Cancel" 
                    CssClass="btn btn-secondary" 
                    OnClientClick="return confirm('Are you sure you want to cancel?');" 
                    CausesValidation="false" 
                    OnClick="btnCancel_Click" />
            </div>
        </div>

        <!-- Employees List Section -->
        <div class="section-title-white" style="margin-top: 40px;">Registered Employees</div>
        <div class="table-container" style="margin-top: 20px; margin-bottom: 30px;">
            <asp:GridView ID="GridView2" runat="server" 
                AutoGenerateColumns="False" 
                CssClass="employees-table"
                DataKeyNames="personal_id"
                DataSourceID="SqlDataSourceEmployees"
                AllowPaging="True" 
                PageSize="30"
                EmptyDataText="No employees registered yet."
                GridLines="None" OnRowDataBound="GridView2_RowDataBound">
            
                <HeaderStyle CssClass="table-header" />
                <RowStyle CssClass="table-row" />
                <AlternatingRowStyle CssClass="table-row-alt" />
                <PagerStyle CssClass="pagination" />
            
                <Columns>
                    <asp:BoundField DataField="personal_id" HeaderText="ID" SortExpression="personal_id" ItemStyle-CssClass="cell-id" />
                
                    <asp:TemplateField HeaderText="Photo">
                        <ItemTemplate>
                            <asp:Image ID="imgEmployee" runat="server"
                                EnableViewState="false"
                                ImageUrl='<%# GetImageUrl(Eval("upload_file")) %>'
                                CssClass="employee-photo"
                                AlternateText="Employee Photo" />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:BoundField DataField="firstName" HeaderText="First Name" SortExpression="firstName" />
                    <asp:BoundField DataField="lastName" HeaderText="Last Name" SortExpression="lastName" />
                    <asp:BoundField DataField="father" HeaderText="Father" SortExpression="father" />
                    <asp:BoundField DataField="mother" HeaderText="Mother" SortExpression="mother" />
                    <asp:BoundField DataField="national_number" HeaderText="National Number" SortExpression="national_number" />
                    <asp:BoundField DataField="gender" HeaderText="Gender" SortExpression="gender" />
                    <asp:BoundField DataField="phone" HeaderText="Phone" SortExpression="phone" />
                    <asp:BoundField DataField="email" HeaderText="Email" SortExpression="email" />
                    <asp:BoundField DataField="salary" HeaderText="salary" SortExpression="salary" />
                    <asp:BoundField DataField="department_name" HeaderText="Department" SortExpression="department_name" />
                    <asp:BoundField DataField="status" HeaderText="Status" SortExpression="status" />
                
                    <asp:TemplateField HeaderText="Store/Warehouse">
                        <ItemTemplate>
                            <%# Eval("store_name") != DBNull.Value ? Eval("store_name") : (Eval("warehouse_name") != DBNull.Value ? Eval("warehouse_name") : "-") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <div class="action-buttons">
                                <asp:HyperLink ID="lnkDetails" runat="server"
                                    NavigateUrl='<%# "EmployeeDetails.aspx?id=" + Eval("personal_id") + "&from=EmployeeRegister" %>'
                                    CssClass="btn-action btn-view"
                                    ToolTip="View Details">
                                    👁️
                                </asp:HyperLink>

                            
                                <asp:LinkButton ID="btnDelete" runat="server" 
                                    CssClass="btn-action btn-delete"
                                    CommandName="Delete"
                                    OnClientClick="return confirm('Are you sure you want to delete this employee?');"
                                    ToolTip="Delete Employee">
                                    🗑️
                                </asp:LinkButton>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        
            <asp:SqlDataSource ID="SqlDataSourceEmployees" runat="server" 
                ConnectionString="<%$ ConnectionStrings:STORE_DBConnectionString %>" 
                SelectCommand="SELECT p.personal_id, p.firstName, p.lastName,p.father,p.mother , p.national_number, p.birthday , p.gender , p.salary , 
                               p.phone, p.email, p.address, p.upload_file, 
                               d.department_name, es.status, 
                               s.store_name, w.warehouse_name
                        FROM PERSONAL_INFORMATION p
                        INNER JOIN ROLE r ON p.role_id = r.role_id
                        LEFT JOIN DEPARTMENT d ON p.department_id = d.department_id
                        LEFT JOIN EMPLOYEE_STATUS es ON p.employee_status_id = es.employee_status_id
                        LEFT JOIN STORE s ON p.stores_id = s.store_id
                        LEFT JOIN WAREHOUSE w ON p.warehouse_id = w.warehouse_id
                        WHERE r.type = 'employee'
                        ORDER BY p.personal_id DESC"
                DeleteCommand="DELETE FROM PERSONAL_INFORMATION WHERE personal_id = @personal_id">
                <DeleteParameters>
                    <asp:Parameter Name="personal_id" Type="Int32" />
                </DeleteParameters>
            </asp:SqlDataSource>
        </div>

        <script>
            // Photo preview functionality
            function previewPhoto(input) {
                const preview = document.getElementById('photoPreview');
                if (input.files && input.files[0]) {
                    const reader = new FileReader();
                    reader.onload = function (e) {
                        preview.innerHTML = '<img src="' + e.target.result + '" alt="Photo Preview">';
                    };
                    reader.readAsDataURL(input.files[0]);
                }
            }

            // Handle department change to show/hide Store and Warehouse fields
            function handleDepartmentChange() {
                const departmentDropdown = document.getElementById('<%= ddlDepartment.ClientID %>');
                const selectedText = departmentDropdown.options[departmentDropdown.selectedIndex].text;

                const divStore = document.getElementById('divStore');
                const divWarehouse = document.getElementById('divWarehouse');
                const ddlStore = document.getElementById('<%= ddlStore.ClientID %>');
                const ddlWarehouse = document.getElementById('<%= ddlWarehouse.ClientID %>');
            
                // Get validator controls
                const rfvStore = document.getElementById('<%= rfvStore.ClientID %>');
                const rfvWarehouse = document.getElementById('<%= rfvWarehouse.ClientID %>');

                // Reset all
                divStore.classList.add('hidden');
                divWarehouse.classList.add('hidden');
                ddlStore.selectedIndex = 0;
                ddlWarehouse.selectedIndex = 0;

                // Disable validators by default
                if (typeof (Page_ClientValidate) == 'function') {
                    ValidatorEnable(rfvStore, false);
                    ValidatorEnable(rfvWarehouse, false);
                }

                // Show Store field if Stores department is selected
                if (selectedText === 'Sales') {
                    divStore.classList.remove('hidden');
                    divStore.classList.add('show-field');
                    if (typeof (Page_ClientValidate) == 'function') {
                        ValidatorEnable(rfvStore, true);
                    }
                }

                // Show Warehouse field if Warehouses department is selected
                if (selectedText === 'Warehouses') {
                    divWarehouse.classList.remove('hidden');
                    divWarehouse.classList.add('show-field');
                    if (typeof (Page_ClientValidate) == 'function') {
                        ValidatorEnable(rfvWarehouse, true);
                    }
                }
            }

            // Initialize on page load
            window.addEventListener('DOMContentLoaded', function () {
                handleDepartmentChange();
            });

            // ✅ تلوين الحقول حسب Validation
            document.addEventListener('DOMContentLoaded', function () {
                const inputs = document.querySelectorAll('.form-control');

                inputs.forEach(input => {
                    input.addEventListener('blur', function () {
                        if (this.value.trim() === '' && this.hasAttribute('required')) {
                            this.classList.add('error');
                        } else {
                            this.classList.remove('error');
                        }
                    });

                    input.addEventListener('input', function () {
                        if (this.classList.contains('error') && this.value.trim() !== '') {
                            this.classList.remove('error');
                        }
                    });
                });
            });

            // ✅ Scroll للـ ValidationSummary
            window.addEventListener('load', function () {
                const valSummary = document.querySelector('.validation-summary');
                if (valSummary && valSummary.style.display !== 'none') {
                    valSummary.scrollIntoView({ behavior: 'smooth', block: 'center' });
                }
            });
        </script>
    </asp:Content>
