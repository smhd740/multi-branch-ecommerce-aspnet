<%@ Page Title="" Language="C#" MasterPageFile="~/Stores_Management_BY_MHD_ALSaleh/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="WP2_PROJECT.Stores_Management_BY_MHD_ALSaleh.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Dashboard - Store Management System
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    
    <style>
        .stats-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
            gap: 25px;
            margin-bottom: 40px;
        }
        
        .stat-card {
            background: white;
            padding: 30px;
            border-radius: 15px;
            box-shadow: 0 5px 20px rgba(0, 0, 0, 0.08);
            transition: all 0.3s ease;
            position: relative;
            overflow: hidden;
        }
        
        .stat-card::before {
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            width: 5px;
            height: 100%;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
        }
        
        .stat-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 10px 30px rgba(102, 126, 234, 0.2);
        }
        
        .stat-icon {
            font-size: 3em;
            margin-bottom: 15px;
        }
        
        .stat-number {
            font-size: 2.5em;
            font-weight: 700;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            -webkit-background-clip: text;
            -webkit-text-fill-color: transparent;
            background-clip: text;
            margin-bottom: 10px;
        }
        
        .stat-label {
            color: #718096;
            font-size: 1.1em;
            font-weight: 500;
        }
        
        .quick-actions {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
            gap: 20px;
            margin-bottom: 40px;
        }
        
        .quick-action-btn {
            padding: 25px;
            background: white;
            border-radius: 15px;
            box-shadow: 0 5px 20px rgba(0, 0, 0, 0.08);
            text-align: center;
            text-decoration: none;
            color: #2d3748;
            transition: all 0.3s ease;
            display: block;
        }
        
        .quick-action-btn:hover {
            transform: translateY(-5px);
            box-shadow: 0 10px 30px rgba(102, 126, 234, 0.2);
            color: #667eea;
        }
        
        .quick-action-icon {
            font-size: 2.5em;
            margin-bottom: 10px;
        }
        
        .recent-stores-card {
            background: white;
            padding: 30px;
            border-radius: 15px;
            box-shadow: 0 5px 20px rgba(0, 0, 0, 0.08);
        }
    </style>
    
    <div class="page-header">
        <h1>🏠 Dashboard</h1>
        <p>Welcome to Store Management System</p>
    </div>

    <div class="stats-grid">
        <div class="stat-card">
            <div class="stat-icon">🏪</div>
            <div class="stat-number">
                <asp:Label ID="lblTotalStores" runat="server" Text="0"></asp:Label>
            </div>
            <div class="stat-label">Total Stores</div>
        </div>
        
        <div class="stat-card">
            <div class="stat-icon">👥</div>
            <div class="stat-number">
                <asp:Label ID="lblTotalEmployees" runat="server" Text="0"></asp:Label>
            </div>
            <div class="stat-label">Total Employees</div>
        </div>
        
        <div class="stat-card">
            <div class="stat-icon">📦</div>
            <div class="stat-number">
                <asp:Label ID="lblTotalProducts" runat="server" Text="0"></asp:Label>
            </div>
            <div class="stat-label">Total Products</div>
        </div>
        
        <div class="stat-card">
            <div class="stat-icon">🏭</div>
            <div class="stat-number">
                <asp:Label ID="lblTotalWarehouses" runat="server" Text="0"></asp:Label>
            </div>
            <div class="stat-label">Total Warehouses</div>
        </div>
    </div>

    <div class="form-container">
        <h2 class="section-title">Quick Actions</h2>
        
        <div class="quick-actions">
            <asp:HyperLink ID="lnkAddStore" runat="server" 
                NavigateUrl="StoreAdd.aspx" 
                CssClass="quick-action-btn">
                <div class="quick-action-icon">➕</div>
                <div>Add New Store</div>
            </asp:HyperLink>
            
            <asp:HyperLink ID="lnkManageStores" runat="server" 
                NavigateUrl="StoreManagement.aspx" 
                CssClass="quick-action-btn">
                <div class="quick-action-icon">🏪</div>
                <div>Manage Stores</div>
            </asp:HyperLink>
        </div>
    </div>

    <div class="recent-stores-card">
        <h2 class="section-title">Recent Stores</h2>
        
        
        <asp:GridView ID="gvRecentStores" runat="server" 
            AutoGenerateColumns="False"
            CssClass="data-table"
            DataKeyNames="store_id"
            EmptyDataText="No stores available"
            OnRowCommand="gvRecentStores_RowCommand"
            OnRowDataBound="gvRecentStores_RowDataBound">
            
            <Columns>
                <asp:BoundField DataField="store_id" HeaderText="ID" />
                <asp:BoundField DataField="store_name" HeaderText="Store Name" />
                <asp:BoundField DataField="city" HeaderText="City" />
                <asp:BoundField DataField="address" HeaderText="Address" />
                <asp:BoundField DataField="phone" HeaderText="Phone" />
                <asp:BoundField DataField="manager_name" HeaderText="Manager" />
                
                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <div class="action-buttons">
                            <asp:HyperLink ID="lnkView" runat="server" 
                                CssClass="btn-action btn-view"
                                NavigateUrl='<%# "StoreDetails.aspx?id=" + Eval("store_id") %>'
                                ToolTip="View Details">
                                👁
                            </asp:HyperLink>
                            
                            <asp:LinkButton ID="btnDelete" runat="server" 
                                CssClass="btn-action btn-delete"
                                CommandName="DeleteStore"
                                CommandArgument='<%# Eval("store_id") %>'
                                OnClientClick="return confirm('Are you sure you want to delete this store?');"
                                ToolTip="Delete">
                                🗑
                            </asp:LinkButton>
                        </div>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

</asp:Content>