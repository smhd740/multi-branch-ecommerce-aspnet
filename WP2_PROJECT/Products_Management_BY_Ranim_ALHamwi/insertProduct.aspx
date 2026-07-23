<%@ Page Title="" Language="C#" MasterPageFile="~/Products_Management_BY_Ranim_ALHamwi/ProductsHome.Master" AutoEventWireup="true" CodeBehind="insertProduct.aspx.cs" Inherits="WP2_PROJECT.Products_Management_BY_Ranim_ALHamwi.insertProduct" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .form-container {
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
        
        .form-group {
            margin-bottom: 20px;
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
        
        .quantity-input {
            width: 100px;
            text-align: center;
        }
        
        .description-input {
            width: 100%;
            height: 80px;
            padding: 8px 12px;
            border: 1px solid #ddd;
            border-radius: 4px;
            font-size: 13px;
            background: #fafafa;
            resize: vertical;
            font-family: Arial, sans-serif;
        }
        
        .file-upload {
            border: 1px solid #ddd;
            border-radius: 4px;
            padding: 15px;
            background: #fafafa;
        }
        
        .file-info {
            font-size: 11px;
            color: #666;
            margin-top: 5px;
        }
        
        .divider {
            border: none;
            border-top: 1px solid #ddd;
            margin: 25px 0;
        }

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
        
        .validator-error {
            color: #dc3545;
            font-size: 11px;
            margin-top: 5px;
            display: block;
        }
        
        .input-error {
            border-color: #dc3545 !important;
            background-color: #fff5f5 !important;
        }
    </style>

    <div class="form-container">

        <!-- Header -->
        <div style="text-align: center; margin-bottom: 30px;">
            <div style="font-size: 18px; font-weight: bold; color: #333;">Register New Product</div>
        </div>

        <!-- Product Information Section -->
        <div class="section-title">Product Information</div> <div class="form-group">
            <label class="form-label">Product Name *</label>
            <asp:TextBox ID="txtName" runat="server" CssClass="form-input" 
                placeholder="Enter product name" />
            <asp:RequiredFieldValidator ID="rfvName" runat="server" 
                ControlToValidate="txtName" 
                ErrorMessage="Product name is required"
                CssClass="validator-error"
                Display="Dynamic"
                SetFocusOnError="true">
            </asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="revName" runat="server"
                ControlToValidate="txtName"
                ValidationExpression="^.{3,100}$"
                ErrorMessage="Product name must be 3-100 characters"
                CssClass="validator-error"
                Display="Dynamic">
            </asp:RegularExpressionValidator>
        </div>

        <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 20px; margin-bottom: 20px;">
            <div class="form-group">
                <label class="form-label">Quantity *</label>
                <asp:TextBox ID="txtQuantity" runat="server" CssClass="form-input quantity-input" 
                    Text="0" TextMode="Number" />
                <asp:RequiredFieldValidator ID="rfvQuantity" runat="server" 
                    ControlToValidate="txtQuantity" 
                    ErrorMessage="Quantity is required"
                    CssClass="validator-error"
                    Display="Dynamic"
                    SetFocusOnError="true">
                </asp:RequiredFieldValidator>
                <asp:CompareValidator ID="cvQuantity" runat="server" 
                    ControlToValidate="txtQuantity" 
                    Operator="GreaterThanEqual"
                    ValueToCompare="0"
                    Type="Integer"
                    ErrorMessage="Quantity must be ≥ 0"
                    CssClass="validator-error"
                    Display="Dynamic"
                    SetFocusOnError="true">
                </asp:CompareValidator>
                <asp:RegularExpressionValidator ID="revQuantity" runat="server"
                    ControlToValidate="txtQuantity"
                    ValidationExpression="^\d+$"
                    ErrorMessage="Quantity must be a whole number"
                    CssClass="validator-error"
                    Display="Dynamic">
                </asp:RegularExpressionValidator>
            </div>
            
            <div class="form-group">
                <label class="form-label">Price ($) *</label>
                <asp:TextBox ID="txtPrice" runat="server" CssClass="form-input" 
                    placeholder="0.00" TextMode="Number" step="0.01" />
                <asp:RequiredFieldValidator ID="rfvPrice" runat="server" 
                    ControlToValidate="txtPrice" 
                    ErrorMessage="Price is required"
                    CssClass="validator-error"
                    Display="Dynamic"
                    SetFocusOnError="true">
                </asp:RequiredFieldValidator>
                <asp:CompareValidator ID="cvPrice" runat="server" 
                    ControlToValidate="txtPrice" 
                    Operator="GreaterThanEqual"
                    ValueToCompare="0"
                    Type="Double"
                    ErrorMessage="Price must be ≥ 0"
                    CssClass="validator-error"
                    Display="Dynamic"
                    SetFocusOnError="true">
                </asp:CompareValidator>
                <asp:RegularExpressionValidator ID="revPrice" runat="server"
                    ControlToValidate="txtPrice"
                    ValidationExpression="^\d+(\.\d{1,2})?$"
                    ErrorMessage="Invalid price format (e.g., 10.99)"
                    CssClass="validator-error"
                    Display="Dynamic">
                </asp:RegularExpressionValidator>
            </div>
        </div> <div class="form-group">
            <label class="form-label">Description</label>
            <asp:TextBox ID="txtDesc" runat="server" TextMode="MultiLine" 
                CssClass="description-input" placeholder="Enter product description..." />
            <asp:RegularExpressionValidator ID="revDescription" runat="server"
                ControlToValidate="txtDesc"
                ValidationExpression="^[\s\S]{0,500}$"
                ErrorMessage="Description cannot exceed 500 characters"
                CssClass="validator-error"
                Display="Dynamic">
            </asp:RegularExpressionValidator>
        </div>

        <hr class="divider" />

        <!-- Product Image Section -->
        <div class="section-title">Product Image</div>

        <div class="file-upload">
            <div class="form-group">
                <label class="form-label">Choose File</label>
                <asp:FileUpload ID="filePhoto" runat="server" CssClass="form-input" />
            </div>
            <div class="file-info">
                No file chosen<br />
                Supported formats: JPG, PNG, GIF, WEBP, SVG<br />
                Maximum file size: 5MB
            </div>
        </div>

        <!-- Message -->
        <div class="form-group">
            <asp:Label ID="lblMessage" runat="server" CssClass="message" Visible="false" />
        </div>

        <!-- Validation Summary -->
        <asp:ValidationSummary ID="vsInsertProduct" runat="server" 
            CssClass="message message-danger"
            DisplayMode="BulletList"
            HeaderText="Please correct the following errors:"
            ShowMessageBox="false"
            ShowSummary="true" />

        <!-- Buttons -->
        <div style="display: flex; gap: 10px; justify-content: flex-end; margin-top: 30px;">
            <a href="Dashboard.aspx" class="form-input" style="width: auto; padding: 8px 20px; text-decoration: none; text-align: center; background: #6c757d; color: white; border: none; cursor: pointer;">
                Cancel
            </a>
            <asp:Button ID="btnSave" runat="server" Text="Save Product" 
                CssClass="form-input" 
                OnClick="btnSave_Click" 
                style="width: auto; padding: 8px 20px; background: #007bff; color: white; border: none; cursor: pointer;" />
        </div>

    </div>

    <!-- Script for dynamic validation styling -->
    <script type="text/javascript">
        function addValidationStyles() {
            var inputs = document.querySelectorAll('input[type="text"], input[type="number"], textarea');
            inputs.forEach(function(input) {
                input.addEventListener('blur', function() {
                    var validators = document.querySelectorAll('.validator-error');
                    var hasError = false;
                    
                    validators.forEach(function(validator) {
                        if (validator.style.display !== 'none' && 
                            validator.controltovalidate === input.id) {
                            hasError = true;
                        }
                    });
                    
                    if (hasError) {
                        input.classList.add('input-error');
                    } else {
                        input.classList.remove('input-error');
                    }
                });
            });
        }
        
        document.addEventListener('DOMContentLoaded', addValidationStyles);
    </script>

</asp:Content>
