<%@ Page Title="" Language="C#" MasterPageFile="~/Stores_Management_BY_MHD_ALSaleh/Site.Master" AutoEventWireup="true" CodeBehind="StoreProducts.aspx.cs" Inherits="WP2_PROJECT.Stores_Management_BY_MHD_ALSaleh.StoreProducts" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Store Products - Store Management System
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    
    <style>
        .info-box {
            background: #e3f2fd;
            padding: 15px;
            border-radius: 8px;
            margin-bottom: 20px;
            border-left: 4px solid #2196f3;
        }
        
        .info-box strong {
            color: #1976d2;
            font-size: 1.1em;
        }
    </style>
    
    <div class="page-header">
        <h1>📦 Store Products</h1>
        <p>Manage products displayed in store</p>
    </div>

    <div class="info-box">
        <strong>Store:</strong> <asp:Label ID="lblStoreName" runat="server"></asp:Label>
        <br />
        <strong>Manager:</strong> <asp:Label ID="lblManagerName" runat="server"></asp:Label>
    </div>

    <div style="margin-bottom: 20px;">
        <asp:Label ID="lblMessage" runat="server" style="font-size: 1.1em; font-weight: 600;"></asp:Label>
    </div>

    <!-- Add Product Panel -->
    <div class="form-container" style="margin-bottom: 30px;">
        <h2 class="section-title">➕ Add Product to Store</h2>
        
        <div class="form-grid">
            <div class="form-group">
                <label>Select Product</label>
                <asp:DropDownList ID="ddlProducts" runat="server" CssClass="form-control">
                    <asp:ListItem Text="-- Select Product --" Value="" />
                </asp:DropDownList>
                <small class="form-text">Only products not linked to this store are shown</small>
            </div>
        </div>
        
        <div class="button-group" style="margin-top: 20px;">
            <asp:Button ID="btnAddProduct" runat="server" 
                Text="➕ Add Product" 
                CssClass="btn btn-primary" 
                OnClick="btnAddProduct_Click" />
            
            <asp:Button ID="btnBack" runat="server" 
                Text="← Back to Store Details" 
                CssClass="btn btn-secondary" 
                OnClick="btnBack_Click" 
                CausesValidation="false" />
        </div>
    </div>

    <!-- Current Products Grid -->
    <div class="table-container">
        <h2 class="section-title">Products Displayed in Store</h2>
        
        <asp:GridView ID="gvProducts" runat="server" 
            AutoGenerateColumns="False"
            DataKeyNames="product_id"
            CssClass="data-table"
            OnRowCommand="gvProducts_RowCommand"
            EmptyDataText="No products linked to this store">
            
            <Columns>
                <asp:BoundField DataField="product_id" HeaderText="ID" />
                <asp:BoundField DataField="product_name" HeaderText="Product Name" />
                <asp:BoundField DataField="price" HeaderText="Price" DataFormatString="${0:N2}" />
                <asp:BoundField DataField="description" HeaderText="Description" />
                
                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnRemove" runat="server" 
                            CssClass="btn-action btn-delete"
                            CommandName="RemoveProduct"
                            CommandArgument='<%# Eval("product_id") %>'
                            OnClientClick='<%# "return confirm(\"Remove " + Eval("product_name") + " from this store?\");" %>'
                            ToolTip="Remove from store">
                            🗑 Remove
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

</asp:Content>
