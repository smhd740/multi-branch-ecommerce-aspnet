<%@ Page Title="" Language="C#" MasterPageFile="~/Marketing_BY_Ammar_ALZoubi/Site.Master" AutoEventWireup="true" CodeBehind="SearchClients.aspx.cs" Inherits="WP2_PROJECT.Marketing_BY_Ammar_ALZoubi.SearchClients" %>

<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Customer List - Search & Manage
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

        /* Search Container */
        .search-container {
            background: white;
            border-radius: 15px;
            box-shadow: 0 5px 25px rgba(0, 0, 0, 0.08);
            padding: 35px;
            margin-bottom: 30px;
        }

        .section-title {
            font-size: 1.3em;
            font-weight: 700;
            color: #2d3748;
            margin-bottom: 25px;
            padding-bottom: 12px;
            border-bottom: 3px solid #667eea;
            display: inline-block;
        }

        /* Search Grid */
        .search-grid {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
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
            padding: 12px 16px;
            border: 2px solid #e2e8f0;
            border-radius: 10px;
            font-size: 0.95em;
            font-family: 'Inter', sans-serif;
            transition: all 0.3s ease;
            background: #f7fafc;
        }

        .form-control:focus {
            outline: none;
            border-color: #667eea;
            background: white;
            box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1);
        }

        /* Button Group */
        .button-group {
            display: flex;
            gap: 12px;
            flex-wrap: wrap;
        }

        .btn {
            padding: 12px 28px;
            border: none;
            border-radius: 10px;
            font-size: 0.95em;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.3s ease;
            font-family: 'Inter', sans-serif;
        }

        .btn-search {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            box-shadow: 0 4px 15px rgba(102, 126, 234, 0.3);
        }

        .btn-search:hover {
            transform: translateY(-2px);
            box-shadow: 0 6px 20px rgba(102, 126, 234, 0.4);
        }

        .btn-clear {
            background: #e2e8f0;
            color: #2d3748;
        }

        .btn-clear:hover {
            background: #cbd5e0;
            transform: translateY(-2px);
        }

        .btn-show-all {
            background: #48bb78;
            color: white;
        }

        .btn-show-all:hover {
            background: #38a169;
            transform: translateY(-2px);
        }

        /* Results Container */
        .results-container {
            background: white;
            border-radius: 15px;
            box-shadow: 0 5px 25px rgba(0, 0, 0, 0.08);
            padding: 30px;
            margin-bottom: 30px;
        }

        .results-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 25px;
            flex-wrap: wrap;
            gap: 15px;
        }

        .results-count {
            font-size: 1.1em;
            font-weight: 600;
            color: #2d3748;
        }

        .results-count span {
            color: #667eea;
            font-size: 1.3em;
        }

        /* Alert Messages */
        .alert {
            padding: 15px 20px;
            border-radius: 10px;
            margin-bottom: 20px;
            font-weight: 500;
            display: none;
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

        .alert-info {
            background: #d1ecf1;
            color: #0c5460;
            border: 1px solid #bee5eb;
        }

        /* GridView Styles */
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
            padding: 18px 14px !important;
            text-align: center !important;
            font-size: 0.9em !important;
            border: none !important;
        }

        .table-row {
            border-bottom: 1px solid #e2e8f0;
            transition: all 0.3s ease;
            background: white;
        }

        .table-row:hover {
            background: linear-gradient(90deg, #f7fafc 0%, #edf2f7 100%);
            transform: translateX(3px);
            box-shadow: -3px 0 10px rgba(102, 126, 234, 0.1);
        }

        .table-row-alt {
            background: #fafafa;
        }

        .table-row-alt:hover {
            background: linear-gradient(90deg, #f7fafc 0%, #edf2f7 100%);
            transform: translateX(3px);
            box-shadow: -3px 0 10px rgba(102, 126, 234, 0.1);
        }

        .edit-row {
            background: #fff3cd !important;
            box-shadow: 0 0 15px rgba(255, 193, 7, 0.3);
        }

        .employees-table td {
            padding: 18px 14px;
            color: #2d3748;
            vertical-align: middle;
            font-size: 0.9em;
            text-align: center;
            border-bottom: 1px solid #f0f0f0;
        }

        .cell-id {
            font-weight: 700;
            color: #667eea;
            font-size: 1.1em;
        }

        .employee-photo {
            width: 60px;
            height: 60px;
            border-radius: 50%;
            object-fit: cover;
            border: 3px solid #667eea;
            box-shadow: 0 3px 12px rgba(102, 126, 234, 0.2);
            transition: all 0.3s ease;
        }

        .employee-photo:hover {
            transform: scale(1.15) rotate(5deg);
            box-shadow: 0 6px 20px rgba(102, 126, 234, 0.35);
        }

        /* Action Buttons */
        .action-buttons {
            display: flex;
            gap: 8px;
            justify-content: center;
        }

        .btn-action {
            padding: 10px 14px;
            border-radius: 8px;
            border: none;
            cursor: pointer;
            transition: all 0.3s ease;
            font-size: 1.1em;
            min-width: 42px;
            display: inline-flex;
            align-items: center;
            justify-content: center;
        }

        .btn-edit {
            background: linear-gradient(135deg, #fef3c7 0%, #fde68a 100%);
            color: #92400e;
        }

        .btn-edit:hover {
            background: linear-gradient(135deg, #fde68a 0%, #fcd34d 100%);
            transform: translateY(-2px) scale(1.05);
            box-shadow: 0 6px 15px rgba(253, 224, 71, 0.4);
        }

        .btn-delete {
            background: linear-gradient(135deg, #fee2e2 0%, #fecaca 100%);
            color: #991b1b;
        }

        .btn-delete:hover {
            background: linear-gradient(135deg, #fecaca 0%, #fca5a5 100%);
            transform: translateY(-2px) scale(1.05);
            box-shadow: 0 6px 15px rgba(252, 165, 165, 0.4);
        }

        .btn-update {
            background: linear-gradient(135deg, #d1fae5 0%, #a7f3d0 100%);
            color: #065f46;
        }

        .btn-update:hover {
            background: linear-gradient(135deg, #a7f3d0 0%, #6ee7b7 100%);
            transform: translateY(-2px) scale(1.05);
        }

        .btn-cancel {
            background: linear-gradient(135deg, #e5e7eb 0%, #d1d5db 100%);
            color: #374151;
        }

        .btn-cancel:hover {
            background: linear-gradient(135deg, #d1d5db 0%, #9ca3af 100%);
            transform: translateY(-2px) scale(1.05);
        }

        /* Pagination */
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
            display: inline-block;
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

        /* Responsive */
        @media (max-width: 1024px) {
            .search-grid {
                grid-template-columns: repeat(2, 1fr);
            }
        }

        @media (max-width: 768px) {
            .search-container, .results-container {
                padding: 20px;
            }

            .search-grid {
                grid-template-columns: 1fr;
            }

            .button-group {
                flex-direction: column;
            }

            .btn {
                width: 100%;
            }

            .employees-table {
                font-size: 0.85em;
            }

            .employee-photo {
                width: 50px;
                height: 50px;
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

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Page Header -->
    <div class="page-header">
        <h1>🔍 Customer List & Search</h1>
        <p>Search, view, edit and manage all Customer</p>
    </div>
    <div style="margin-bottom: 20px;">
        <asp:Label ID="lblMessage" runat="server" style="font-size: 1.1em; font-weight: 600;"></asp:Label>
    </div>
    <!-- Search Container -->
    <div class="search-container">
        <div class="section-title">Advanced Search Filters</div>
        
        <div class="search-grid">
            <div class="form-group">
                <label>First Name</label>
                <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control" placeholder="Search by first name" />
            </div>

            <div class="form-group">
                <label>Last Name</label>
                <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control" placeholder="Search by last name" />
            </div>

            <div class="form-group">
                <label>National ID</label>
                <asp:TextBox ID="txtNationalID" runat="server" CssClass="form-control" placeholder="Search by national ID" />
            </div>

            <div class="form-group">
                <label>Email</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Search by email" />
            </div>

            <div class="form-group">
                <label>Phone</label>
                <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" placeholder="Search by phone" />
            </div>

            <div class="form-group">
                <label>Type</label>
                <asp:DropDownList ID="ddlCustomer_type" runat="server" CssClass="form-control" 
                    DataSourceID="SqlDataSourceCustomer_type" 
                    DataTextField="type" 
                    DataValueField="type"
                    AppendDataBoundItems="true">
                    <asp:ListItem Text="-- All Types --" Value="" />
                </asp:DropDownList>
                <asp:SqlDataSource ID="SqlDataSourceCustomer_type" runat="server"
        ConnectionString="<%$ ConnectionStrings:STORE_DBConnectionString %>"
        SelectCommand="SELECT * FROM [CUSTOMER_TYPE]" />
            </div>

            <div class="form-group">
                <label>Status</label>
                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control"
                    DataSourceID="SqlDataSourceStatus"
                    DataTextField="status"
                    DataValueField="status"
                    AppendDataBoundItems="true">
                    <asp:ListItem Text="-- All Statuses --" Value="" />
                </asp:DropDownList>
                <asp:SqlDataSource ID="SqlDataSourceStatus" runat="server"
                    ConnectionString="<%$ ConnectionStrings:STORE_DBConnectionString %>"
                    SelectCommand="SELECT * FROM [CUSTOMER_STATUS]" />
            </div>            
        </div>

        <div class="button-group">
            <asp:Button ID="btnSearch" runat="server" Text="🔍 Search" CssClass="btn btn-search" OnClick="btnSearch_Click" />
            <asp:Button ID="btnShowAll" runat="server" Text="📋 Show All" CssClass="btn btn-show-all" OnClick="btnShowAll_Click" />
            <asp:Button ID="btnClear" runat="server" Text="🗑 Clear Filters" CssClass="btn btn-clear" OnClick="btnClear_Click" />
        </div>
    </div>

    <!-- Results Container -->
    <div class="results-container">
        <!-- Alert Messages -->
        <div id="alertSuccess" class="alert alert-success" runat="server">
            ✓ Operation completed successfully!
        </div>
        <div id="alertError" class="alert alert-error" runat="server">
            ✗ An error occurred. Please try again.
        </div>
        <div id="alertInfo" class="alert alert-info" runat="server">
            ℹ Information message
        </div>

        <!-- Results Header -->
        <div class="results-header">
            <div class="results-count">
                Results: <span><asp:Label ID="lblResultCount" runat="server" Text="0"></asp:Label></span> Customers
            </div>
        </div>

        <!-- GridView -->
        <asp:GridView ID="GridView1" runat="server"
            AutoGenerateColumns="False"
            CssClass="employees-table"
            DataKeyNames="personal_id"
            AllowPaging="True"
            EmptyDataText="No customers found matching your search criteria."
            GridLines="None"
            OnRowEditing="GridView1_RowEditing"
            OnRowCancelingEdit="GridView1_RowCancelingEdit"
            OnRowUpdating="GridView1_RowUpdating"
            OnRowDeleting="GridView1_RowDeleting"
            OnRowDataBound="GridView1_RowDataBound"
            OnPageIndexChanging="GridView1_PageIndexChanging" >

            <HeaderStyle CssClass="table-header" />
            <RowStyle CssClass="table-row" />
            <AlternatingRowStyle CssClass="table-row-alt" />
            <EditRowStyle CssClass="edit-row" />
            <PagerStyle CssClass="pagination" />

            <Columns>
                <asp:BoundField DataField="personal_id" HeaderText="ID" ReadOnly="true" ItemStyle-CssClass="cell-id" />

                <asp:TemplateField HeaderText="Photo">
                    <ItemTemplate>
                        <asp:Image ID="imgEmployee" runat="server"
                            EnableViewState="false"
                            ImageUrl='<%# GetImageUrl(Eval("upload_file")) %>'
                            CssClass="employee-photo"
                            AlternateText="Customer Photo" />
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="First Name">
                    <ItemTemplate>
                        <%# Eval("firstname") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtFirstName" runat="server" Text='<%# Bind("firstname") %>' CssClass="form-control" />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Last Name">
                    <ItemTemplate>
                        <%# Eval("lastname") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtLastName" runat="server" Text='<%# Bind("lastname") %>' CssClass="form-control" />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="National ID">
                    <ItemTemplate>
                        <%# Eval("national_number") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtNationalID" runat="server" Text='<%# Bind("national_number") %>' CssClass="form-control" />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Phone">
                    <ItemTemplate>
                        <%# Eval("phone") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtPhone" runat="server" Text='<%# Bind("phone") %>' CssClass="form-control" />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Email">
                    <ItemTemplate>
                        <%# Eval("email") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtEmail" runat="server" Text='<%# Bind("email") %>' CssClass="form-control" />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Type">
                    <ItemTemplate>
                        <%# Eval("type") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:DropDownList ID="ddlClientType" runat="server" CssClass="form-control"
                            DataSourceID="SqlDataSourceTypes" DataTextField="type" DataValueField="customer_type_id">
                        </asp:DropDownList>
                        <asp:SqlDataSource ID="SqlDataSourceTypes" runat="server"
                            ConnectionString='<%$ ConnectionStrings:STORE_DBConnectionString %>'
                            SelectCommand="SELECT * FROM customer_type">
                        </asp:SqlDataSource>
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Status">
                    <ItemTemplate>
                        <%# Eval("status") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:DropDownList ID="ddlClientStatus" runat="server" CssClass="form-control"
                            DataSourceID="SqlDataSourceStatusEdit" DataTextField="status" DataValueField="customer_status_id">
                        </asp:DropDownList>
                        <asp:SqlDataSource ID="SqlDataSourceStatusEdit" runat="server"
                            ConnectionString='<%$ ConnectionStrings:STORE_DBConnectionString %>'
                            SelectCommand="SELECT * FROM [CUSTOMER_STATUS]">
                        </asp:SqlDataSource>
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Marketing Responsible">
                    <ItemTemplate>
                        <%# Eval("marketer_firstname") + " " + Eval("marketer_lastname") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:DropDownList ID="ddlMarketer" runat="server" CssClass="form-control" AppendDataBoundItems="true">
                        </asp:DropDownList>
                        <asp:SqlDataSource ID="SqlDataSourceMarketers" runat="server"
                            ConnectionString='<%$ ConnectionStrings:STORE_DBConnectionString %>'
                            SelectCommand="SELECT personal_id, (firstName + ' ' + lastName) AS FullName 
                                           FROM personal_information 
                                           WHERE department_id = (SELECT department_id FROM DEPARTMENT WHERE department_name='Marketing')">
                        </asp:SqlDataSource>
                    </EditItemTemplate>
                </asp:TemplateField>



                

                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <div class="action-buttons">
                            <asp:HyperLink ID="lnkDetails" runat="server"
                                NavigateUrl='<%# "ClientDetails.aspx?id=" + Eval("personal_id") %>'
                                CssClass="btn-action btn-view"
                                ToolTip="View Details">
                                👁
                            </asp:HyperLink>
                            <asp:LinkButton ID="lnkEdit" runat="server"
                                CommandName="Edit"
                                CssClass="btn-action btn-edit"
                                ToolTip="Edit">
                                ✏
                            </asp:LinkButton>
                            <asp:LinkButton ID="lnkDelete" runat="server"
                                CommandName="Delete"
                                CssClass="btn-action btn-delete"
                                ToolTip="Delete">
                                🗑
                            </asp:LinkButton>
                        </div>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <div class="action-buttons">
                            <asp:LinkButton ID="lnkUpdate" runat="server"
                                CommandName="Update"
                                CssClass="btn-action btn-update"
                                ToolTip="Save">
                                ✓
                            </asp:LinkButton>
                            <asp:LinkButton ID="lnkCancel" runat="server"
                                CommandName="Cancel"
                                CssClass="btn-action btn-cancel"
                                ToolTip="Cancel">
                                ✗
                            </asp:LinkButton>
                        </div>
                    </EditItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <asp:SqlDataSource ID="SqlDataSource1" runat="server"
            ConnectionString="<%$ ConnectionStrings:STORE_DBConnectionString %>"
            SelectCommand="SELECT [customer_type_id] FROM [CUSTOMER_TYPE]">
</asp:SqlDataSource>
    </div>

    <script>
        // Auto-hide alerts after 4 seconds
        window.addEventListener('DOMContentLoaded', function () {
            const alerts = document.querySelectorAll('.alert');
            alerts.forEach(alert => {
                if (alert.style.display !== 'none') {
                    setTimeout(() => {
                        alert.style.display = 'none';
                    }, 4000);
                }
            });
        });
    </script>
</asp:Content>
