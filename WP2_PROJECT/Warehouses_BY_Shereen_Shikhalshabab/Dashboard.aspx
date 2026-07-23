<%@ Page Title="" Language="C#" MasterPageFile="~/Warehouses_BY_Shereen_Shikhalshabab/HR.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="WP2_PROJECT.Warehouses_BY_Shereen_Shikhalshabab.Dashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Dashboard - HR Management System
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<style>
/* ===================== */
/* Page Header           */
/* ===================== */
.page-header {
    text-align: center;
    margin-bottom: 45px;
}

.page-header h1 {
    font-size: 38px;
    font-weight: 800;
    color: #1f2937;
    letter-spacing: 0.5px;
}

.page-header p {
    font-size: 16px;
    color: #6b7280;
}

/* ===================== */
/* Statistics Cards      */
/* ===================== */
.stats-container {
    display: flex;
    justify-content: flex-start;
    gap: 30px;
    margin-bottom: 45px;
    flex-wrap: wrap;
}

.stat-box {
    background: linear-gradient(135deg, #6366f1, #22d3ee);
    color: #ffffff;
    padding: 35px 40px;
    border-radius: 18px;
    min-width: 260px;
    text-align: center;
    box-shadow: 0 20px 40px rgba(0,0,0,0.18);
    position: relative;
    overflow: hidden;
    transition: all 0.35s ease;
}

.stat-box::after {
    content: "";
    position: absolute;
    top: -40%;
    right: -40%;
    width: 200px;
    height: 200px;
    background: rgba(255,255,255,0.15);
    border-radius: 50%;
}

.stat-box:hover {
    transform: translateY(-8px) scale(1.03);
}

.stat-box h3 {
    font-size: 18px;
    font-weight: 600;
    opacity: 0.95;
    margin-bottom: 12px;
}

.stat-number {
    font-size: 40px;
    font-weight: 800;
}

/* ===================== */
/* Forms                 */
/* ===================== */
.form-container {
    background: rgba(255,255,255,0.92);
    border-radius: 20px;
    padding: 35px;
    margin-bottom: 45px;
    box-shadow: 0 20px 40px rgba(0,0,0,0.12);
}

.section-title {
    text-align: center;
    font-size: 24px;
    font-weight: 800;
    color: #1f2937;
    margin-bottom: 30px;
}

/* ===================== */
/* Form Controls         */
/* ===================== */
.form-grid {
    display: flex;
    gap: 25px;
    flex-wrap: wrap;
}

.form-group label {
    font-weight: 600;
    margin-bottom: 8px;
    color: #374151;
}

.form-control {
    padding: 14px 15px;
    font-size: 15px;
    border-radius: 12px;
    border: 1px solid #d1d5db;
    background: #f9fafb;
    transition: all 0.3s ease;
}

.form-control:focus {
    background: #ffffff;
    border-color: #6366f1;
    box-shadow: 0 0 0 4px rgba(99,102,241,0.2);
}

/* ===================== */
/* Buttons               */
/* ===================== */
.button-group {
    margin-top: 30px;
    display: flex;
    justify-content: center;
    gap: 18px;
}

.btn {
    padding: 14px 30px;
    border-radius: 14px;
    font-size: 15px;
    font-weight: 700;
    letter-spacing: 0.3px;
    transition: all 0.3s ease;
}

.btn-primary {
    background: linear-gradient(135deg, #6366f1, #22d3ee);
    color: #ffffff;
}

.btn-primary:hover {
    transform: translateY(-3px);
    box-shadow: 0 10px 25px rgba(99,102,241,0.4);
}

.btn-secondary {
    background: #6b7280;
    color: #ffffff;
}

.btn-secondary:hover {
    background: #4b5563;
    transform: translateY(-3px);
}

/* ===================== */
/* Tables                */
/* ===================== */
.table-container {
    margin-bottom: 45px;
}

.data-table {
    width: 100%;
    border-collapse: collapse;
    background: #ffffff;
    border-radius: 16px;
    overflow: hidden;
    box-shadow: 0 18px 35px rgba(0,0,0,0.1);
}

.data-table th {
    background: linear-gradient(135deg, #1f2937, #374151);
    color: #ffffff;
    padding: 16px;
    font-size: 14px;
    text-transform: uppercase;
    letter-spacing: 0.6px;
}

.data-table td {
    padding: 16px;
    font-size: 14px;
    color: #1f2937;
}

.data-table td:last-child,
.data-table th:last-child {
    text-align: center;
    font-weight: 600;
}

.data-table tr:nth-child(even) {
    background: #f9fafb;
}

.data-table tr:hover {
    background: #eef2ff;
    transition: background 0.3s;
}

/* ===================== */
/* Responsive            */
/* ===================== */
@media (max-width: 768px) {
    .stat-box {
        width: 100%;
    }

    .form-grid {
        flex-direction: column;
    }
}
</style>

<!-- Header -->
<div class="page-header">
    <h1>Dashboard</h1>
    <p>Warehouse Overview</p>
</div>

<!-- Statistics -->
<div class="stats-container">
    <div class="stat-box">
        <h3>Total Warehouses</h3>
        <asp:Label ID="lblTotalWarehouses" runat="server" CssClass="stat-number" />
    </div>
</div>

<!-- Search -->
<div class="form-container">
    <h2 class="section-title">Search Warehouses</h2>

    <div class="form-grid">
        <div class="form-group">
            <label>Warehouse Name</label>
            <asp:TextBox ID="txtSearchName" runat="server"
                CssClass="form-control" placeholder="Search by name" />
        </div>

        <div class="form-group">
            <label>City</label>
            <asp:TextBox ID="txtSearchCity" runat="server"
                CssClass="form-control" placeholder="Search by city" />
        </div>
    </div>

    <div class="button-group">
        <asp:Button ID="btnSearch" runat="server" Text="Search"
            CssClass="btn btn-primary" OnClick="btnSearch_Click" />
        <asp:Button ID="btnReset" runat="server" Text="Reset"
            CssClass="btn btn-secondary" OnClick="btnReset_Click" />
    </div>
</div>

<!-- All Warehouses -->
<div class="table-container">
    <h2 class="section-title">All Warehouses</h2>

    <asp:GridView ID="gvWarehouses" runat="server"
        AutoGenerateColumns="False"
        CssClass="data-table"
        EmptyDataText="No warehouses found"
        DataKeyNames="warehouse_id">
        <Columns>
            <asp:BoundField DataField="Name" HeaderText="Warehouse Name" />
            <asp:BoundField DataField="City" HeaderText="City" />
            <asp:BoundField DataField="Address" HeaderText="Address" />
            <asp:BoundField DataField="Phone" HeaderText="Phone" />
        </Columns>
    </asp:GridView>
</div>

</asp:Content>

