<%@ Page Title="" Language="C#" MasterPageFile="~/Marketing_BY_Ammar_ALZoubi/Site.Master" AutoEventWireup="true" CodeBehind="ClientRegister.aspx.cs" Inherits="WP2_PROJECT.Marketing_BY_Ammar_ALZoubi.ClientRegister" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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

        .validation-message {
            color: #e53e3e;
            font-size: 0.85em;
            margin-top: 5px;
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

        @keyframes slideDown {
            from {
                opacity: 0;
                transform: translateY(-10px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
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

        /* Table Styles */
       .table-container {
            background: white;
            border-radius: 15px;
            box-shadow: 0 5px 25px rgba(0, 0, 0, 0.08);
            padding: 25px;
            overflow-x: auto;   /* يسمح بظهور Scroll أفقي بدل القص */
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

        /* Force gradient on header row */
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

        .btn-edit {
            background: linear-gradient(135deg, #fef3c7 0%, #fde68a 100%);
        }

        .btn-edit:hover {
            background: linear-gradient(135deg, #fde68a 0%, #fcd34d 100%);
            transform: translateY(-4px) scale(1.05);
            box-shadow: 0 8px 20px rgba(253, 224, 71, 0.5);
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
        .btn-view {
            background: linear-gradient(135deg, #dbeafe 0%, #bfdbfe 100%);
            color: #1e40af;
        }

        .btn-view:hover {
            background: linear-gradient(135deg, #bfdbfe 0%, #93c5fd 100%);
            transform: translateY(-2px) scale(1.05);
            box-shadow: 0 6px 15px rgba(59, 130, 246, 0.4);
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">


    <!-- Page Header -->
    <div class="page-header">
        <h1>Client Registration</h1>
        <p>Human Resources Management System</p>
    </div>

    <!-- Form Container -->
    <div class="form-container">

        <!-- Alerts -->
        <div id="alertSuccess" class="alert alert-success" runat="server" visible="false"> 
            Client registered successfully!
        </div>
        <div id="alertError" class="alert alert-error" runat="server" visible="false">
            An error occurred during registration. Please try again.
        </div>

        <!-- Personal Information Section -->
        <h2 class="section-title">Personal Information</h2>
        <div class="form-grid">

            <div class="form-group">
                <label><span class="required">*</span>First Name</label>
                <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control" placeholder="Enter first name" MaxLength="50" required />
            </div>

            <div class="form-group">
                <label><span class="required">*</span>Father Name</label>
                <asp:TextBox ID="txtFatherName" runat="server" CssClass="form-control" placeholder="Enter father name" MaxLength="50" required />
            </div>

            <div class="form-group">
                <label><span class="required">*</span>Mother Name</label>
                <asp:TextBox ID="txtMotherName" runat="server" CssClass="form-control" placeholder="Enter mother name" MaxLength="50" required />
            </div>

            <div class="form-group">
                <label><span class="required">*</span>Last Name</label>
                <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control" placeholder="Enter last name" MaxLength="50" required />
            </div>

            <div class="form-group">
                <label><span class="required">*</span>National ID</label>
                <asp:TextBox ID="txtNationalID" runat="server" CssClass="form-control" placeholder="Enter national ID" MaxLength="20" required />
            </div>

            <div class="form-group">
                <label><span class="required">*</span>Birth Date</label>
                <asp:TextBox ID="txtBirthDate" runat="server" CssClass="form-control" TextMode="Date" required />
            </div>

            <div class="form-group">
                <label>Phone Number</label>
                <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" placeholder="+963 xxx xxx xxx" MaxLength="20" />
            </div>

            <div class="form-group">
                <label>Email</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" placeholder="example@company.com" MaxLength="100" />
            </div>

           
            <div class="form-group">
                <label>City</label>
                <asp:DropDownList ID="ddlCity" runat="server" CssClass="form-control"
                    DataSourceID="SqlDataSourceCity" DataTextField="province_name" DataValueField="province_name">
                </asp:DropDownList>
                <asp:SqlDataSource ID="SqlDataSourceCity" runat="server"
                    ConnectionString='<%$ ConnectionStrings:STORE_DBConnectionString %>'
                    SelectCommand="SELECT province_name, province_id FROM province ORDER BY province_name">
                </asp:SqlDataSource>
            </div>

            <div class="form-group">
                    <label>Marketer</label>
                    <asp:DropDownList ID="ddlMarketer" runat="server" CssClass="form-control"
                        DataSourceID="SqlDataSourceMarketer" DataTextField="full_name" 
                        DataValueField="personal_id"
                        AppendDataBoundItems="true">
                        <asp:ListItem Text="-- No One --" Value="0" />
                    </asp:DropDownList>

                    <asp:SqlDataSource ID="SqlDataSourceMarketer" runat="server"
                        ConnectionString='<%$ ConnectionStrings:STORE_DBConnectionString %>'
                        SelectCommand="SELECT personal_id, ( firstName + ' ' + lastName) 
                        AS full_name FROM [PERSONAL_INFORMATION] WHERE department_id = (SELECT department_id FROM DEPARTMENT WHERE department_name='Marketing') ORDER BY [firstName], [lastName]">
                    </asp:SqlDataSource>
            </div>


            <div class="form-group">
                <label>Client Type</label>
                <asp:DropDownList ID="ddlClientType" runat="server" CssClass="form-control"
                    DataSourceID="SqlDataSourceTypes" DataTextField="type" DataValueField="customer_type_id">
                </asp:DropDownList>
                <asp:SqlDataSource ID="SqlDataSourceTypes" runat="server"
                    ConnectionString='<%$ ConnectionStrings:STORE_DBConnectionString %>'
                    SelectCommand="SELECT customer_type_id, type FROM customer_type">
                </asp:SqlDataSource>
            </div>


            <div class="form-group">
                <label>Status</label>
                <asp:DropDownList ID="ddlClientStatus" runat="server" CssClass="form-control"
                    DataSourceID="SqlDataSourceStatus" DataTextField="status" DataValueField="customer_status_id">
                </asp:DropDownList>
                <asp:SqlDataSource ID="SqlDataSourceStatus" runat="server"
                    ConnectionString='<%$ ConnectionStrings:STORE_DBConnectionString %>'
                    SelectCommand="SELECT * FROM [CUSTOMER_STATUS]">
                </asp:SqlDataSource>
            </div>

            <div class="form-group">
                <label>Gender</label>
                <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-control">
                    <asp:ListItem Text="Male" Value="Male" />
                    <asp:ListItem Text="Female" Value="Female" />
                </asp:DropDownList>
            </div>

            </div>
<!-- Photo Upload -->
<div class="form-group full-width photo-upload">
    <label>Photo</label>

    <div class="upload-wrapper">
        <div class="photo-preview" id="photoPreview">
            <span class="photo-placeholder">No photo selected</span>
        </div>

        <asp:FileUpload ID="fuPhoto" runat="server" CssClass="file-input" />

        <label for="<%= fuPhoto.ClientID %>" class="upload-btn">
            Upload Photo
        </label>
    </div>
</div>

<script>
    const fuPhoto = document.getElementById('<%= fuPhoto.ClientID %>');
    const preview = document.getElementById('photoPreview');

    fuPhoto.addEventListener('change', function () {
        if (this.files && this.files[0]) {
            const reader = new FileReader();
            reader.onload = function (e) {
                preview.innerHTML = `<img src="${e.target.result}" />`;
            }
            reader.readAsDataURL(this.files[0]);
        } else {
            preview.innerHTML = `<span class="photo-placeholder">No photo selected</span>`;
        }
    });
</script>

        <!-- Buttons -->
        <div class="button-group">
            <asp:Button ID="btnSave" runat="server" Text="Save Client" CssClass="btn btn-primary" OnClick="btnSave_Click" />
            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-secondary" 
                        OnClientClick="return confirm('Are you sure you want to cancel?');" CausesValidation="false" OnClick="btnCancel_Click" />
        </div>

    </div>

</asp:Content>