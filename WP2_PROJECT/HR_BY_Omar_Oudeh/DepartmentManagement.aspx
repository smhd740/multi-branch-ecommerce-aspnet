<%@ Page Title="" Language="C#" MasterPageFile="~/HR_BY_Omar_Oudeh/HR.Master" AutoEventWireup="true" CodeBehind="DepartmentManagement.aspx.cs" Inherits="WP2_PROJECT.HR_BY_Omar_Oudeh.DepartmentManagement" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Department Management - HR System
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <style>
        /* Page Header */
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

        /* Form Container */
        .form-container {
            background: white;
            border-radius: 15px;
            box-shadow: 0 5px 25px rgba(0, 0, 0, 0.08);
            padding: 40px;
            margin-bottom: 30px;
        }

        .section-title {
            font-size: 1.4em;
            font-weight: 700;
            color: #2d3748;
            margin-bottom: 25px;
            padding-bottom: 12px;
            border-bottom: 3px solid #667eea;
            display: inline-block;
        }

        /* Alert Messages */
        .alert {
            padding: 15px 20px;
            border-radius: 10px;
            margin-bottom: 20px;
            font-weight: 500;
            display: flex;
            align-items: center;
            gap: 10px;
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

        .alert-info {
            background: #bee3f8;
            color: #2c5282;
            border-left: 4px solid #4299e1;
        }

        /* Form Grid */
        .form-grid {
            display: grid;
            grid-template-columns: 2fr 1fr;
            gap: 20px;
            margin-bottom: 25px;
        }

        .form-group {
            display: flex;
            flex-direction: column;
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
            border-radius: 10px;
            font-size: 1em;
            transition: all 0.3s ease;
            font-family: 'Inter', sans-serif;
        }

        .form-control:focus {
            outline: none;
            border-color: #667eea;
            box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1);
        }

        /* Buttons */
        .btn-group {
            display: flex;
            gap: 12px;
        }

        .btn {
            padding: 14px 30px;
            border: none;
            border-radius: 10px;
            font-weight: 600;
            font-size: 1em;
            cursor: pointer;
            transition: all 0.3s ease;
            font-family: 'Inter', sans-serif;
        }

        .btn-primary {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            box-shadow: 0 4px 12px rgba(102, 126, 234, 0.3);
        }

        .btn-primary:hover {
            transform: translateY(-2px);
            box-shadow: 0 8px 20px rgba(102, 126, 234, 0.4);
        }

        .btn-secondary {
            background: #e2e8f0;
            color: #2d3748;
        }

        .btn-secondary:hover {
            background: #cbd5e0;
            transform: translateY(-2px);
        }

        /* GridView */
        .grid-container {
            background: white;
            border-radius: 15px;
            box-shadow: 0 5px 25px rgba(0, 0, 0, 0.08);
            padding: 30px;
            overflow-x: auto;
        }

        .departments-grid {
            width: 100%;
            border-collapse: separate;
            border-spacing: 0;
            border-radius: 12px;
            overflow: hidden;
        }

        .departments-grid > tbody > tr:first-child,
        .departments-grid tr:first-child {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%) !important;
        }

        .departments-grid > tbody > tr:first-child th,
        .departments-grid tr:first-child th {
            background: transparent !important;
            color: white !important;
            font-weight: 600 !important;
            padding: 18px 16px !important;
            text-align: center !important;
            border: none !important;
        }

        .departments-grid td {
            padding: 18px 16px;
            color: #2d3748;
            vertical-align: middle;
            text-align: center;
            border-bottom: 1px solid #e2e8f0;
        }

        .departments-grid tr:hover {
            background: #f7fafc;
        }

        .action-buttons {
            display: flex;
            gap: 10px;
            justify-content: center;
        }

        .btn-action {
            padding: 10px 20px;
            border-radius: 8px;
            text-decoration: none;
            font-size: 0.9em;
            font-weight: 600;
            transition: all 0.3s ease;
            border: none;
            cursor: pointer;
        }

        .btn-edit {
            background: linear-gradient(135deg, #fef3c7 0%, #fde68a 100%);
            color: #92400e;
        }

        .btn-edit:hover {
            transform: translateY(-2px);
            box-shadow: 0 4px 12px rgba(253, 224, 71, 0.4);
        }

        .btn-delete {
            background: linear-gradient(135deg, #fee2e2 0%, #fecaca 100%);
            color: #991b1b;
        }

        .btn-delete:hover {
            transform: translateY(-2px);
            box-shadow: 0 4px 12px rgba(252, 165, 165, 0.4);
        }

        @media (max-width: 768px) {
            .form-grid {
                grid-template-columns: 1fr;
            }

            .btn-group {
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
        <h1>🏢 Department Management</h1>
        <p>Add, edit, and manage company departments</p>
    </div>

    <!-- ValidationSummary -->
    <asp:ValidationSummary ID="valSummary" runat="server" 
        CssClass="validation-summary" 
        HeaderText="⚠️ Please fix the following errors:"
        ValidationGroup="DeptGroup" />

    <!-- Alert Messages -->
    <asp:Panel ID="pnlMessage" runat="server" Visible="false">
        <div class="alert" id="alertBox" runat="server">
            <asp:Label ID="lblMessage" runat="server"></asp:Label>
        </div>
    </asp:Panel>

    <!-- Add/Edit Department Form -->
    <div class="form-container">
        <div class="section-title">
            <asp:Label ID="lblFormTitle" runat="server" Text="➕ Add New Department"></asp:Label>
        </div>

        <div class="form-grid">
            <div class="form-group">
                <label>
                    <span class="required">*</span>
                    Department Name
                </label>
                <asp:TextBox ID="txtDepartmentName" runat="server" CssClass="form-control" 
                    placeholder="Enter department name" MaxLength="100" />
                <asp:RequiredFieldValidator ID="rfvDepartmentName" runat="server"
                    ControlToValidate="txtDepartmentName"
                    ErrorMessage="⚠️ Department name is required"
                    CssClass="validation-error"
                    Display="Dynamic"
                    ValidationGroup="DeptGroup">
                </asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="revDepartmentName" runat="server"
                    ControlToValidate="txtDepartmentName"
                    ValidationExpression="^[a-zA-Z\s]{2,100}$"
                    ErrorMessage="⚠️ Department name: 2-100 letters only"
                    CssClass="validation-error"
                    Display="Dynamic"
                    ValidationGroup="DeptGroup">
                </asp:RegularExpressionValidator>
                <asp:CustomValidator ID="cvDepartmentName" runat="server"
                    ControlToValidate="txtDepartmentName"
                    OnServerValidate="cvDepartmentName_ServerValidate"
                    ErrorMessage="⚠️ Department name already exists"
                    CssClass="validation-error"
                    Display="Dynamic"
                    ValidationGroup="DeptGroup">
                </asp:CustomValidator>
            </div>

            <div class="btn-group">
                <asp:Button ID="btnSave" runat="server" Text="💾 Save" 
                    CssClass="btn btn-primary" 
                    OnClick="btnSave_Click"
                    ValidationGroup="DeptGroup" />
                <asp:Button ID="btnCancel" runat="server" Text="✖️ Cancel" 
                    CssClass="btn btn-secondary" 
                    OnClick="btnCancel_Click"
                    CausesValidation="false" />
            </div>
        </div>
    </div>

    <!-- Departments List -->
    <div class="grid-container">
        <div class="section-title" style="margin-bottom: 20px;">📋 All Departments</div>
        
        <asp:GridView ID="gvDepartments" runat="server"
            CssClass="departments-grid"
            AutoGenerateColumns="False"
            DataKeyNames="department_id"
            OnRowCommand="gvDepartments_RowCommand"
            EmptyDataText="No departments found. Add your first department!">
            
            <Columns>
                <asp:BoundField DataField="department_id" HeaderText="ID" />
                <asp:BoundField DataField="department_name" HeaderText="Department Name" />
                
                <asp:TemplateField HeaderText="Employee Count">
                    <ItemTemplate>
                        <asp:Label ID="lblEmployeeCount" runat="server"
                            Text='<%# GetEmployeeCount(Eval("department_id")) %>'>
                        </asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <div class="action-buttons">
                            <asp:Button ID="btnEdit" runat="server"
                                Text="✏️ Edit"
                                CssClass="btn-action btn-edit"
                                CommandName="EditDept"
                                CommandArgument='<%# Eval("department_id") %>'
                                CausesValidation="false" />
                            
                            <asp:Button ID="btnDelete" runat="server"
                                Text="🗑️ Delete"
                                CssClass="btn-action btn-delete"
                                CommandName="DeleteDept"
                                CommandArgument='<%# Eval("department_id") %>'
                                OnClientClick="return confirm('Are you sure you want to delete this department?');"
                                CausesValidation="false" />
                        </div>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <script>
        // تلوين الحقول حسب Validation
        document.addEventListener('DOMContentLoaded', function() {
            const input = document.querySelector('#<%= txtDepartmentName.ClientID %>');
            if (input) {
                input.addEventListener('blur', function() {
                    if (this.value.trim() === '') {
                        this.style.borderColor = '#e53e3e';
                        this.style.backgroundColor = '#fff5f5';
                    }
                });
                
                input.addEventListener('input', function() {
                    if (this.value.trim() !== '') {
                        this.style.borderColor = '#e2e8f0';
                        this.style.backgroundColor = '#f7fafc';
                    }
                });
            }
        });
    </script>
</asp:Content>