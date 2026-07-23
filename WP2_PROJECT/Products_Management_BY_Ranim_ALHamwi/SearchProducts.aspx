<%@ Page Title="" Language="C#" MasterPageFile="~/Products_Management_BY_Ranim_ALHamwi/ProductsHome.Master" AutoEventWireup="true" CodeBehind="SearchProducts.aspx.cs" Inherits="WP2_PROJECT.Products_Management_BY_Ranim_ALHamwi.SearchProducts" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .form-container {
            max-width: 1200px;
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
        
        .form-group {
            margin-bottom: 15px;
        }
        
        .form-label {
            font-size: 12px;
            font-weight: bold;
            color: #333;
            margin-bottom: 5px;
            display: block;
        }
        
        .form-input {
            width: 100%;
            padding: 8px 12px;
            border: 1px solid #ddd;
            border-radius: 4px;
            font-size: 13px;
            background: #fafafa;
        }
        
        .form-input:focus {
            outline: none;
            border-color: #007bff;
            background: white;
        }
        
        .search-grid {
            display: grid;
            grid-template-columns: 1fr 1fr 1fr;
            gap: 15px;
            margin-bottom: 20px;
        }
        
        .search-button {
            background: #007bff;
            color: white;
            border: none;
            padding: 8px 20px;
            border-radius: 4px;
            cursor: pointer;
            font-size: 13px;
            margin-top: 10px;
        }
        
        .cancel-button {
            background: #6c757d;
            color: white;
            border: none;
            padding: 8px 20px;
            border-radius: 4px;
            cursor: pointer;
            font-size: 13px;
            margin-top: 10px;
            margin-left: 10px;
        }
        
        .gridview-table {
            width: 100%;
            border-collapse: collapse;
            font-size: 11px;
            margin-top: 20px;
        }
        
        .gridview-table th {
            text-align: left;
            padding: 10px;
            background: #f5f5f5;
            font-weight: bold;
            color: #333;
            border-bottom: 1px solid #ddd;
            font-size: 11px;
        }
        
        .gridview-table td {
            padding: 10px;
            border-bottom: 1px solid #eee;
            font-size: 11px;
        }
        
        .product-image {
            width: 60px;
            height: 60px;
            object-fit: cover;
            border-radius: 4px;
        }
        
        .action-button {
            color: white;
            padding: 4px 12px;
            border-radius: 3px;
            font-size: 11px;
            text-decoration: none;
            margin-right: 5px;
            display: inline-block;
            border: none;
            cursor: pointer;
        }
        
        .edit-btn { background: #28a745; }
        .delete-btn { background: #dc3545; }
        .details-btn { background: #17a2b8; }
        .warehouse-btn { background: #ffc107; color: #212529; }
        
        .message {
            font-size: 12px;
            margin-top: 15px;
            padding: 8px 12px;
            border-radius: 4px;
            font-weight: bold;
        }
        
        .message-success {
            background: #d4edda;
            color: #155724;
            border: 1px solid #c3e6cb;
        }
        
        .message-danger {
            background: #f8d7da;
            color: #721c24;
            border: 1px solid #f5c6cb;
        }
        
        .message-warning {
            background: #fff3cd;
            color: #856404;
            border: 1px solid #ffeaa7;
        }
        
        .search-buttons-container {
            display: flex;
align-items: flex-end;
            gap: 10px;
        }
        
      
        .validator-error {
            color: #dc3545;
            font-size: 11px;
            margin-top: 3px;
            display: block;
        }
        
        .input-error {
            border-color: #dc3545 !important;
            background-color: #f8d7da !important;
        }
    </style>

    <div class="form-container">

        <!-- Header -->
        <div style="text-align: center; margin-bottom: 30px;">
            <div style="font-size: 14px; color: #666; margin-bottom: 5px;">Search Products</div>
            <div style="font-size: 18px; font-weight: bold; color: #333;">Find Products in Your Store</div>
        </div>

        <!-- Search Criteria Section -->
        <div class="section-title">Search Criteria</div>

        <!-- Message -->
        <asp:Label ID="lblMessage" runat="server" CssClass="message" Visible="false" />

        <div class="search-grid">
            <div class="form-group">
                <label class="form-label">Product Name</label>
                <asp:TextBox ID="txtName" runat="server" CssClass="form-input" 
                    placeholder="Enter product name" />
            </div>

            <div class="form-group">
                <label class="form-label">Price From</label>
                <asp:TextBox ID="txtPriceFrom" runat="server" CssClass="form-input" 
                    placeholder="0.00" TextMode="Number" step="0.01" />
                <asp:CompareValidator ID="cvPriceFrom" runat="server" 
                    ControlToValidate="txtPriceFrom"
                    Operator="GreaterThanEqual"
                    ValueToCompare="0"
                    Type="Double"
                    ErrorMessage="Price must be ≥ 0"
                    Display="Dynamic"
                    CssClass="validator-error" />
                <asp:RegularExpressionValidator ID="revPriceFrom" runat="server"
                    ControlToValidate="txtPriceFrom"
                    ValidationExpression="^\d+(\.\d{1,2})?$"
                    ErrorMessage="Invalid price format"
                    Display="Dynamic"
                    CssClass="validator-error" />
            </div>

            <div class="form-group">
                <label class="form-label">Price To</label>
                <asp:TextBox ID="txtPriceTo" runat="server" CssClass="form-input" 
                    placeholder="0.00" TextMode="Number" step="0.01" />
                <asp:CompareValidator ID="cvPriceTo" runat="server" 
                    ControlToValidate="txtPriceTo"
                    Operator="GreaterThanEqual"
                    ValueToCompare="0"
                    Type="Double"
                    ErrorMessage="Price must be ≥ 0"
                    Display="Dynamic"
                    CssClass="validator-error" />
                <asp:RegularExpressionValidator ID="revPriceTo" runat="server"
                    ControlToValidate="txtPriceTo"
                    ValidationExpression="^\d+(\.\d{1,2})?$"
                    ErrorMessage="Invalid price format"
                    Display="Dynamic"
                    CssClass="validator-error" />
                <asp:CompareValidator ID="cvPriceCompare" runat="server"
                    ControlToValidate="txtPriceTo"
                    ControlToCompare="txtPriceFrom"
                    Operator="GreaterThanEqual"
                    Type="Double"
                    ErrorMessage="Price To must be ≥ Price From"
                    Display="Dynamic"
                    CssClass="validator-error" />
            </div>
<div class="form-group">
                <label class="form-label">Quantity From</label>
                <asp:TextBox ID="txtQtyFrom" runat="server" CssClass="form-input" 
                    placeholder="0" TextMode="Number" />
                <asp:CompareValidator ID="cvQtyFrom" runat="server" 
                    ControlToValidate="txtQtyFrom"
                    Operator="GreaterThanEqual"
                    ValueToCompare="0"
                    Type="Integer"
                    ErrorMessage="Quantity must be ≥ 0"
                    Display="Dynamic"
                    CssClass="validator-error" />
                <asp:RegularExpressionValidator ID="revQtyFrom" runat="server"
                    ControlToValidate="txtQtyFrom"
                    ValidationExpression="^\d+$"
                    ErrorMessage="Invalid quantity"
                    Display="Dynamic"
                    CssClass="validator-error" />
            </div>

            <div class="form-group">
                <label class="form-label">Quantity To</label>
                <asp:TextBox ID="txtQtyTo" runat="server" CssClass="form-input" 
                    placeholder="0" TextMode="Number" />
                <asp:CompareValidator ID="cvQtyTo" runat="server" 
                    ControlToValidate="txtQtyTo"
                    Operator="GreaterThanEqual"
                    ValueToCompare="0"
                    Type="Integer"
                    ErrorMessage="Quantity must be ≥ 0"
                    Display="Dynamic"
                    CssClass="validator-error" />
                <asp:RegularExpressionValidator ID="revQtyTo" runat="server"
                    ControlToValidate="txtQtyTo"
                    ValidationExpression="^\d+$"
                    ErrorMessage="Invalid quantity"
                    Display="Dynamic"
                    CssClass="validator-error" />
                <asp:CompareValidator ID="cvQtyCompare" runat="server"
                    ControlToValidate="txtQtyTo"
                    ControlToCompare="txtQtyFrom"
                    Operator="GreaterThanEqual"
                    Type="Integer"
                    ErrorMessage="Quantity To must be ≥ Quantity From"
                    Display="Dynamic"
                    CssClass="validator-error" />
            </div>

            <div class="form-group search-buttons-container">
                <asp:Button ID="btnSearch" runat="server" Text="Search Products"
                    CssClass="search-button" OnClick="btnSearch_Click" />
                <asp:Button ID="btnCancel" runat="server" Text="Cancel"
                    CssClass="cancel-button" OnClick="btnCancel_Click" 
                    CausesValidation="false" />
            </div>
        </div>

        <!-- Results Section -->
        <div class="section-title">Search Results</div>

        <asp:GridView ID="GridView1" runat="server" 
            CssClass="gridview-table"
            AutoGenerateColumns="False" 
            DataKeyNames="product_id" 
            OnRowEditing="GridView1_RowEditing"
            ShowHeader="True"
            GridLines="None">
<Columns>
                <asp:BoundField DataField="product_id" HeaderText="ID" />
                <asp:BoundField DataField="product_name" HeaderText="Name" />
                <asp:BoundField DataField="price" HeaderText="Price" DataFormatString="{0:C}" />
                <asp:BoundField DataField="quantity" HeaderText="Quantity" />
                <asp:BoundField DataField="description" HeaderText="Description" />
                <asp:TemplateField HeaderText="Photo">
                    <ItemTemplate>
                        <img src='<%# GetImageUrl(Eval("upload_file")) %>' 
                             class="product-image" 
                             onerror="this.src='Images/default-product.png'" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkEdit" runat="server" CommandName="Edit" 
                            CssClass="action-button edit-btn">Edit</asp:LinkButton>
                        <a href='DetailsProduct.aspx?id=<%# Eval("product_id") %>' 
                           class="action-button details-btn">Details</a>
                        <asp:Button ID="btnDelete" runat="server" Text="Delete"
                            CssClass="action-button delete-btn"
                            CommandArgument='<%# Eval("product_id") %>'
                            OnClientClick="return confirm('Are you sure you want to delete this product?');"
                            OnClick="btnDelete_Click" />
                        <a href='ManageProductStores.aspx?id=<%# Eval("product_id") %>' 
                           class="action-button warehouse-btn">Warehouses</a>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>

        </asp:GridView>

    </div>

   
    <script type="text/javascript">

        function highlightInvalidFields() {

            setTimeout(function () {

                var errorSpans = document.querySelectorAll('.validator-error');
                errorSpans.forEach(function (span) {
                    if (span.style.display !== 'none' && span.offsetParent !== null) {

                        var inputId = span.getAttribute('controltovalidate');
                        if (inputId) {
                            var input = document.getElementById(inputId);
                            if (input) {
                                input.classList.add('input-error');
                            }
                        }
                    }
                });
            }, 100);
        }


        document.addEventListener('DOMContentLoaded', highlightInvalidFields);
        document.addEventListener('input', function (e) {
            if (e.target.classList.contains('input-error')) {
                e.target.classList.remove('input-error');
            }
        });


        document.getElementById('<%= btnSearch.ClientID %>').addEventListener('click', function(e) {
            var isValid = true;
            
           
            var priceFrom = document.getElementById('<%= txtPriceFrom.ClientID %>');
            var priceTo = document.getElementById('<%= txtPriceTo.ClientID %>');
            var qtyFrom = document.getElementById('<%= txtQtyFrom.ClientID %>');
            var qtyTo = document.getElementById('<%= txtQtyTo.ClientID %>');

            if (priceFrom.value && parseFloat(priceFrom.value) < 0) {
                priceFrom.classList.add('input-error');
                isValid = false;
            }

            if (priceTo.value && parseFloat(priceTo.value) < 0) {
                priceTo.classList.add('input-error');
                isValid = false;
            }

            if (qtyFrom.value && parseInt(qtyFrom.value) < 0) {
                qtyFrom.classList.add('input-error');
                isValid = false;
            }

            if (qtyTo.value && parseInt(qtyTo.value) < 0) {
                qtyTo.classList.add('input-error');
                isValid = false;
            }


            if (priceFrom.value && priceTo.value && parseFloat(priceTo.value) < parseFloat(priceFrom.value)) {
                priceFrom.classList.add('input-error');
                priceTo.classList.add('input-error');
                alert('Price To must be greater than or equal to Price From');
                isValid = false;
            }

            if (qtyFrom.value && qtyTo.value && parseInt(qtyTo.value) < parseInt(qtyFrom.value)) {
                qtyFrom.classList.add('input-error');
                qtyTo.classList.add('input-error');
                alert('Quantity To must be greater than or equal to Quantity From');
                isValid = false;
            }

            if (!isValid) {
                e.preventDefault();
                return false;
            }

            return true;
        });
    </script>

</asp:Content>