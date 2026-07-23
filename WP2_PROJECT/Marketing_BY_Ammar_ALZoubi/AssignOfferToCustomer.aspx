<%@ Page Title="" Language="C#" MasterPageFile="~/Marketing_BY_Ammar_ALZoubi/Site.Master" AutoEventWireup="true" CodeBehind="AssignOfferToCustomer.aspx.cs" Inherits="WP2_PROJECT.Marketing_BY_Ammar_ALZoubi.AssignOfferToCustomer" %>


<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Assign Employee Department
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
<style>
/* ===== PAGE HEADER ===== */
.page-header {
    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    color: white;
    padding: 30px;
    border-radius: 15px;
    margin-bottom: 30px;
    box-shadow: 0 10px 30px rgba(102,126,234,.25);
}

.page-header h1 {
    font-size: 2em;
    font-weight: 700;
}

.page-header p {
    opacity: .9;
}

/* ===== CARD ===== */
.form-container {
    background: #fff;
    border-radius: 15px;
    padding: 35px;
    box-shadow: 0 5px 25px rgba(0,0,0,.08);
    margin-bottom: 30px;
}

/* ===== TITLES ===== */
.section-title {
    font-size: 1.3em;
    font-weight: 700;
    color: #2d3748;
    margin-bottom: 25px;
    border-bottom: 3px solid #667eea;
    display: inline-block;
    padding-bottom: 8px;
}

/* ===== FORM GRID ===== */
.form-grid {
    display: grid;
    grid-template-columns: repeat(3,1fr);
    gap: 25px;
}

.form-group {
    display: flex;
    flex-direction: column;
}

label {
    font-weight: 600;
    margin-bottom: 8px;
    color: #2d3748;
}

.form-control {
    padding: 14px 18px;
    border-radius: 12px;
    border: 2px solid #e2e8f0;
    background: #f7fafc;
    transition: .3s;
}

.form-control:focus {
    outline: none;
    border-color: #667eea;
    background: #fff;
    box-shadow: 0 0 0 4px rgba(102,126,234,.15);
}

/* ===== BUTTONS ===== */
.button-group {
    margin-top: 30px;
}

.btn {
    padding: 14px 40px;
    border-radius: 12px;
    font-weight: 600;
    border: none;
    cursor: pointer;
    transition: .3s;
}

