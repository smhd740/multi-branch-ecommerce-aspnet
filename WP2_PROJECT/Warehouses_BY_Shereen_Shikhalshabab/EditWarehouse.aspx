<%@ Page Title="" Language="C#" MasterPageFile="~/Warehouses_BY_Shereen_Shikhalshabab/HR.Master" AutoEventWireup="true" CodeBehind="EditWarehouse.aspx.cs" Inherits="WP2_PROJECT.Warehouses_BY_Shereen_Shikhalshabab.EditWarehouse" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Edit Warehouse - HR Management System
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<style>
.page-header { text-align: center; margin-bottom: 40px; }
.page-header h1 { font-size: 36px; margin-bottom: 5px; color: #343a40; }
.page-header p { font-size: 16px; color: #6c757d; }
.form-container { max-width: 800px; margin: 0 auto 40px auto; padding: 30px 35px; background-color: #ffffff; border-radius: 12px; box-shadow: 0 6px 20px rgba(0,0,0,0.1); }
.form-grid { display:flex; flex-wrap:wrap; gap:20px; }
.form-group { flex:1 1 250px; display:flex; flex-direction:column; }
.form-group label { font-weight:bold; margin-bottom:5px; color:#495057; }
.form-control { padding:12px 15px; font-size:15px; border:1px solid #ced4da; border-radius:8px; transition: all 0.3s; }
.form-control:focus { border-color:#007bff; box-shadow:0 0 8px rgba(0,123,255,0.3); outline:none; }
.button-group { margin-top:25px; display:flex; justify-content:center; gap:15px; }
.btn { padding:10px 24px; font-size:16px; border-radius:8px; cursor:pointer; border:none; }
.btn-primary { background-color:#007bff; color:white; }
.btn-primary:hover { background-color:#0056b3; transform:translateY(-2px); }
.btn-secondary { background-color:#6c757d; color:white; }
.btn-secondary:hover { background-color:#5a6268; transform:translateY(-2px); }
.alert { padding:12px 18px; margin-bottom:20px; border-radius:8px; font-weight:bold; text-align:center; }
.alert-success { background-color:#d4edda; color:#155724; }
.alert-error { background-color:#f8d7da; color:#721c24; }
.validation-message { color:#dc3545; font-size:13px; margin-top:4px; }
.required { color:red; }
</style>

<div class="page-header">
    <h1>Edit Warehouse</h1>
    <p>Update warehouse information</p>
</div>

<div class="form-container">

    <div id="alertSuccess" class="alert alert-success" runat="server" visible="false"></div>
    <div id="alertError" class="alert alert-error" runat="server" visible="false"></div>

    <h2 class="section-title">Warehouse Information</h2>
    <div class="form-grid">

        <!-- Warehouse Name -->
        <div class="form-group">
            <label><span class="required">*</span> Warehouse Name</label>
            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" ErrorMessage="Warehouse Name is required" CssClass="validation-message" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtName" ErrorMessage="Name must contain only letters" CssClass="validation-message" ValidationExpression="^[A-Za-zء-ي\s]+$" />
        </div>

        <!-- City -->
        <div class="form-group">
            <label><span class="required">*</span> Province / City</label>
            <asp:DropDownList ID="ddlCity" runat="server" CssClass="form-control">
                <asp:ListItem Text="-- Select City --" Value="" />
                <asp:ListItem Text="Damascus" Value="Damascus" />
                <asp:ListItem Text="Aleppo" Value="Aleppo" />
                <asp:ListItem Text="Homs" Value="Homs" />
                <asp:ListItem Text="Hama" Value="Hama" />
                <asp:ListItem Text="Latakia" Value="Latakia" />
                <asp:ListItem Text="Tartous" Value="Tartous" />
                <asp:ListItem Text="Deir ez-Zor" Value="Deir ez-Zor" />
                <asp:ListItem Text="Raqqa" Value="Raqqa" />
                <asp:ListItem Text="Idlib" Value="Idlib" />
                <asp:ListItem Text="Daraa" Value="Daraa" />
                <asp:ListItem Text="Al-Hasakah" Value="Al-Hasakah" />
                <asp:ListItem Text="Quneitra" Value="Quneitra" />
                <asp:ListItem Text="As-Suwayda" Value="As-Suwayda" />
            </asp:DropDownList>
            <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlCity" InitialValue="" ErrorMessage="City is required" CssClass="validation-message" />
        </div>

        <!-- Address -->
        <div class="form-group">
            <label>Address</label>
            <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" />
        </div>

        <!-- Phone -->
        <div class="form-group">
            <label>Phone</label>
            <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" />
        </div>

        <!-- Manager ID -->
        <div class="form-group">
            <label><span class="required">*</span> Manager ID</label>
            <asp:TextBox ID="txtManager" runat="server" CssClass="form-control" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtManager" ErrorMessage="Manager ID is required" CssClass="validation-message" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtManager" ErrorMessage="Manager ID must contain only numbers" CssClass="validation-message" ValidationExpression="^\d+$" />
        </div>

        <!-- File Upload -->
        <div class="form-group">
            <label>Upload File (PDF/Image)</label>
            <asp:FileUpload ID="fuFile" runat="server" CssClass="form-control" />
            <asp:Label ID="lblCurrentFile" runat="server" CssClass="form-control" Style="margin-top:5px; background:#f3f4f6; border-radius:8px; padding:6px; display:block;" />
        </div>

    </div>

    <div class="button-group">
        <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-primary" OnClick="btnUpdate_Click" />
        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-secondary" CausesValidation="false" PostBackUrl="ManageWarehouse.aspx" />
    </div>

</div>

<!-- JavaScript لمنع الكتابة الخاطئة أثناء إدخال البيانات -->
<script>
    // منع أرقام في اسم المستودع
    document.getElementById('<%= txtName.ClientID %>').addEventListener('input', function() {
        this.value = this.value.replace(/[^A-Za-zء-ي\s]/g, '');
    });

    // منع حروف في رقم المدير
    document.getElementById('<%= txtManager.ClientID %>').addEventListener('input', function() {
        this.value = this.value.replace(/[^0-9]/g, '');
    });
</script>

</asp:Content>

