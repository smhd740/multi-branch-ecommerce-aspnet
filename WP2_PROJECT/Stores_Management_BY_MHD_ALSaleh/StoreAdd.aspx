<%@ Page Title="" Language="C#" MasterPageFile="~/Stores_Management_BY_MHD_ALSaleh/Site.Master" AutoEventWireup="true" CodeBehind="StoreAdd.aspx.cs" Inherits="WP2_PROJECT.Stores_Management_BY_MHD_ALSaleh.StoreAdd" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Add New Store - Store Management System
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    
    <div class="page-header">
        <h1>➕ Add New Store</h1>
        <p>Enter store information with brochure file</p>
    </div>

    <div id="alertSuccess" class="alert alert-success" runat="server" visible="false">
        ✓ <asp:Label ID="lblSuccessMsg" runat="server"></asp:Label>
    </div>
    
    <div id="alertError" class="alert alert-error" runat="server" visible="false">
        ✗ <asp:Label ID="lblErrorMsg" runat="server"></asp:Label>
    </div>

    <div class="form-container">
        <h2 class="section-title">Store Information</h2>
        
        <div class="form-grid">
            <div class="form-group">
                <label>
                    <span class="required">*</span>
                    Store Name
                </label>
                <asp:TextBox ID="txtStoreName" runat="server" CssClass="form-control" placeholder="Enter store name" />
                <asp:RequiredFieldValidator ID="rfvStoreName" runat="server" 
                    ControlToValidate="txtStoreName" 
                    ErrorMessage="Store name is required" 
                    CssClass="validation-message" 
                    Display="Dynamic" />
            </div>

            <div class="form-group">
                <label>City (Optional)</label>
                <asp:DropDownList ID="ddlCity" runat="server" CssClass="form-control">
                    <asp:ListItem Text="-- Select City (Optional) --" Value="" />
                </asp:DropDownList>
            </div>

            <div class="form-group full-width">
                <label>Address (Optional)</label>
                <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" placeholder="Enter detailed address (optional)" />
            </div>

            <div class="form-group">
                <label>Phone Number (Optional)</label>
                <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" placeholder="Example: 0944123456 (optional)" MaxLength="10" />
                <asp:RegularExpressionValidator ID="revPhone" runat="server" 
                    ControlToValidate="txtPhone" 
                    ErrorMessage="Invalid Syrian phone number. Format: 09XXXXXXXX (10 digits starting with 09)" 
                    CssClass="validation-message" 
                    Display="Dynamic" 
                    ValidationExpression="^09[0-9]{8}$" />
                <small style="color: #718096; margin-top: 5px; display: block;">
                    Format: 09XXXXXXXX (10 digits starting with 09) - Optional
                </small>
            </div>

            <div class="form-group">
                <label>Store Manager (Optional)</label>
                <asp:DropDownList ID="ddlManager" runat="server" CssClass="form-control">
                    <asp:ListItem Text="-- Select Manager (Optional) --" Value="" />
                </asp:DropDownList>
            </div>

            <div class="form-group full-width">
                <label>Brochure File (PDF only - Optional)</label>
                <asp:FileUpload ID="fuBrochure" runat="server" CssClass="form-control" />
                <small style="color: #718096; margin-top: 5px; display: block;">
                    Maximum file size: 5 MB | Allowed format: PDF - Optional
                </small>
            </div>
        </div>
        
        <div class="button-group">
            <asp:Button ID="btnSave" runat="server" Text="💾 Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
            <asp:Button ID="btnCancel" runat="server" Text="❌ Cancel" CssClass="btn btn-secondary" CausesValidation="false" OnClick="btnCancel_Click" />
        </div>
    </div>

</asp:Content>
