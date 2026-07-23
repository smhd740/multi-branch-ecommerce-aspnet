<%@ Page Title="" Language="C#" MasterPageFile="~/Stores_Management_BY_MHD_ALSaleh/Site.Master" AutoEventWireup="true" CodeBehind="StoreDetails.aspx.cs" Inherits="WP2_PROJECT.Stores_Management_BY_MHD_ALSaleh.StoreDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Store Details - Store Management System
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    
    <style>
        .detail-card {
            background: white;
            padding: 30px;
            border-radius: 15px;
            box-shadow: 0 5px 20px rgba(0, 0, 0, 0.05);
            margin-bottom: 25px;
        }
        
        .detail-grid {
            display: grid;
            grid-template-columns: repeat(2, 1fr);
            gap: 20px;
            margin-top: 20px;
        }
        
        .detail-item {
            padding: 15px;
            background: #f7fafc;
            border-radius: 10px;
            border-left: 4px solid #667eea;
        }
        
        .detail-label {
            font-weight: 600;
            color: #4a5568;
            font-size: 0.9em;
            margin-bottom: 5px;
        }
        
        .detail-value {
            color: #2d3748;
            font-size: 1.1em;
        }
        
        .info-table {
            width: 100%;
            margin-top: 15px;
            border-collapse: collapse;
        }
        
        .info-table td {
            padding: 12px;
            border-bottom: 1px solid #e2e8f0;
        }
        
        .info-table td:first-child {
            font-weight: 600;
            color: #4a5568;
            width: 200px;
        }
        
        @media (max-width: 768px) {
            .detail-grid {
                grid-template-columns: 1fr;
            }
        }
    </style>
    
    <div class="page-header">
        <h1>👁 Store Details</h1>
        <p>Complete information about the store</p>
    </div>

    <div id="alertError" class="alert alert-error" runat="server" visible="false">
        ✗ <asp:Label ID="lblErrorMsg" runat="server"></asp:Label>
    </div>

    <div class="detail-card">
        <h2 class="section-title">Basic Information</h2>
        
        <div class="detail-grid">
            <div class="detail-item">
                <div class="detail-label">Store ID</div>
                <div class="detail-value">
                    <asp:Label ID="lblStoreId" runat="server"></asp:Label>
                </div>
            </div>
            
            <div class="detail-item">
                <div class="detail-label">Store Name</div>
                <div class="detail-value">
                    <asp:Label ID="lblStoreName" runat="server"></asp:Label>
                </div>
            </div>
            
            <div class="detail-item">
                <div class="detail-label">City</div>
                <div class="detail-value">
                    <asp:Label ID="lblCity" runat="server"></asp:Label>
                </div>
            </div>
            
            <div class="detail-item">
                <div class="detail-label">Phone Number</div>
                <div class="detail-value">
                    <asp:Label ID="lblPhone" runat="server"></asp:Label>
                </div>
            </div>
            
            <div class="detail-item" style="grid-column: 1 / -1;">
                <div class="detail-label">Address</div>
                <div class="detail-value">
                    <asp:Label ID="lblAddress" runat="server"></asp:Label>
                </div>
            </div>
            
            <div class="detail-item" id="divBrochure" runat="server" visible="false" style="grid-column: 1 / -1;">
                <div class="detail-label">Brochure</div>
                <div class="detail-value">
                    <asp:LinkButton ID="btnDownloadBrochure" runat="server" 
                        CssClass="btn btn-secondary" 
                        style="padding: 10px 25px; display: inline-block;"
                        OnClick="btnDownloadBrochure_Click">
                        📥 Download Brochure
                    </asp:LinkButton>
                </div>
            </div>
        </div>
    </div>

    <div class="detail-card" id="divManager" runat="server" visible="false">
        <h2 class="section-title">Manager Information</h2>
        
        <table class="info-table">
            <tr>
                <td>Manager Name</td>
                <td><asp:Label ID="lblManagerName" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td>Phone Number</td>
                <td><asp:Label ID="lblManagerPhone" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td>Email</td>
                <td><asp:Label ID="lblManagerEmail" runat="server"></asp:Label></td>
            </tr>
        </table>
    </div>

    <div class="detail-card">
        <h2 class="section-title">Store Employees</h2>
        
        <asp:GridView ID="gvEmployees" runat="server" 
            AutoGenerateColumns="False"
            CssClass="data-table"
            EmptyDataText="No employees assigned to this store">
            
            <Columns>
                <asp:BoundField DataField="employee_id" HeaderText="ID" />
                <asp:BoundField DataField="full_name" HeaderText="Full Name" />
                <asp:BoundField DataField="phone" HeaderText="Phone" />
                <asp:BoundField DataField="email" HeaderText="Email" />
            </Columns>
        </asp:GridView>
    </div>

    <div class="detail-card">
        <h2 class="section-title">Linked Warehouses</h2>
        
        <asp:GridView ID="gvWarehouses" runat="server" 
            AutoGenerateColumns="False"
            CssClass="data-table"
            EmptyDataText="No warehouses linked to this store">
            
            <Columns>
                <asp:BoundField DataField="warehouse_id" HeaderText="ID" />
                <asp:BoundField DataField="warehouse_name" HeaderText="Warehouse Name" />
                <asp:BoundField DataField="city" HeaderText="City" />
                <asp:BoundField DataField="address" HeaderText="Address" />
            </Columns>
        </asp:GridView>
    </div>

    <div class="detail-card">
        <h2 class="section-title">Products Displayed in Store</h2>
        
        <asp:GridView ID="gvProducts" runat="server" 
    AutoGenerateColumns="False"
    CssClass="data-table"
    DataKeyNames="product_id"
    EmptyDataText="No products displayed in this store"
    OnRowCommand="gvProducts_RowCommand">
    
    <Columns>
        <asp:BoundField DataField="product_id" HeaderText="ID" />
        <asp:BoundField DataField="product_name" HeaderText="Product Name" />
        <asp:BoundField DataField="price" HeaderText="Price" DataFormatString="${0:N2}" />
        <asp:BoundField DataField="description" HeaderText="Description" />
        
        <asp:TemplateField HeaderText="Actions">
            <ItemTemplate>
                <div class="action-buttons">
                    <asp:LinkButton ID="btnViewStores" runat="server" 
                        CssClass="btn-action btn-view"
                        CommandName="ViewStores"
                        CommandArgument='<%# Eval("product_id") %>'
                        ToolTip="View Stores">
                        👁
                    </asp:LinkButton>
                </div>
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>
    </div>

    <div class="button-group">
        <asp:Button ID="btnManageEmployees" runat="server" 
            Text="👥 Manage Employees" 
            CssClass="btn btn-primary"
            OnClick="btnManageEmployees_Click" />
 
            <asp:Button ID="btnManageProducts" runat="server" 
             Text="📦 Manage Products" 
             CssClass="btn btn-primary"
             OnClick="btnManageProducts_Click" />
        
            <asp:Button ID="btnBack" runat="server" 
                Text="← Back to Store Management" 
                CssClass="btn btn-primary"
                OnClick="btnBack_Click" />
    </div>

   

</asp:Content>