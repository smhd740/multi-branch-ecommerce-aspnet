<%@ Page Title="" Language="C#" MasterPageFile="~/Products_Management_BY_Ranim_ALHamwi/ProductsHome.Master" AutoEventWireup="true" CodeBehind="ManageProductStores.aspx.cs" Inherits="WP2_PROJECT.Products_Management_BY_Ranim_ALHamwi.ManageProductStores" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .container {
            max-width: 1000px;
            margin: 20px auto;
            background: white;
            padding: 0;
            border-radius: 0;
            font-family: Arial, sans-serif;
        }
        
        .page-title {
            font-size: 24px;
            font-weight: bold;
            color: #333;
            margin-bottom: 30px;
            padding-bottom: 10px;
            border-bottom: 2px solid #007bff;
        }
        
        .section-title {
            font-size: 18px;
            font-weight: bold;
            color: #2c3e50;
            margin: 25px 0 15px 0;
            padding-left: 10px;
            border-left: 4px solid #007bff;
        }
        
        .section-subtitle {
            font-size: 14px;
            color: #7f8c8d;
            margin-bottom: 20px;
            padding-left: 14px;
        }
        
       
        .data-table {
            width: 100%;
            border-collapse: collapse;
            margin-bottom: 30px;
            box-shadow: 0 0 5px rgba(0,0,0,0.1);
        }
        
        .data-table th {
            background-color: #f8f9fa;
            border: 1px solid #dee2e6;
            padding: 12px 15px;
            text-align: left;
            font-weight: bold;
            color: #495057;
            font-size: 14px;
        }
        
        .data-table td {
            border: 1px solid #dee2e6;
            padding: 12px 15px;
            font-size: 14px;
            color: #333;
        }
        
        .data-table tr:nth-child(even) {
            background-color: #f8f9fa;
        }
        
        .data-table tr:hover {
            background-color: #e9ecef;
        }
        
      
        .back-button {
            display: inline-block;
            margin-top: 30px;
            padding: 10px 20px;
            background-color: #6c757d;
            color: white;
            text-decoration: none;
            border-radius: 4px;
            font-size: 14px;
            transition: background-color 0.3s;
        }
        
        .back-button:hover {
            background-color: #5a6268;
            color: white;
            text-decoration: none;
        }
        
        .back-button i {
            margin-right: 8px;
        }
        
      
        .alert-message {
            padding: 15px;
            margin: 15px 0;
            border-radius: 4px;
            font-size: 14px;
        }
        
        .alert-warning {
            background-color: #fff3cd;
            border: 1px solid #ffeaa7;
            color: #856404;
        }
        
        .alert-info {
            background-color: #d1ecf1;
            border: 1px solid #bee5eb;
            color: #0c5460;
        }
        
       
        .product-info {
            background: #f8f9fa;
            padding: 20px;
            border-radius: 6px;
            margin-bottom: 25px;
            border-left: 4px solid #007bff;
        }
        
        .product-name {
            font-size: 20px;
            font-weight: bold;
            color: #2c3e50;
            margin-bottom: 5px;
        }
        
        .product-details {
            font-size: 14px;
            color: #666;
        }
    </style><div class="container">
      
        <div class="page-title">📦 Product Availability</div>
        
   
        <div class="product-info">
            <div class="product-name">
                <asp:Label ID="lblProductName" runat="server"></asp:Label>
            </div>
            <div class="product-details">
                <asp:Label ID="lblProductDetails" runat="server"></asp:Label>
            </div>
        </div>
        
      
        <div class="section-title">🏭 Warehouses with this Product</div>
        <div class="section-subtitle">Warehouses that currently store this product.</div>
        
        <asp:GridView ID="GridViewWarehouses" runat="server" 
            CssClass="data-table" 
            AutoGenerateColumns="False"
            EmptyDataText="No warehouses store this product."
            ShowHeaderWhenEmpty="true">
            <Columns>
                <asp:BoundField DataField="waterhouse_name" HeaderText="Warehouse Name" />
                <asp:BoundField DataField="city" HeaderText="City" />
                <asp:BoundField DataField="address" HeaderText="Address" />
                <asp:BoundField DataField="quantity" HeaderText="Quantity" 
                    DataFormatString="{0:N0}" ItemStyle-HorizontalAlign="Right" />
            </Columns>
        </asp:GridView>
        

        <div class="section-title">🏪 Stores with this Product</div>
        <div class="section-subtitle">Stores that currently have this product in stock.</div>
        
        <asp:GridView ID="GridViewStores" runat="server" 
            CssClass="data-table" 
            AutoGenerateColumns="False"
            EmptyDataText="No stores have this product in stock."
            ShowHeaderWhenEmpty="true">
            <Columns>
                <asp:BoundField DataField="store_name" HeaderText="Store Name" />
                <asp:BoundField DataField="city" HeaderText="City" />
                <asp:BoundField DataField="address" HeaderText="Address" />
                <asp:BoundField DataField="quantity" HeaderText="Quantity" 
                    DataFormatString="{0:N0}" ItemStyle-HorizontalAlign="Right" />
            </Columns>
        </asp:GridView>
        

        <asp:Panel ID="pnlNoData" runat="server" Visible="false" CssClass="alert-message alert-warning">
             This product is not available in any warehouse or store.
        </asp:Panel>
        
     
        <asp:HyperLink ID="lnkBack" runat="server" 
            NavigateUrl="~/Products/SearchProducts.aspx" 
            CssClass="back-button">
            <i class="fas fa-arrow-left"></i> Back to Search
        </asp:HyperLink>
    </div>

</asp:Content>
