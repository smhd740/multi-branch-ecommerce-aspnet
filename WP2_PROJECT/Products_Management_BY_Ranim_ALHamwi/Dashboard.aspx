<%@ Page Title="" Language="C#" MasterPageFile="~/Products_Management_BY_Ranim_ALHamwi/ProductsHome.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="WP2_PROJECT.Products_Management_BY_Ranim_ALHamwi.Dashboard" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .dashboard-container {
            padding: 20px;
            font-family: Arial, sans-serif;
            background: white;
        }
        
        .welcome-section {
            margin-bottom: 25px;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            padding: 25px;
            border-radius: 10px;
            color: white;
        }
        
        .welcome-title {
            font-size: 24px;
            font-weight: bold;
            color: white;
            margin-bottom: 8px;
        }
        
        .welcome-subtitle {
            font-size: 14px;
            color: rgba(255, 255, 255, 0.9);
        }
        
        .user-info-box {
            background: rgba(255, 255, 255, 0.15);
            padding: 15px;
            border-radius: 8px;
            margin-top: 15px;
            border-left: 4px solid white;
        }
        
        .role-badge {
            display: inline-block;
            padding: 4px 12px;
            background: white;
            color: #667eea;
            border-radius: 15px;
            font-size: 12px;
            font-weight: bold;
            margin-top: 8px;
        }
        
        .login-time {
            font-size: 11px;
            color: rgba(255, 255, 255, 0.8);
            margin-top: 5px;
        }
        
        .main-grid {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 30px;
            margin: 20px 0;
        }
        
        .stats-grid {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 15px;
        }
        
        .stat-item {
            text-align: center;
            padding: 20px;
            background: #f8f9fa;
            border-radius: 8px;
            border: 1px solid #e9ecef;
            transition: transform 0.2s;
        }
        
        .stat-item:hover {
            transform: translateY(-3px);
            box-shadow: 0 5px 15px rgba(0,0,0,0.1);
        }
        
        .stat-value {
            font-size: 28px;
            font-weight: bold;
            color: #333;
            margin-bottom: 5px;
        }
        
        .stat-label {
            font-size: 12px;
            color: #666;
            font-weight: bold;
            text-transform: uppercase;
            letter-spacing: 0.5px;
        }
        
        .quick-actions-section {
            background: #f8f9fa;
            padding: 25px;
            border-radius: 8px;
            border: 1px solid #e9ecef;
        }
        
        .section-title {
            font-size: 16px;
            font-weight: bold;
            color: #333;
            margin-bottom: 15px;
            padding-bottom: 8px;
            border-bottom: 2px solid #667eea;
        }
        
        .quick-actions {
            margin: 15px 0;
        }
        
        .action-item {
            font-size: 13px;
            margin-bottom: 12px;
            padding: 10px 15px;
            background: white;
            border-radius: 6px;
            border-left: 3px solid #667eea;
            transition: all 0.2s;
        }
        
        .action-item:hover {
            background: #f0f7ff;
            transform: translateX(5px);
        }
        
        .action-item strong {
            color: #333;
        }
        
        .activity-table {
            width: 100%;
            border-collapse: collapse;
            font-size: 12px;
            margin-top: 20px;
            box-shadow: 0 2px 5px rgba(0,0,0,0.05);
        }
        
        .activity-table th {
            text-align: left;
            padding: 12px 15px;
            background: #f5f5f5;
            font-weight: bold;
            color: #333;
            border-bottom: 2px solid #ddd; font-size: 12px;
        }
        
        .activity-table td {
            padding: 12px 15px;
            border-bottom: 1px solid #eee;
        }
        
        .activity-table tr:hover {
            background: #f9f9f9;
        }
        
        .status-badge {
            font-weight: bold;
            font-size: 11px;
            color: #333;
        }
        
        .refresh-button {
            background: #667eea;
            color: white;
            border: none;
            padding: 8px 20px;
            border-radius: 5px;
            cursor: pointer;
            font-size: 12px;
            margin-top: 10px;
            transition: background 0.3s;
        }
        
        .refresh-button:hover {
            background: #5a67d8;
        }
        
        .message-box {
            padding: 10px 15px;
            border-radius: 6px;
            margin: 10px 0;
            font-size: 12px;
            font-weight: bold;
            display: none;
        }
        
        .message-success {
            background: #d4edda;
            color: #155724;
            border: 1px solid #c3e6cb;
        }
        
        .message-error {
            background: #f8d7da;
            color: #721c24;
            border: 1px solid #f5c6cb;
        }
    </style>

    <div class="dashboard-container">

        <!-- Welcome Section -->
        <div class="welcome-section">
            <div class="welcome-title">
                <asp:Label ID="lblWelcome" runat="server" 
                    Text="Welcome to Store Dashboard"></asp:Label>
            </div>
            <div class="welcome-subtitle">
                <asp:Label ID="lblUserInfo" runat="server" 
                    Text="Manage your products, inventory, and store operations efficiently."></asp:Label>
                <br/>
                <asp:Label ID="lblRoleInfo" runat="server" 
                    CssClass="role-badge" Visible="false"></asp:Label>
            </div>
            
            <!-- User Info Box -->
            <div class="user-info-box">
                <asp:Label ID="lblCurrentUser" runat="server"></asp:Label>
                <div class="login-time">
                    <asp:Label ID="lblLoginTime" runat="server"></asp:Label>
                </div>
            </div>
        </div>

        <!-- Message Box -->
        <asp:Label ID="lblRefreshMessage" runat="server" 
            CssClass="message-box" Visible="false"></asp:Label><!-- Main Grid: Stats + Quick Actions -->
        <div class="main-grid">
            
            <!-- Stats Section -->
            <div class="stats-section">
                <div class="section-title">Store Statistics</div>
                <div class="stats-grid">
                    <div class="stat-item">
                        <div class="stat-value">
                            <asp:Label ID="lblTotalProducts" runat="server" Text="156"></asp:Label>
                        </div>
                        <div class="stat-label">TOTAL PRODUCTS</div>
                    </div>
                    <div class="stat-item">
                        <div class="stat-value">
                            <asp:Label ID="lblLowStock" runat="server" Text="8"></asp:Label>
                        </div>
                        <div class="stat-label">LOW STOCK</div>
                    </div>
                    <div class="stat-item">
                        <div class="stat-value">
                            <asp:Label ID="lblCategories" runat="server" Text="12"></asp:Label>
                        </div>
                        <div class="stat-label">CATEGORIES</div>
                    </div>
                    <div class="stat-item">
                        <div class="stat-value">
                            <asp:Label ID="lblTotalValue" runat="server" Text="$12,540"></asp:Label>
                        </div>
                        <div class="stat-label">INVENTORY VALUE</div>
                    </div>
                </div>
                
                <!-- Refresh Button -->
                <div style="text-align: center; margin-top: 20px;">
                    <asp:Button ID="btnRefresh" runat="server" Text="🔄 Refresh Data" 
                        CssClass="refresh-button" OnClick="btnRefresh_Click" />
                </div>
            </div>
            
            <!-- Quick Actions Section -->
            <div class="quick-actions-section">
                <div class="section-title">Quick Actions</div>
                <div class="quick-actions">
                    <div class="action-item">
                        <strong>📦 Register New Product</strong>
                        <div style="font-size: 11px; color: #666; margin-top: 3px;">
                            Add new products to your inventory
                        </div>
                    </div>
                    <div class="action-item">
                        <strong>🔍 Search Products</strong>
                        <div style="font-size: 11px; color: #666; margin-top: 3px;">
                            Find products by name, price, or quantity
                        </div>
                    </div>
                    <div class="action-item">
                        <strong>📊 Generate Reports</strong>
                        <div style="font-size: 11px; color: #666; margin-top: 3px;">
                            Create sales and inventory reports
                        </div>
                    </div>
                </div>
                
                <!-- Additional Stats (للأدوار المتقدمة) -->
                <asp:Panel ID="pnlAdvancedStats" runat="server" Visible="false">
                    <div class="section-title" style="margin-top: 25px;">Advanced Statistics</div>
                    <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 10px;">
                        <div class="stat-item" style="padding: 12px;">
                            <div class="stat-value">
                                <asp:Label ID="lblTotalStores" runat="server" Text="0"></asp:Label>
                            </div>
                            <div class="stat-label">STORES</div>
                        </div>
                        <div class="stat-item" style="padding: 12px;">
                            <div class="stat-value">
                                <asp:Label ID="lblTotalWarehouses" runat="server" Text="0"></asp:Label>
                            </div><div class="stat-label">WAREHOUSES</div>
                        </div>
                    </div>
                </asp:Panel>
            </div>
            
        </div>

        <!-- Recent Activity -->
        <div class="section-title">Recent Activity</div>
        
        <table class="activity-table">
            <thead>
                <tr>
                    <th>Product</th>
                    <th>Category</th>
                    <th>Price</th>
                    <th>Stock</th>
                    <th>Status</th>
                </tr>
            </thead>
            <tbody>
                <tr>
                    <td>iPhone 15 Pro</td>
                    <td>Electronics</td>
                    <td>$999</td>
                    <td><span style="color: green; font-weight: bold;">45</span></td>
                    <td><span class="status-badge">In Stock</span></td>
                </tr>
                <tr>
                    <td>Nike Air Max</td>
                    <td>Clothing</td>
                    <td>$120</td>
                    <td><span style="color: orange; font-weight: bold;">3 (Low)</span></td>
                    <td><span class="status-badge">Low Stock</span></td>
                </tr>
                <tr>
                    <td>Samsung Galaxy</td>
                    <td>Electronics</td>
                    <td>$850</td>
                    <td><span style="color: red; font-weight: bold;">0</span></td>
                    <td><span class="status-badge">Out of Stock</span></td>
                </tr>
            </tbody>
        </table>


    </div>

    <!-- JavaScript for animations -->
    <script type="text/javascript">
        function animateCounter(elementId, finalValue, duration = 1000) {
            const element = document.getElementById(elementId);
            if (!element) return;
            
            const startValue = parseInt(element.innerText) || 0;
            const increment = finalValue / (duration / 16);
            let current = startValue;
            
            const timer = setInterval(() => {
                current += increment;
                if (current >= finalValue) {
                    current = finalValue;
                    clearInterval(timer);
                }
                element.innerText = Math.round(current);
            }, 16);
        }
        
     
        window.onload = function() {
            
            // animateCounter('<%= lblTotalProducts.ClientID %>', 156);
            // animateCounter('<%= lblLowStock.ClientID %>', 8);
        };
    </script>

</asp:Content>
