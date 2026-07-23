<%@ Page Title="" Language="C#" MasterPageFile="~/Warehouses_BY_Shereen_Shikhalshabab/HR.Master" AutoEventWireup="true" CodeBehind="ManageWarehouse.aspx.cs" Inherits="WP2_PROJECT.Warehouses_BY_Shereen_Shikhalshabab.ManageWarehouse" %>
<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Manage Warehouse - HR Management System
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<asp:ScriptManager ID="ScriptManager1" runat="server" />

<style>
.page-header { text-align:center; margin-bottom:30px;}
.page-header h1 { font-size:32px; margin-bottom:5px; color:#343a40;}
.page-header p { font-size:16px; color:#6c757d;}
.data-table { width:100%; border-collapse:collapse; margin-bottom:30px; font-size:14px; background-color:#fff; border-radius:8px; overflow:hidden; box-shadow:0 4px 15px rgba(0,0,0,0.1);}
.data-table th, .data-table td { padding:12px 15px; text-align:left; }
.data-table th { background-color:#007bff; color:white; font-weight:600; }
.data-table tr:nth-child(even) { background-color:#f8f9fa; }
.data-table tr:hover { background-color:#e9f2ff; }
.action-buttons .btn-action { margin-right:5px; padding:5px 10px; font-size:14px; border-radius:5px; border:none; cursor:pointer; color:white;}
.btn-edit { background-color:#28a745;}
.btn-delete { background-color:#dc3545;}
.btn-details { background-color:#17a2b8;}
.btn-edit:hover { background-color:#218838;}
.btn-delete:hover { background-color:#c82333;}
.btn-details:hover { background-color:#138496;}
.details-overlay { display:none; position:fixed; top:0; left:0; width:100%; height:100%; background:rgba(0,0,0,0.5); z-index:9998; }
.details-panel { display:none; position:fixed; top:50%; left:50%; transform:translate(-50%,-50%); width:80%; max-width:900px; max-height:80%; overflow-y:auto; background-color:#fff; padding:25px 30px; border-radius:16px; box-shadow:0 15px 40px rgba(0,0,0,0.25); z-index:9999; animation:popupFade 0.3s ease-out;}
@keyframes popupFade { 0% {transform:translate(-50%,-55%); opacity:0;} 100% {transform:translate(-50%,-50%); opacity:1;} }
.details-panel h3 { margin-top:0; font-size:24px; font-weight:700; color:#1f2937;}
.details-panel h4 { margin-bottom:10px; font-size:18px; font-weight:600; color:#374151; margin-top:20px;}
.btn-close-popup { background-color:#6b7280; color:#fff; padding:8px 20px; border:none; border-radius:10px; cursor:pointer; float:right; margin-top:10px; transition:all 0.2s ease;}
.btn-close-popup:hover { background-color:#4b5563; transform:translateY(-2px);}
.details-panel .data-table { width:100%; border-collapse:collapse; margin-bottom:20px; font-size:14px; background-color:#f9fafb; border-radius:12px; overflow:hidden; box-shadow:0 6px 18px rgba(0,0,0,0.08);}
.details-panel .data-table th { background-color:#6366f1; color:#fff; font-weight:600; padding:10px 12px;}
.details-panel .data-table td { padding:10px 12px;}
.details-panel .data-table tr:nth-child(even){background:#f3f4f6;}
.details-panel .data-table tr:hover{background:#e0e7ff;}
</style>

<div class="page-header">
    <h1>Manage Warehouses</h1>
    <p>View, edit, or delete warehouses</p>
</div>

<div class="table-container">
    <asp:GridView ID="gvWarehouses" runat="server" AutoGenerateColumns="False"
        CssClass="data-table" DataKeyNames="warehouse_id"
        EmptyDataText="No warehouses found" 
        OnRowCommand="gvWarehouses_RowCommand"
        OnRowDataBound="gvWarehouses_RowDataBound"
        OnRowDeleting="gvWarehouses_RowDeleting">
        <Columns>
            <asp:BoundField DataField="warehouse_name" HeaderText="Warehouse Name" />
            <asp:BoundField DataField="city" HeaderText="City" />
            <asp:TemplateField HeaderText="Actions">
                <ItemTemplate>
                    <div class="action-buttons">
                        <asp:LinkButton ID="btnEdit" runat="server" CssClass="btn-action btn-edit"
                            CommandName="Edit" CommandArgument='<%# Container.DataItemIndex %>' Text="Edit" />
                       <asp:LinkButton ID="btnDelete" runat="server" 
                            CssClass="btn-action btn-delete"
                            CommandName="Delete" 
                            CommandArgument='<%# Container.DataItemIndex %>' 
                            Text="Delete"
                            OnClientClick="return confirm('هل أنت متأكد من حذف هذا المخزن؟');" />
                        <asp:LinkButton ID="btnDetails" runat="server" CssClass="btn-action btn-details"
                            CommandName="Details" CommandArgument='<%# Container.DataItemIndex %>' Text="Details" />
                    </div>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</div>

<div class="details-overlay" id="detailsOverlay"></div>

<asp:Panel ID="pnlDetails" runat="server" CssClass="details-panel">
    <h3>Warehouse Details</h3>
    <asp:Label ID="lblDetails" runat="server" Text=""></asp:Label>

    <h4>Linked Stores</h4>
    <asp:GridView ID="gvStores" runat="server" AutoGenerateColumns="False" CssClass="data-table" EmptyDataText="No stores linked">
        <Columns>
            <asp:BoundField DataField="store_name" HeaderText="Store Name" />
            <asp:BoundField DataField="city" HeaderText="City" />
        </Columns>
    </asp:GridView>

    <h4>Linked Products</h4>
    <asp:GridView ID="gvProducts" runat="server" AutoGenerateColumns="False" CssClass="data-table" EmptyDataText="No products linked"
        OnRowDataBound="gvProducts_RowDataBound">
        <Columns>
            <asp:BoundField DataField="product_name" HeaderText="Product Name" />
            <asp:BoundField DataField="price" HeaderText="Price" />
            <asp:BoundField DataField="description" HeaderText="Description" />
            <asp:TemplateField HeaderText="File">
                <ItemTemplate>
                    <asp:HyperLink ID="hlPdf" runat="server" Target="_blank" Text="اضغط هنا لفتح الملف" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

    <button type="button" class="btn-close-popup" onclick="closeDetails()">Close</button>
</asp:Panel>

<script>
function openDetails() {
    document.getElementById('<%= pnlDetails.ClientID %>').style.display='block';
    document.getElementById('detailsOverlay').style.display='block';
}
function closeDetails() {
    document.getElementById('<%= pnlDetails.ClientID %>').style.display = 'none';
        document.getElementById('detailsOverlay').style.display = 'none';
    }
</script>

</asp:Content>

