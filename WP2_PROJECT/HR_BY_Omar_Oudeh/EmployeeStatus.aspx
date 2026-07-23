<%@ Page Title="" Language="C#" MasterPageFile="~/HR_BY_Omar_Oudeh/HR.Master" AutoEventWireup="true" CodeBehind="EmployeeStatus.aspx.cs" Inherits="WP2_PROJECT.HR_BY_Omar_Oudeh.EmployeeStatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Employee Status Management
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&display=swap" rel="stylesheet">
    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }

        body {
            font-family: 'Inter', sans-serif;
            background: #f5f7fa;
            color: #2d3748;
        }

        .container-fluid {
            padding: 30px;
            max-width: 1400px;
            margin: 0 auto;
        }

        /* ============ Page Header ============ */
        .page-header {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 35px 40px;
            border-radius: 15px;
            margin-bottom: 30px;
            box-shadow: 0 10px 30px rgba(102, 126, 234, 0.3);
            position: relative;
            overflow: hidden;
        }

        .page-header::before {
            content: '';
            position: absolute;
            top: -50%;
            right: -10%;
            width: 350px;
            height: 350px;
            background: radial-gradient(circle, rgba(255,255,255,0.1) 0%, transparent 70%);
            border-radius: 50%;
        }

        .page-header-content {
            position: relative;
            z-index: 1;
        }

        .page-header h2 {
            font-size: 2.2em;
            font-weight: 700;
            margin-bottom: 8px;
            display: flex;
            align-items: center;
            gap: 12px;
        }

        .page-header p {
            opacity: 0.95;
            font-size: 1.1em;
            font-weight: 400;
        }

        /* ============ Search Section ============ */
        .search-section {
            background: white;
            padding: 30px;
            border-radius: 12px;
            box-shadow: 0 2px 15px rgba(0, 0, 0, 0.08);
            margin-bottom: 30px;
        }

        .section-title {
            color: #2d3748;
            font-size: 1.4em;
            font-weight: 700;
            margin-bottom: 25px;
            padding-bottom: 12px;
            border-bottom: 3px solid #667eea;
            display: flex;
            align-items: center;
            gap: 10px;
        }

        .filter-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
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

        .form-control {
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

        .form-control:hover {
            border-color: #cbd5e0;
        }

        /* ============ Buttons ============ */
        .button-group {
            display: flex;
            gap: 12px;
            flex-wrap: wrap;
        }

        .btn {
            padding: 12px 30px;
            border: none;
            border-radius: 8px;
            font-weight: 600;
            font-size: 1em;
            cursor: pointer;
            transition: all 0.3s ease;
            display: inline-flex;
            align-items: center;
            gap: 8px;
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

        .btn-success {
            background: linear-gradient(135deg, #48bb78 0%, #38a169 100%);
            color: white;
            box-shadow: 0 4px 12px rgba(72, 187, 120, 0.3);
        }

        .btn-success:hover {
            transform: translateY(-2px);
            box-shadow: 0 8px 20px rgba(72, 187, 120, 0.4);
        }

        .btn-clear {
            background: #f7fafc;
            color: #2d3748;
            border: 2px solid #e2e8f0;
        }

        .btn-clear:hover {
            background: #edf2f7;
            border-color: #cbd5e0;
            transform: translateY(-2px);
        }

        .btn-sm {
            padding: 8px 18px;
            font-size: 0.9em;
        }

        /* ============ Grid Section ============ */
        .grid-section {
            background: white;
            padding: 30px;
            border-radius: 12px;
            box-shadow: 0 2px 15px rgba(0, 0, 0, 0.08);
            overflow-x: auto;
        }

        /* ============ GridView Table ============ */
        .grid-view {
            width: 100%;
            border-collapse: separate;
            border-spacing: 0;
            margin-top: 20px;
        }

        .grid-view th {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 16px 12px;
            text-align: center;
            font-weight: 600;
            font-size: 0.95em;
            white-space: nowrap;
            border: none;
        }

        .grid-view th:first-child {
            border-top-left-radius: 10px;
        }

        .grid-view th:last-child {
            border-top-right-radius: 10px;
        }

        .grid-view td {
            padding: 16px 12px;
            border-bottom: 1px solid #e2e8f0;
            color: #2d3748;
            text-align: center;
            vertical-align: middle;
        }

        .grid-view tr:hover {
            background: #f7fafc;
            transition: all 0.2s ease;
        }

        .grid-view tr:last-child td {
            border-bottom: none;
        }

        /* ============ Employee Photo ============ */
        .employee-photo {
            width: 60px;
            height: 60px;
            border-radius: 50%;
            object-fit: cover;
            border: 3px solid #667eea;
            box-shadow: 0 3px 10px rgba(102, 126, 234, 0.2);
            transition: all 0.3s ease;
            display: block;
            margin: 0 auto;
        }

        .employee-photo:hover {
            transform: scale(1.15);
            box-shadow: 0 6px 20px rgba(102, 126, 234, 0.4);
            border-color: #764ba2;
        }

        /* ============ Status Badges ============ */
        .status-badge {
            display: inline-block;
            padding: 6px 16px;
            border-radius: 20px;
            font-size: 0.85em;
            font-weight: 600;
            white-space: nowrap;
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

        /* ============ Alert Messages ============ */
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

        /* ============ Empty State ============ */
        .empty-state {
            text-align: center;
            padding: 60px 20px;
            color: #718096;
        }

        .empty-state-icon {
            font-size: 4em;
            margin-bottom: 20px;
            opacity: 0.5;
        }

        .empty-state h3 {
            font-size: 1.5em;
            margin-bottom: 10px;
            color: #2d3748;
        }

        .empty-state p {
            font-size: 1em;
            color: #718096;
        }

        /* ============ Responsive Design ============ */
        @media (max-width: 768px) {
            .container-fluid {
                padding: 15px;
            }

            .page-header {
                padding: 25px 20px;
            }

            .page-header h2 {
                font-size: 1.6em;
            }

            .search-section, .grid-section {
                padding: 20px;
            }

            .filter-grid {
                grid-template-columns: 1fr;
            }

            .button-group {
                flex-direction: column;
            }

            .btn {
                width: 100%;
                justify-content: center;
            }

            .grid-view {
                font-size: 0.85em;
            }

            .grid-view th,
            .grid-view td {
                padding: 10px 8px;
            }

            .employee-photo {
                width: 50px;
                height: 50px;
            }
        }

        /* ============ Loading State ============ */
        .loading {
            text-align: center;
            padding: 40px;
            color: #667eea;
        }

        .loading::after {
            content: '⏳';
            font-size: 3em;
            animation: spin 2s linear infinite;
        }

        @keyframes spin {
            0% { transform: rotate(0deg); }
            100% { transform: rotate(360deg); }
        }
    </style>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <!-- Page Header -->
        <div class="page-header">
            <div class="page-header-content">
                <h2>🔄 Employee Status Management</h2>
                <p>Update and manage employee status (Active - Fired - Resigned - Unpaid Leave)</p>
            </div>
        </div>

        <!-- Alert Messages -->
        <asp:Panel ID="pnlMessage" runat="server" Visible="false">
            <div class="alert" id="alertBox" runat="server">
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
            </div>
        </asp:Panel>

        <!-- Search and Filter Section -->
        <div class="search-section">
            <h3 class="section-title">🔍 Search & Filter Employees</h3>
            
            <div class="filter-grid">
                <div class="form-group">
                    <label>👤 First Name</label>
                    <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control" 
                        placeholder="Enter first name"></asp:TextBox>
                </div>

                <div class="form-group">
                    <label>👤 Last Name</label>
                    <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control" 
                        placeholder="Enter last name"></asp:TextBox>
                </div>

                <div class="form-group">
                    <label>🏢 Department</label>
                    <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="form-control">
                    </asp:DropDownList>
                </div>

                <div class="form-group">
                    <label>📊 Current Status</label>
                    <asp:DropDownList ID="ddlCurrentStatus" runat="server" CssClass="form-control">
                    </asp:DropDownList>
                </div>
            </div>

            <div class="button-group">
                <asp:Button ID="btnSearch" runat="server" Text="🔍 Search" 
                    CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                <asp:Button ID="btnClear" runat="server" Text="🔄 Clear Filters" 
                    CssClass="btn btn-clear" OnClick="btnClear_Click" />
                <asp:Button ID="btnShowAll" runat="server" Text="📋 Show All" 
                    CssClass="btn btn-primary" OnClick="btnShowAll_Click" />
            </div>
        </div>

        <!-- Data Grid Section -->
        <div class="grid-section">
            <h3 class="section-title">📊 Employees List</h3>
            
            <asp:GridView ID="gvEmployees" runat="server" 
                CssClass="grid-view"
                AutoGenerateColumns="False"
                DataKeyNames="personal_id"
                OnRowCommand="gvEmployees_RowCommand"
                OnRowDataBound="gvEmployees_RowDataBound">
                
                <EmptyDataTemplate>
                    <div class="empty-state">
                        <div class="empty-state-icon">🔍</div>
                        <h3>No Employees Found</h3>
                        <p>Try adjusting your search filters or add new employees</p>
                    </div>
                </EmptyDataTemplate>
                
                <Columns>
                    <asp:BoundField DataField="personal_id" HeaderText="ID" />
                    
                    <asp:TemplateField HeaderText="📸 Photo">
                        <ItemTemplate>
                            <asp:Image ID="imgEmployee" runat="server"
                                ImageUrl='<%# GetImageUrl(Eval("upload_file")) %>'
                                CssClass="employee-photo"
                                AlternateText="Employee Photo" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:BoundField DataField="firstName" HeaderText="First Name" />
                    <asp:BoundField DataField="lastName" HeaderText="Last Name" />
                    <asp:BoundField DataField="department_name" HeaderText="Department" />
                    <asp:BoundField DataField="role_type" HeaderText="Role" />
                    
                    <asp:TemplateField HeaderText="Current Status">
                        <ItemTemplate>
                            <span class='<%# GetStatusClass(Eval("status")) %>'>
                                <%# Eval("status") %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="New Status">
                        <ItemTemplate>
                            <asp:DropDownList ID="ddlNewStatus" runat="server" CssClass="form-control">
                            </asp:DropDownList>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:Button ID="btnUpdate" runat="server" 
                                Text="Update" 
                                CssClass="btn btn-success btn-sm" 
                                CommandName="UpdateStatus" 
                                CommandArgument='<%# Eval("personal_id") %>'
                                OnClientClick="return confirm('Are you sure you want to change this employee status?');" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
