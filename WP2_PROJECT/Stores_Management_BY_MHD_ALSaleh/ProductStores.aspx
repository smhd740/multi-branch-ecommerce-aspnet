<%@ Page Title="" Language="C#" MasterPageFile="~/Stores_Management_BY_MHD_ALSaleh/Site.Master" AutoEventWireup="true" CodeBehind="ProductStores.aspx.cs" Inherits="WP2_PROJECT.Stores_Management_BY_MHD_ALSaleh.ProductStores" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Product Stores - Store Management System
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    
    <div class="page-header">
        <h1>🏪 Stores Displaying This Product</h1>
        <p>List of all stores that have this product</p>
    </div>

    <div id="alertError" class="alert alert-error" runat="server" visible="false">
        ✗ <asp:Label ID="lblErrorMsg" runat="server"></asp:Label>
    </div>

    <div class="form-container">
        <div class="detail-card" style="background: white; padding: 20px; border-radius: 15px; box-shadow: 0 5px 20px rgba(0, 0, 0, 0.05); margin-bottom: 25px;">
            <h2 class="section-title">Product Information</h2>
            
            <div style="display: grid; grid-template-columns: repeat(2, 1fr); gap: 15px; margin-top: 15px;">
                <div style="padding: 12px; background: #f7fafc; border-radius: 8px; border-left: 4px solid #667eea;">
                    <div style="font-weight: 600; color: #4a5568; font-size: 0.9em; margin-bottom: 5px;">Product ID</div>
                    <div style="color: #2d3748; font-size: 1.1em;">
                        <asp:Label ID="lblProductId" runat="server"></asp:Label>
                    </div>
                </div>
                
                <div style="padding: 12px; background: #f7fafc; border-radius: 8px; border-left: 4px solid #667eea;">
                    <div style="font-weight: 600; color: #4a5568; font-size: 0.9em; margin-bottom: 5px;">Product Name</div>
                    <div style="color: #2d3748; font-size: 1.1em;">
                        <asp:Label ID="lblProductName" runat="server"></asp:Label>
                    </div>
                </div>
            </div>
        </div>

        <div class="detail-card" style="background: white; padding: 20px; border-radius: 15px; box-shadow: 0 5px 20px rgba(0, 0, 0, 0.05);">
            <h2 class="section-title">Stores List</h2>
            
            <asp:GridView ID="gvStores" runat="server" 
                AutoGenerateColumns="False"
                CssClass="data-table"
                EmptyDataText="This product is not displayed in any store">
                
                <Columns>
                    <asp:BoundField DataField="store_id" HeaderText="Store ID" />
                    <asp:BoundField DataField="store_name" HeaderText="Store Name" />
                    <asp:BoundField DataField="city" HeaderText="City" />
                    <asp:BoundField DataField="address" HeaderText="Address" />
                    <asp:BoundField DataField="phone" HeaderText="Phone" />
                    <asp:BoundField DataField="manager_name" HeaderText="Manager" />
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <div class="button-group">
        <asp:Button ID="btnBack" runat="server" 
    Text="← Back" 
    CssClass="btn btn-primary"
    OnClientClick="window.history.back(); return false;" />
    </div>
</asp:Content>
