<%@ Page Title="" Language="C#" MasterPageFile="~/Marketing_BY_Ammar_ALZoubi/Site.Master" AutoEventWireup="true" CodeBehind="CustomerOffers.aspx.cs" Inherits="WP2_PROJECT.Marketing_BY_Ammar_ALZoubi.CustomerOffers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    🎁 Customer Offers
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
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
            margin-bottom: 5px;
        }

        .page-header p {
            opacity: .9;
            font-size: 1em;
        }
        
        /* ===== BACK BUTTON ===== */
        .back-btn {
            background: linear-gradient(135deg, #a0aec0 0%, #718096 100%);
            color: white;
            padding: 12px 24px;
            border-radius: 10px;
            text-decoration: none;
            display: inline-flex;
            align-items: center;
            gap: 8px;
            margin-bottom: 25px;
            font-weight: 600;
            transition: all 0.3s ease;
            border: none;
            font-family: 'Inter', sans-serif;
        }
        
        .back-btn:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(113, 128, 150, 0.3);
            color: white;
            text-decoration: none;
        }

        /* ===== INFO CONTAINER ===== */
        .info-container {
            background: #fff;
            border-radius: 15px;
            padding: 30px;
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

        /* ===== CUSTOMER INFO GRID ===== */
        .customer-info-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
            gap: 20px;
            margin-top: 20px;
        }

        .info-item {
            background: #f8f9fa;
            padding: 18px;
            border-radius: 10px;
            border-left: 4px solid #667eea;
            transition: all 0.3s ease;
        }

        .info-item:hover {
            transform: translateY(-3px);
            box-shadow: 0 5px 15px rgba(0,0,0,0.1);
        }

        .info-label {
            font-size: 0.85em;
            color: #6c757d;
            font-weight: 600;
            margin-bottom: 8px;
            text-transform: uppercase;
            letter-spacing: 0.5px;
        }

        .info-value {
            font-size: 1.1em;
            color: #2d3748;
            font-weight: 600;
            display: flex;
            align-items: center;
            gap: 10px;
        }

        .badge {
            background: linear-gradient(135deg, #ed8936 0%, #dd6b20 100%);
            color: white;
            padding: 4px 12px;
            border-radius: 20px;
            font-size: 0.85em;
            font-weight: 600;
            display: inline-block;
        }

        /* ===== TABLE CONTAINER ===== */
        .table-container {
            background: #fff;
            padding: 25px;
            border-radius: 15px;
            box-shadow: 0 5px 25px rgba(0,0,0,.08);
            margin-top: 20px;
        }

        .section-title-white {
            font-size: 1.5em;
            font-weight: 700;
            color: #2d3748;
            margin-bottom: 25px;
            padding-bottom: 12px;
            border-bottom: 3px solid #667eea;
            display: inline-block;
        }

        /* ===== TABLE STYLES ===== */
        .offers-table {
            width: 100%;
            border-collapse: separate;
            border-spacing: 0;
            border-radius: 12px;
            overflow: hidden;
        }

        .offers-table thead {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%) !important;
        }

        .offers-table > tbody > tr:first-child,
        .offers-table tr:first-child {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%) !important;
        }

        .offers-table > tbody > tr:first-child th,
        .offers-table tr:first-child th,
        .offers-table > tbody > tr:first-child td,
        .offers-table tr:first-child td {
            background: transparent !important;
            color: white !important;
            font-weight: 600 !important;
            padding: 18px 14px !important;
            text-align: center !important;
            font-size: 0.95em !important;
            border: none !important;
        }

        .offers-table th:first-child {
            border-top-left-radius: 12px;
        }

        .offers-table th:last-child {
            border-top-right-radius: 12px;
        }

        .table-row {
            border-bottom: 1px solid #e2e8f0;
            transition: all 0.3s ease;
            background: white;
        }

        .table-row:hover {
            background: linear-gradient(90deg, #f7fafc 0%, #edf2f7 100%);
            transform: translateX(3px);
            box-shadow: -3px 0 10px rgba(102, 126, 234, 0.1);
        }

        .table-row-alt {
            background: #fafafa;
        }

        .table-row-alt:hover {
            background: linear-gradient(90deg, #f7fafc 0%, #edf2f7 100%);
            transform: translateX(3px);
            box-shadow: -3px 0 10px rgba(102, 126, 234, 0.1);
        }

        .expired-row {
            background: #fff5f5 !important;
            opacity: 0.9;
        }

        .expiring-row {
            background: #fffaf0 !important;
        }

        .offers-table td {
            padding: 16px 14px;
            color: #2d3748;
            vertical-align: middle;
            font-size: 0.95em;
            text-align: center;
            border-bottom: 1px solid #f0f0f0;
        }

        /* ===== STATUS BADGES ===== */
        .status-badge {
            padding: 8px 16px;
            border-radius: 20px;
            font-size: 0.9em;
            font-weight: 600;
            display: inline-block;
            min-width: 100px;
            text-align: center;
        }

        .status-active {
            background: linear-gradient(135deg, #c6f6d5 0%, #9ae6b4 100%);
            color: #22543d;
            box-shadow: 0 2px 8px rgba(154, 230, 180, 0.3);
        }

        .status-expired {
            background: linear-gradient(135deg, #fed7d7 0%, #feb2b2 100%);
            color: #742a2a;
            box-shadow: 0 2px 8px rgba(254, 178, 178, 0.3);
        }

        .status-upcoming {
            background: linear-gradient(135deg, #feebc8 0%, #fbd38d 100%);
            color: #7b341e;
            box-shadow: 0 2px 8px rgba(251, 211, 141, 0.3);
        }

        /* ===== ALERT MESSAGES ===== */
        .alert {
            padding: 15px 20px;
            border-radius: 10px;
            margin-bottom: 20px;
            font-weight: 500;
            display: block;
        }

        .alert-success {
            background: #d4edda;
            color: #155724;
            border: 1px solid #c3e6cb;
        }

        .alert-danger {
            background: #f8d7da;
            color: #721c24;
            border: 1px solid #f5c6cb;
        }

        .alert-warning {
            background: #fff3cd;
            color: #856404;
            border: 1px solid #ffeaa7;
        }

        .alert-info {
            background: #d1ecf1;
            color: #0c5460;
            border: 1px solid #bee5eb;
        }

        /* ===== NO OFFERS MESSAGE ===== */
        .no-offers {
            text-align: center;
            padding: 50px 20px;
            color: #6c757d;
            background: #f8f9fa;
            border-radius: 10px;
            margin-top: 20px;
        }

        .no-offers-icon {
            font-size: 3.5em;
            margin-bottom: 20px;
            opacity: 0.5;
        }

        /* ===== RESPONSIVE ===== */
        @media (max-width: 768px) {
            .customer-info-grid {
                grid-template-columns: 1fr;
            }
            
            .offers-table {
                font-size: 0.85em;
            }
            
            .offers-table th,
            .offers-table td {
                padding: 12px 8px;
            }
            
            .status-badge {
                min-width: 80px;
                padding: 6px 12px;
                font-size: 0.8em;
            }
            
            .page-header {
                padding: 20px;
            }
            
            .page-header h1 {
                font-size: 1.5em;
            }
        }

        /* ===== GLOBAL STYLES ===== */
        body, 
        .info-container, 
        .table-container,
        label, 
        select, 
        button, 
        input {
            font-family: 'Inter', sans-serif;
            font-size: 15px;
        }
        
        .info-container,
        .table-container {
            font-size: 15.5px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Page Header -->
    <div class="page-header">
        <h1>🎁 Customer Offers Management</h1>
        <p>View and manage all offers assigned to this customer</p>
    </div>

    <!-- زر العودة -->
    <div style="margin-bottom: 20px;">
        <asp:HyperLink ID="lnkBack" runat="server" 
            CssClass="back-btn"
            NavigateUrl="AssignOfferToCustomer.aspx">
            ← Back to Customers List
        </asp:HyperLink>
    </div>

    <!-- رسائل التنبيه -->
    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert">
        <asp:Label ID="lblMessage" runat="server" />
    </asp:Panel>

    <!-- معلومات العميل -->
    <div class="info-container">
        <div class="section-title">Customer Information</div>
        
        <div class="customer-info-grid">
            <div class="info-item">
                <div class="info-label">Customer Name</div>
                <div class="info-value">
                    <asp:Label ID="lblCustomerName" runat="server" Text="N/A" />
                </div>
            </div>
            
            <div class="info-item">
                <div class="info-label">Total Offers</div>
                <div class="info-value">
                    <asp:Label ID="lblTotalOffers" runat="server" Text="0" />
                    <span class="badge">
                        <asp:Label ID="lblActiveOffers" runat="server" Text="0" /> active
                    </span>
                </div>
            </div>
            
            <div class="info-item">
                <div class="info-label">Email</div>
                <div class="info-value">
                    <asp:Label ID="lblCustomerEmail" runat="server" Text="N/A" />
                </div>
            </div>
            
            <div class="info-item">
                <div class="info-label">Phone</div>
                <div class="info-value">
                    <asp:Label ID="lblCustomerPhone" runat="server" Text="N/A" />
                </div>
            </div>
        </div>
    </div>

    <!-- قائمة العروض -->
    <div class="table-container">
        <div class="section-title-white">📋 Assigned Offers</div>
        
        <asp:GridView ID="gvCustomerOffers" runat="server" 
            AutoGenerateColumns="false"
            CssClass="offers-table"
            GridLines="None"
            OnRowDataBound="gvCustomerOffers_RowDataBound"
            EmptyDataText="No offers assigned to this customer."
            ShowHeaderWhenEmpty="true">
            
            <HeaderStyle CssClass="table-header" />
            <RowStyle CssClass="table-row" />
            <AlternatingRowStyle CssClass="table-row-alt" />
            
            <Columns>
                <asp:TemplateField HeaderText="Offer Name">
                    <ItemTemplate>
                        <div style="font-weight: 600; color: #2d3748; font-size: 1.05em;">
                            <asp:Label ID="lblOfferName" runat="server" 
                                Text='<%# Eval("offer_name") %>' />
                        </div>
                    </ItemTemplate>
                    <ItemStyle Width="25%" />
                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="Details">
                    <ItemTemplate>
                        <asp:Label ID="lblOfferDetails" runat="server" 
                            Text='<%# Eval("offer_details") %>'
                            ToolTip='<%# Eval("offer_details") %>'
                            Style="max-width: 250px; overflow: hidden; text-overflow: ellipsis; display: block; margin: 0 auto;" />
                    </ItemTemplate>
                    <ItemStyle Width="30%" />
                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="Start Date">
                    <ItemTemplate>
                        <asp:Label ID="lblStartDate" runat="server" 
                            Text='<%# FormatDate(Eval("start_date")) %>'
                            Style="font-weight: 500;" />
                    </ItemTemplate>
                    <ItemStyle Width="15%" />
                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="End Date">
                    <ItemTemplate>
                        <div style="display: flex; flex-direction: column; align-items: center; gap: 5px;">
                            <asp:Label ID="lblEndDate" runat="server" 
                                Text='<%# FormatDate(Eval("end_date")) %>'
                                Style="font-weight: 500;" />
                            <asp:Label ID="lblDaysLeft" runat="server" 
                                Text='<%# GetDaysRemainingText(Eval("days_remaining")) %>'
                                Visible='<%# Convert.ToInt32(Eval("days_remaining")) > 0 %>'
                                Style="font-size: 0.85em; color: #6c757d; background: #f1f5f9; padding: 2px 8px; border-radius: 10px;" />
                        </div>
                    </ItemTemplate>
                    <ItemStyle Width="15%" />
                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="Status">
                    <ItemTemplate>
                        <asp:Label ID="lblStatus" runat="server" 
                            CssClass='<%# GetStatusClass(Eval("offer_status")) %>'
                            Text='<%# GetStatusText(Eval("offer_status"), Eval("days_remaining")) %>' />
                    </ItemTemplate>
                    <ItemStyle Width="15%" />
                </asp:TemplateField>
            </Columns>
            
            <EmptyDataTemplate>
                <div class="no-offers">
                    <div class="no-offers-icon">📭</div>
                    <h3 style="color: #718096; margin-bottom: 15px; font-weight: 600;">No Offers Found</h3>
                    <p style="color: #a0aec0; max-width: 400px; margin: 0 auto; line-height: 1.6;">
                        This customer doesn't have any assigned offers yet.<br />
                        Go back to assign offers from the customers list.
                    </p>
                </div>
            </EmptyDataTemplate>
        </asp:GridView>
    </div>

    <script type="text/javascript">
        // Auto-hide alerts after 5 seconds
        window.addEventListener('DOMContentLoaded', function () {
            const alert = document.getElementById('<%= pnlMessage.ClientID %>');
            if (alert && alert.style.display !== 'none') {
                setTimeout(() => {
                    alert.style.display = 'none';
                }, 5000);
            }
        });

        // Add hover effect to table rows
        document.addEventListener('DOMContentLoaded', function () {
            const rows = document.querySelectorAll('.offers-table tr.table-row, .offers-table tr.table-row-alt');
            rows.forEach(row => {
                row.addEventListener('mouseenter', function () {
                    this.style.transition = 'all 0.3s ease';
                });
            });
        });
    </script>
</asp:Content>