.btn-primary {
    background: linear-gradient(135deg,#667eea 0%,#764ba2 100%);
    color: #fff;
    box-shadow: 0 5px 18px rgba(102,126,234,.35);
}

.btn-primary:hover {
    transform: translateY(-3px);
    box-shadow: 0 10px 30px rgba(102,126,234,.45);
}

/* ===== ALERT ===== */
.alert-success {
    background: #d4edda;
    color: #155724;
    padding: 15px 20px;
    border-radius: 10px;
    margin-top: 20px;
    font-weight: 600;
}

/* ===== TABLE ===== */
.table-container {
    background: #fff;
    padding: 25px;
    border-radius: 15px;
    box-shadow: 0 5px 25px rgba(0,0,0,.08);
}

.section-title-white {
    font-size: 1.5em;
    font-weight: 700;
    color: #2d3748;
    margin-bottom: 20px;
}

.employees-table {
    width: 100%;
    border-collapse: collapse;
}

.employees-table th {
    background: linear-gradient(135deg,#667eea 0%,#764ba2 100%);
    color: #fff;
    padding: 18px;
}

.employees-table td {
    padding: 18px;
    text-align: center;
    border-bottom: 1px solid #edf2f7;
}

.employees-table tr:hover {
    background: #f7fafc;
}

/* ===== RESPONSIVE ===== */
@media(max-width:768px){
    .form-grid{grid-template-columns:1fr;}
}
/* ===== GLOBAL FONT FIX ===== */
body, 
.form-container, 
.table-container,
label, 
select, 
button, 
input {
    font-family: 'Inter', sans-serif;
    font-size: 15px;
}
.form-container,
.table-container {
    font-size: 15.5px;
}
.employees-table th {
    font-size: 15px;
    font-weight: 600;
    letter-spacing: .3px;
}
/* ===== GRID HEADER ROUNDED CORNERS ===== */
.employees-table thead tr:first-child th:first-child {
    border-top-left-radius: 12px;
}

.employees-table thead tr:first-child th:last-child {
    border-top-right-radius: 12px;
}
.employees-table {
    border-radius: 12px;
    overflow: hidden;
}
.btn-offers {
    padding: 8px 16px;
    background: linear-gradient(135deg, #4299e1 0%, #3182ce 100%);
    color: white;
    border-radius: 8px;
    font-size: 0.9em;
    font-weight: 600;
    text-decoration: none;
    display: inline-flex;
    align-items: center;
    gap: 5px;
    transition: all 0.3s ease;
}
/* Search Section Styles */
.search-section {
    background: #fff;
    border-radius: 15px;
    padding: 25px;
    box-shadow: 0 5px 25px rgba(0,0,0,.08);
    margin-bottom: 30px;
}

.search-grid {
    display: grid;
    grid-template-columns: repeat(2, 1fr);
    gap: 20px;
    margin-bottom: 20px;
}

@media(max-width: 768px){
    .search-grid{grid-template-columns: 1fr;}
}

.search-buttons {
    display: flex;
    gap: 15px;
}

.btn-secondary {
    background: #e2e8f0;
    color: #2d3748;
    border: none;
    padding: 12px 25px;
    border-radius: 10px;
    font-weight: 600;
    cursor: pointer;
    transition: all 0.3s ease;
}

.btn-secondary:hover {
    background: #cbd5e0;
    transform: translateY(-2px);
}
.btn-remove-offers {
    padding: 8px 16px;
    background: linear-gradient(135deg, #fc8181 0%, #f56565 100%);
    color: white;
    border-radius: 8px;
    font-size: 0.9em;
    font-weight: 600;
    text-decoration: none;
    display: inline-flex;
    align-items: center;
    gap: 5px;
    transition: all 0.3s ease;
    border: none;
    cursor: pointer;
}

.btn-remove-offers:hover {
    background: linear-gradient(135deg, #f56565 0%, #e53e3e 100%);
    transform: translateY(-2px);
    box-shadow: 0 4px 12px rgba(245, 101, 101, 0.4);
}
</style>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">

<div class="page-header">
    <h1>Assign Employee Department</h1>
    <p>Manage employee department and role assignments</p>
</div>
    <!-- ضع هذا الكود فوق قسم form-container مباشرة -->

<!-- Search Section -->
<div class="search-section">
    <div class="section-title-white">🔍 Search Assignments</div>
    
    <div class="search-grid">
        <div class="form-group">
            <label>Customer Name:</label>
            <asp:TextBox ID="txtSearchCustomer" runat="server" 
                CssClass="form-control" 
                placeholder="Search by customer name..." />
        </div>
        
        <div class="form-group">
            <label>Marketer Name:</label>
            <asp:TextBox ID="txtSearchMarketer" runat="server" 
                CssClass="form-control" 
                placeholder="Search by marketer name..." />
        </div>
    </div>
    
    <div class="search-buttons">
        <asp:Button ID="btnSearch" runat="server" 
            Text="Search"
            CssClass="btn btn-primary"
            OnClick="btnSearch_Click" />
            
        <asp:Button ID="btnClearSearch" runat="server" 
            Text="Clear"
            CssClass="btn btn-secondary"
            OnClick="btnClearSearch_Click" />
    </div>
</div>
<div class="form-container">
    <div class="section-title">Assignment Information</div>

    <div class="form-grid">
        <div class="form-group">
            <label>Customer</label>
            <asp:DropDownList ID="ddlEmployee" runat="server" CssClass="form-control"/>
        </div>

        <div class="form-group">
            <label>Marketer</label>
            <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="form-control"/>
        </div>

        <div class="form-group">
            <label>Offer</label>
            <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-control"/>
        </div>
    </div>

    <div class="button-group">
        <asp:Button ID="btnAssign" runat="server" 
            Text="Assign Offer"
            CssClass="btn btn-primary"
            OnClick="btnAssign_Click"/>
    </div>

    <asp:Label ID="lblMessage" runat="server" 
        CssClass="alert-success" Visible="false"/>
</div>

<div class="table-container">
    <div class="section-title-white">Offers Assignment</div>

    <asp:GridView ID="gvEmployees" runat="server"
        AutoGenerateColumns="false"
        CssClass="employees-table"
        GridLines="None">
        <Columns>
            <asp:BoundField DataField="CustomerFullName" HeaderText="Customer"/>
            <asp:BoundField DataField="MarketerFullName" HeaderText="Marketer"/>
           <asp:TemplateField HeaderText="Actions">
                <ItemTemplate>
                    <div style="display: flex; gap: 10px; justify-content: center;">
                        <!-- زر عرض العروض -->
                        <asp:HyperLink ID="lnkViewOffers" runat="server"
                            CssClass="btn-offers"
                            NavigateUrl='<%# "CustomerOffers.aspx?CustomerID=" + Eval("CustomerID") %>'>
                            📋 View Offers
                        </asp:HyperLink>
            
                        <!-- زر إزالة جميع العروض -->
                        <asp:LinkButton ID="btnRemoveOffers" runat="server"
                            CssClass="btn-remove-offers"
                            CommandName="RemoveOffers"
                            CommandArgument='<%# Eval("CustomerID") %>'
                            OnClientClick="return confirm('Are you sure you want to remove ALL offers from this customer?');"
                            OnClick="btnRemoveOffers_Click">
                            🗑️ Remove All Offers
                        </asp:LinkButton>
                    </div>
                </ItemTemplate>
            </asp:TemplateField>


        </Columns>
    </asp:GridView>
</div>

</asp:Content>