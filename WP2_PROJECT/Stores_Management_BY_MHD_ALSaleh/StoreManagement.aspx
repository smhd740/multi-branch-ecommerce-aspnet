<%@ Page Title="" Language="C#" MasterPageFile="~/Stores_Management_BY_MHD_ALSaleh/Site.Master" AutoEventWireup="true" CodeBehind="StoreManagement.aspx.cs" Inherits="WP2_PROJECT.Stores_Management_BY_MHD_ALSaleh.StoreManagement" %>


<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
    Store Management - Store Management System
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    
    <style>
        .edit-row {
            background-color: #fff3cd !important;
            border-left: 4px solid #ffc107;
        }
        
        .pagination-container {
            display: flex;
            align-items: center;
            justify-content: space-between;
            margin-top: 20px;
            padding: 15px;
            background: white;
            border-radius: 10px;
            box-shadow: 0 2px 10px rgba(0, 0, 0, 0.05);
        }
        
        .page-size-selector {
            display: flex;
            align-items: center;
            gap: 10px;
        }
        
        .page-size-selector label {
            font-weight: 600;
            color: #4a5568;
        }
        
        .page-size-selector select {
            padding: 8px 12px;
            border: 2px solid #e2e8f0;
            border-radius: 6px;
            font-size: 14px;
            cursor: pointer;
            transition: border-color 0.3s;
        }
        
        .page-size-selector select:focus {
            outline: none;
            border-color: #667eea;
        }

        .add-button-container {
            margin-bottom: 20px;
            text-align: right;
        }

        .btn-add-new {
            display: inline-block;
            padding: 12px 30px;
            font-size: 16px;
            font-weight: 600;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            border: none;
            border-radius: 10px;
            text-decoration: none;
            box-shadow: 0 4px 15px rgba(102, 126, 234, 0.3);
            transition: all 0.3s ease;
        }

        .btn-add-new:hover {
            transform: translateY(-2px);
            box-shadow: 0 6px 20px rgba(102, 126, 234, 0.4);
            color: white;
            text-decoration: none;
        }
    </style>
    
    <div class="page-header">
        <h1>🏪 Store Management</h1>
        <p>Search, edit, and manage stores</p>
    </div>

    <div style="margin-bottom: 20px;">
        <asp:Label ID="lblMessage" runat="server" style="font-size: 1.1em; font-weight: 600;"></asp:Label>
    </div>

    <!-- Search Panel -->
    <div class="form-container" style="margin-bottom: 30px;">
        <h2 class="section-title">🔍 Search Filters</h2>
        
        <div class="form-grid">
            <div class="form-group">
                <label>Store Name</label>
                <asp:TextBox ID="txtStoreName" runat="server" CssClass="form-control" placeholder="Search by store name"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>City</label>
                <asp:DropDownList ID="ddlCitySearch" runat="server" CssClass="form-control">
                    <asp:ListItem Text="-- All Cities --" Value="" />
                </asp:DropDownList>
            </div>
            
            <div class="form-group">
                <label>Phone</label>
                <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" placeholder="Search by phone"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>Manager Name</label>
                <asp:TextBox ID="txtManager" runat="server" CssClass="form-control" placeholder="Search by manager"></asp:TextBox>
            </div>
        </div>
        
        <div class="button-group" style="margin-top: 20px;">
            <asp:Button ID="btnSearch" runat="server" Text="🔍 Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
            <asp:Button ID="btnShowAll" runat="server" Text="📋 Show All" CssClass="btn btn-secondary" OnClick="btnShowAll_Click" />
            <asp:Button ID="btnClear" runat="server" Text="🗑 Clear" CssClass="btn btn-secondary" OnClick="btnClear_Click" />
        </div>
        
        <div style="margin-top: 15px;">
            <asp:Label ID="lblSearchResults" runat="server" style="color: #4a5568; font-weight: 600;"></asp:Label>
        </div>
    </div>

    <!-- Add New Store Button -->
    <div class="add-button-container">
        <asp:HyperLink ID="lnkAddNew" runat="server" 
            NavigateUrl="StoreAdd.aspx" 
            CssClass="btn-add-new">
            ➕ Add New Store
        </asp:HyperLink>
    </div>

    <!-- GridView -->
    <div class="table-container">
        <asp:GridView ID="GridView1" runat="server" 
            AutoGenerateColumns="False"
            DataKeyNames="store_id,manager_id,city"
            CssClass="data-table"
            AllowPaging="True"
            PageSize="10"
            OnPageIndexChanging="GridView1_PageIndexChanging"
            OnRowEditing="GridView1_RowEditing"
            OnRowCancelingEdit="GridView1_RowCancelingEdit"
            OnRowUpdating="GridView1_RowUpdating"
            OnRowDeleting="GridView1_RowDeleting"
            OnRowDataBound="GridView1_RowDataBound"
            OnRowCommand="GridView1_RowCommand"
            EmptyDataText="No stores found">
            
            <Columns>
                <asp:BoundField DataField="store_id" HeaderText="ID" ReadOnly="True" />
                
                <asp:TemplateField HeaderText="Store Name">
                    <ItemTemplate>
                        <%# Eval("store_name") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtStoreName" runat="server" 
                            Text='<%# Bind("store_name") %>' 
                            CssClass="form-control" 
                            MaxLength="100" />
                    </EditItemTemplate>
                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="City">
                    <ItemTemplate>
                        <%# Eval("city") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:DropDownList ID="ddlCityEdit" runat="server" 
                            CssClass="form-control">
                            <asp:ListItem Text="-- Select City (Optional) --" Value="" />
                        </asp:DropDownList>
                    </EditItemTemplate>
                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="Address">
                    <ItemTemplate>
                        <%# Eval("address") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtAddress" runat="server" 
                            Text='<%# Bind("address") %>' 
                            CssClass="form-control" 
                            MaxLength="200" 
                            placeholder="Optional" />
                    </EditItemTemplate>
                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="Phone">
                    <ItemTemplate>
                        <%# Eval("phone") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtPhone" runat="server" 
                            Text='<%# Bind("phone") %>' 
                            CssClass="form-control" 
                            MaxLength="10" 
                            placeholder="09XXXXXXXX (Optional)" />
                    </EditItemTemplate>
                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="Manager">
                    <ItemTemplate>
                        <%# Eval("manager_name") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:DropDownList ID="ddlManagerEdit" runat="server" 
                            CssClass="form-control">
                            <asp:ListItem Text="-- Not Specified --" Value="" />
                        </asp:DropDownList>
                    </EditItemTemplate>
                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <div class="action-buttons">
                            <asp:LinkButton ID="lnkView" runat="server" 
                                CssClass="btn-action btn-view"
                                CommandName="ViewDetails"
                                CommandArgument='<%# Eval("store_id") %>'
                                ToolTip="View Details">
                                👁
                            </asp:LinkButton>
                            
                            <asp:LinkButton ID="lnkEdit" runat="server" 
                                CssClass="btn-action btn-edit"
                                CommandName="Edit"
                                ToolTip="Edit">
                                ✏
                            </asp:LinkButton>
                            
                            <asp:LinkButton ID="lnkDelete" runat="server" 
                                CssClass="btn-action btn-delete"
                                CommandName="Delete"
                                ToolTip="Delete">
                                🗑
                            </asp:LinkButton>
                        </div>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <div class="action-buttons">
                            <asp:LinkButton ID="lnkUpdate" runat="server" 
                                CssClass="btn-action btn-save"
                                CommandName="Update"
                                ToolTip="Save">
                                💾
                            </asp:LinkButton>
                            
                            <asp:LinkButton ID="lnkCancel" runat="server" 
                                CssClass="btn-action btn-cancel"
                                CommandName="Cancel"
                                CausesValidation="false"
                                ToolTip="Cancel">
                                ✖
                            </asp:LinkButton>
                        </div>
                    </EditItemTemplate>
                </asp:TemplateField>
            </Columns>
            
            <PagerSettings Mode="NumericFirstLast" 
                           PageButtonCount="5" 
                           FirstPageText="⏮ First" 
                           LastPageText="Last ⏭" 
                           Position="Bottom" />
            
            <PagerStyle CssClass="pagination" 
                        HorizontalAlign="Center" 
                        BackColor="White" 
                        ForeColor="#667eea" />
        </asp:GridView>
        
        <!-- Pagination Controls -->
        <div class="pagination-container">
            <div class="page-size-selector">
                <label>Rows per page:</label>
                <asp:DropDownList ID="ddlPageSize" runat="server" 
                    AutoPostBack="true" 
                    OnSelectedIndexChanged="ddlPageSize_SelectedIndexChanged">
                    <asp:ListItem Text="5" Value="5" />
                    <asp:ListItem Text="10" Value="10" Selected="True" />
                    <asp:ListItem Text="15" Value="15" />
                </asp:DropDownList>
            </div>
            
            <div>
                <asp:Label ID="lblPageInfo" runat="server" 
                    style="color: #4a5568; font-weight: 600;"></asp:Label>
            </div>
        </div>
    </div>

</asp:Content>