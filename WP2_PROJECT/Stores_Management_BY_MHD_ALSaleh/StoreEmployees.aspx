<%@ Page Title="" Language="C#" MasterPageFile="~/Stores_Management_BY_MHD_ALSaleh/Site.Master" AutoEventWireup="true" CodeBehind="StoreEmployees.aspx.cs" Inherits="WP2_PROJECT.Stores_Management_BY_MHD_ALSaleh.StoreEmployees" %>

<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Store Employees - Store Management System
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
        <h1>👥 Store Employees</h1>
        <p>Manage employees for store</p>
    </div>

    <div class="info-box">
        <strong>Store:</strong> <asp:Label ID="lblStoreName" runat="server"></asp:Label>
        <br />
        <strong>Manager:</strong> <asp:Label ID="lblManagerName" runat="server"></asp:Label>
    </div>

    <div style="margin-bottom: 20px;">
        <asp:Label ID="lblMessage" runat="server" style="font-size: 1.1em; font-weight: 600;"></asp:Label>
    </div>

    <!-- Assign Employee Panel -->
    <div class="form-container" style="margin-bottom: 30px;">
        <h2 class="section-title">➕ Assign Employee to Store</h2>
        
        <div class="form-grid">
            <div class="form-group">
                <label>Select Employee</label>
                <asp:DropDownList ID="ddlEmployees" runat="server" CssClass="form-control">
                    <asp:ListItem Text="-- Select Employee --" Value="" />
                </asp:DropDownList>
                <small class="form-text">Only unassigned employees are shown</small>
            </div>
        </div>
        
        <div class="button-group" style="margin-top: 20px;">
            <asp:Button ID="btnAssign" runat="server" 
                Text="➕ Assign Employee" 
                CssClass="btn btn-primary" 
                OnClick="btnAssign_Click" />
            
            <asp:Button ID="btnBack" runat="server" 
                Text="← Back to Store Details" 
                CssClass="btn btn-secondary" 
                OnClick="btnBack_Click" 
                CausesValidation="false" />
        </div>
    </div>

    <!-- Current Employees Grid -->
    <div class="table-container">
        <h2 class="section-title">Current Employees in Store</h2>
        
        <asp:GridView ID="gvEmployees" runat="server" 
            AutoGenerateColumns="False"
            DataKeyNames="personal_id"
            CssClass="data-table"
            OnRowCommand="gvEmployees_RowCommand"
            EmptyDataText="No employees assigned to this store">
            
            <Columns>
                <asp:BoundField DataField="personal_id" HeaderText="ID" />
                <asp:BoundField DataField="full_name" HeaderText="Full Name" />
                <asp:BoundField DataField="phone" HeaderText="Phone" />
                <asp:BoundField DataField="email" HeaderText="Email" />
                <asp:BoundField DataField="role_name" HeaderText="Role" />
                
                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnRemove" runat="server" 
                            CssClass="btn-action btn-delete"
                            CommandName="RemoveEmployee"
                            CommandArgument='<%# Eval("personal_id") %>'
                            OnClientClick='<%# "return confirm(\"Remove " + Eval("full_name") + " from this store?\");" %>'
                            ToolTip="Remove from store">
                            🗑 Remove
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

</asp:Content>
