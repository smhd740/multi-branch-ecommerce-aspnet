<%@ Page Title="" Language="C#" MasterPageFile="~/HR_BY_Omar_Oudeh/HR.Master" AutoEventWireup="true" CodeBehind="EmployeeDetails.aspx.cs" Inherits="WP2_PROJECT.HR_BY_Omar_Oudeh.EmployeeDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Employee Details
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&display=swap" rel="stylesheet">
    <style>
        body {
            font-family: 'Inter', sans-serif;
            background: #f5f7fa;
        }

        .page-header {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 35px 40px;
            border-radius: 15px;
            margin-bottom: 30px;
            box-shadow: 0 10px 30px rgba(102, 126, 234, 0.3);
        }

        .page-header h1 {
            font-size: 2.2em;
            font-weight: 700;
            margin-bottom: 8px;
        }

        .page-header p {
            opacity: 0.95;
            font-size: 1.1em;
        }

        .details-container {
            background: white;
            border-radius: 15px;
            box-shadow: 0 5px 25px rgba(0, 0, 0, 0.08);
            padding: 40px;
            max-width: 1200px;
            margin: 0 auto;
        }

        .employee-photo-section {
            text-align: center;
            margin-bottom: 40px;
        }

        .employee-photo-large {
            width: 200px;
            height: 200px;
            border-radius: 50%;
            object-fit: cover;
            border: 5px solid #667eea;
            box-shadow: 0 10px 30px rgba(102, 126, 234, 0.3);
        }

        .details-section {
            margin-bottom: 35px;
            padding: 25px;
            background: #f7fafc;
            border-radius: 12px;
        }

        .details-section h2 {
            color: #667eea;
            font-size: 1.4em;
            margin-bottom: 20px;
            padding-bottom: 10px;
            border-bottom: 2px solid #667eea;
        }

        .details-grid {
            display: grid;
            grid-template-columns: repeat(2, 1fr);
            gap: 20px;
        }

        .detail-item {
            display: flex;
            flex-direction: column;
            gap: 5px;
        }

        .detail-item.full-width {
            grid-column: 1 / -1;
        }

        .label {
            font-weight: 600;
            color: #2d3748;
            font-size: 0.9em;
            margin-bottom: 5px;
        }

        .value {
            font-size: 1.1em;
            color: #4a5568;
            padding: 10px 15px;
            background: white;
            border-radius: 8px;
            border: 2px solid transparent;
        }

        /* ⭐ Styles للـ Edit Mode */
        .form-control {
            width: 100%;
            padding: 12px 15px;
            border: 2px solid #e2e8f0;
            border-radius: 8px;
            font-size: 1em;
            transition: all 0.3s ease;
            font-family: 'Inter', sans-serif;
        }

        .form-control:focus {
            outline: none;
            border-color: #667eea;
            box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1);
        }

        .status-badge {
            display: inline-block;
            padding: 8px 16px;
            border-radius: 20px;
            font-weight: 600;
            font-size: 0.95em;
        }

        .status-active {
            background: #c6f6d5;
            color: #22543d;
        }

        .status-resigned {
            background: #fed7d7;
            color: #742a2a;
        }

        .status-fired {
            background: #feebc8;
            color: #7c2d12;
        }

        .status-unpaid-leave {
            background: #e9d8fd;
            color: #44337a;
        }

        .actions-section {
            display: flex;
            gap: 15px;
            justify-content: center;
            margin-top: 30px;
            padding-top: 25px;
            border-top: 2px solid #e2e8f0;
        }

        .btn {
            padding: 14px 35px;
            border: none;
            border-radius: 10px;
            font-size: 1em;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.3s ease;
        }

        .btn-primary {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            box-shadow: 0 4px 12px rgba(102, 126, 234, 0.3);
        }

        .btn-primary:hover {
            transform: translateY(-3px);
            box-shadow: 0 8px 20px rgba(102, 126, 234, 0.4);
        }

        .btn-success {
            background: linear-gradient(135deg, #48bb78 0%, #38a169 100%);
            color: white;
            box-shadow: 0 4px 12px rgba(72, 187, 120, 0.3);
        }

        .btn-success:hover {
            transform: translateY(-3px);
            box-shadow: 0 8px 20px rgba(72, 187, 120, 0.4);
        }

        .btn-secondary {
            background: #e2e8f0;
            color: #2d3748;
        }

        .btn-secondary:hover {
            background: #cbd5e0;
            transform: translateY(-3px);
        }

        .btn-danger {
            background: linear-gradient(135deg, #f56565 0%, #e53e3e 100%);
            color: white;
            box-shadow: 0 4px 12px rgba(245, 101, 101, 0.3);
        }

        .btn-danger:hover {
            transform: translateY(-3px);
            box-shadow: 0 8px 20px rgba(245, 101, 101, 0.4);
        }

        /* Alert Messages */
        .alert {
            padding: 15px 20px;
            border-radius: 10px;
            margin-bottom: 25px;
            font-weight: 500;
        }

        .alert-success {
            background: #c6f6d5;
            color: #22543d;
            border-left: 4px solid #48bb78;
        }

        .alert-danger {
            background: #fed7d7;
            color: #742a2a;
            border-left: 4px solid #f56565;
        }

        .validation-error {
            color: #f56565;
            font-size: 0.85em;
            margin-top: 5px;
            display: block;
        }

        @media (max-width: 768px) {
            .details-grid {
                grid-template-columns: 1fr;
            }

            .actions-section {
                flex-direction: column;
            }

            .btn {
                width: 100%;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header">
        <h1>📋 Employee Details</h1>
        <p>View and edit complete information about the employee</p>
    </div>

    <!-- Alert Messages -->
    <asp:Panel ID="pnlMessage" runat="server" Visible="false">
        <div class="alert" id="alertBox" runat="server">
            <asp:Label ID="lblMessage" runat="server"></asp:Label>
        </div>
    </asp:Panel>

    <div class="details-container">
        <!-- صورة الموظف -->
        <div class="employee-photo-section">
            <asp:Image ID="imgEmployee" runat="server" CssClass="employee-photo-large" 
                AlternateText="Employee Photo" />
        </div>

        <!-- المعلومات الشخصية -->
        <div class="details-section">
            <h2>👤 Personal Information</h2>
            <div class="details-grid">
                <div class="detail-item">
                    <span class="label">Employee ID:</span>
                    <asp:Label ID="lblPersonalID" runat="server" CssClass="value" />
                </div>
                
                <div class="detail-item">
                    <span class="label">First Name:</span>
                    <!-- View Mode -->
                    <asp:Label ID="lblFirstName" runat="server" CssClass="value" />
                    <!-- Edit Mode -->
                    <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control" 
                        Visible="false" MaxLength="50" />
                    <asp:RequiredFieldValidator ID="rfvFirstName" runat="server" 
                        ControlToValidate="txtFirstName"
                        ErrorMessage="⚠️ First name is required" 
                        CssClass="validation-error"
                        Display="Dynamic"
                        ValidationGroup="EditGroup">
                    </asp:RequiredFieldValidator>
                </div>
                
                <div class="detail-item">
                    <span class="label">Last Name:</span>
                    <asp:Label ID="lblLastName" runat="server" CssClass="value" />
                    <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control" 
                        Visible="false" MaxLength="50" />
                    <asp:RequiredFieldValidator ID="rfvLastName" runat="server" 
                        ControlToValidate="txtLastName"
                        ErrorMessage="⚠️ Last name is required" 
                        CssClass="validation-error"
                        Display="Dynamic"
                        ValidationGroup="EditGroup">
                    </asp:RequiredFieldValidator>
                </div>
                
                <div class="detail-item">
                    <span class="label">Father Name:</span>
                    <asp:Label ID="lblFather" runat="server" CssClass="value" />
                    <asp:TextBox ID="txtFather" runat="server" CssClass="form-control" 
                        Visible="false" MaxLength="50" />
                </div>
                
                <div class="detail-item">
                    <span class="label">Mother Name:</span>
                    <asp:Label ID="lblMother" runat="server" CssClass="value" />
                    <asp:TextBox ID="txtMother" runat="server" CssClass="form-control" 
                        Visible="false" MaxLength="50" />
                </div>
                
                <div class="detail-item">
                    <span class="label">National ID:</span>
                    <asp:Label ID="lblNationalID" runat="server" CssClass="value" />
                    <asp:TextBox ID="txtNationalID" runat="server" CssClass="form-control" 
                        Visible="false" MaxLength="11" />
                    <asp:RegularExpressionValidator ID="revNationalID" runat="server"
                        ControlToValidate="txtNationalID"
                        ErrorMessage="⚠️ National ID must be 11 digits"
                        ValidationExpression="^\d{11}$"
                        CssClass="validation-error"
                        Display="Dynamic"
                        ValidationGroup="EditGroup">
                    </asp:RegularExpressionValidator>
                </div>
                
                <div class="detail-item">
                    <span class="label">Birth Date:</span>
                    <asp:Label ID="lblBirthDate" runat="server" CssClass="value" />
                    <asp:TextBox ID="txtBirthDate" runat="server" CssClass="form-control" 
                        TextMode="Date" Visible="false" />
                </div>
                
                <div class="detail-item">
                    <span class="label">Age:</span>
                    <asp:Label ID="lblAge" runat="server" CssClass="value" />
                </div>
                
                <div class="detail-item">
                    <span class="label">Gender:</span>
                    <asp:Label ID="lblGender" runat="server" CssClass="value" />
                    <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-control" 
                        Visible="false">
                        <asp:ListItem Value="Male">Male</asp:ListItem>
                        <asp:ListItem Value="Female">Female</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
        </div>

        <!-- معلومات الاتصال -->
        <div class="details-section">
            <h2>📞 Contact Information</h2>
            <div class="details-grid">
                <div class="detail-item">
                    <span class="label">Phone:</span>
                    <asp:Label ID="lblPhone" runat="server" CssClass="value" />
                    <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" 
                        Visible="false" MaxLength="15" />
                    <asp:RegularExpressionValidator ID="revPhone" runat="server"
                        ControlToValidate="txtPhone"
                        ErrorMessage="⚠️ Invalid phone number (10-15 digits)"
                        ValidationExpression="^\d{10,15}$"
                        CssClass="validation-error"
                        Display="Dynamic"
                        ValidationGroup="EditGroup">
                    </asp:RegularExpressionValidator>
                </div>
                
                <div class="detail-item">
                    <span class="label">Email:</span>
                    <asp:Label ID="lblEmail" runat="server" CssClass="value" />
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" 
                        Visible="false" MaxLength="100" TextMode="Email" />
                    <asp:RegularExpressionValidator ID="revEmail" runat="server"
                        ControlToValidate="txtEmail"
                        ErrorMessage="⚠️ Invalid email format"
                        ValidationExpression="^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$"
                        CssClass="validation-error"
                        Display="Dynamic"
                        ValidationGroup="EditGroup">
                    </asp:RegularExpressionValidator>
                </div>
                
                <div class="detail-item full-width">
                    <span class="label">Address:</span>
                    <asp:Label ID="lblAddress" runat="server" CssClass="value" />
                    <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" 
                        Visible="false" MaxLength="200" TextMode="MultiLine" Rows="2" />
                </div>
            </div>
        </div>

        <!-- معلومات الوظيفة -->
        <div class="details-section">
            <h2>💼 Job Information</h2>
            <div class="details-grid">
                <div class="detail-item">
                    <span class="label">Department:</span>
                    <asp:Label ID="lblDepartment" runat="server" CssClass="value" />
                    <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="form-control" 
                        Visible="false">
                    </asp:DropDownList>
                </div>
                
                <div class="detail-item">
                    <span class="label">Status:</span>
                    <asp:Label ID="lblStatus" runat="server" CssClass="value status-badge" />
                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control" 
                        Visible="false">
                    </asp:DropDownList>
                </div>
                
                <div class="detail-item">
                    <span class="label">Salary:</span>
                    <asp:Label ID="lblSalary" runat="server" CssClass="value" />
                    <asp:TextBox ID="txtSalary" runat="server" CssClass="form-control" 
                        Visible="false" TextMode="Number" />
                    <asp:RangeValidator ID="rvSalary" runat="server"
                        ControlToValidate="txtSalary"
                        ErrorMessage="⚠️ Salary must be between 0 and 1000000"
                        MinimumValue="0"
                        MaximumValue="1000000"
                        Type="Integer"
                        CssClass="validation-error"
                        Display="Dynamic"
                        ValidationGroup="EditGroup">
                    </asp:RangeValidator>
                </div>
                
                <div class="detail-item">
                    <span class="label">Store:</span>
                    <asp:Label ID="lblStore" runat="server" CssClass="value" />
                    <asp:DropDownList ID="ddlStore" runat="server" CssClass="form-control" 
                        Visible="false">
                    </asp:DropDownList>
                </div>
                
                <div class="detail-item">
                    <span class="label">Warehouse:</span>
                    <asp:Label ID="lblWarehouse" runat="server" CssClass="value" />
                    <asp:DropDownList ID="ddlWarehouse" runat="server" CssClass="form-control" 
                        Visible="false">
                    </asp:DropDownList>
                </div>
            </div>
        </div>

        <!-- أزرار الإجراءات -->
        <div class="actions-section">
            <!-- View Mode Buttons -->
            <asp:Panel ID="pnlViewButtons" runat="server">
                <asp:Button ID="btnEdit" runat="server" Text="✏️ Edit Employee" 
                    CssClass="btn btn-primary" OnClick="btnEdit_Click" 
                    CausesValidation="false" />
                <asp:Button ID="btnBack" runat="server"
                    Text="← Back"
                    CssClass="btn btn-secondary"
                    CausesValidation="false"
                    OnClick="btnBack_Click" />


                            </asp:Panel>
            
            <!-- Edit Mode Buttons -->
            <asp:Panel ID="pnlEditButtons" runat="server" Visible="false">
                <asp:Button ID="btnSave" runat="server" Text="💾 Save Changes" 
                    CssClass="btn btn-success" OnClick="btnSave_Click"
                    ValidationGroup="EditGroup" />
                <asp:Button ID="btnCancel" runat="server" Text="✖️ Cancel" 
                    CssClass="btn btn-danger" OnClick="btnCancel_Click"
                    CausesValidation="false" />
            </asp:Panel>
        </div>
    </div>
</asp:Content>
