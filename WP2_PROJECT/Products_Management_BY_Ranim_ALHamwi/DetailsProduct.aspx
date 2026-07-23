<%@ Page Title="" Language="C#" MasterPageFile="~/Products_Management_BY_Ranim_ALHamwi/ProductsHome.Master" AutoEventWireup="true" CodeBehind="DetailsProduct.aspx.cs" Inherits="WP2_PROJECT.Products_Management_BY_Ranim_ALHamwi.DetailsProduct" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .details-container {
            max-width: 800px;
            margin: 0 auto;
            padding: 20px;
            font-family: Arial, sans-serif;
            background: white;
        }

        .section-title {
            font-size: 16px;
            font-weight: bold;
            color: #333;
            margin-bottom: 20px;
            padding-bottom: 10px;
            border-bottom: 2px solid #eee;
        }

        .detail-item {
            margin-bottom: 10px;
            font-size: 13px;
        }

        .product-image {
            width: 120px;
            height: 120px;
            object-fit: cover;
            border-radius: 4px;
            margin-top: 10px;
        }

        .back-button {
            display: inline-block;
            margin-top: 20px;
            padding: 8px 20px;
            background: #6c757d;
            color: white;
            text-decoration: none;
            border-radius: 4px;
        }
    </style>

    <div class="details-container">
        <div style="text-align: center; margin-bottom: 20px;">
            <div class="section-title">Product Details</div>
        </div>

        <div id="productDetails">
            <asp:Label ID="lblDetails" runat="server" Text=""></asp:Label>
        </div>

        <a href="SearchProducts.aspx" class="back-button">Back to Search</a>
    </div>

</asp:Content>
