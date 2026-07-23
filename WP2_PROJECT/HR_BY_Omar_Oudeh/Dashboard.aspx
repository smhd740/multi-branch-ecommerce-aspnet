<%@ Page Title="HR Dashboard" Language="C#" MasterPageFile="HR.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="WP2_PROJECT.HR_BY_Omar_Oudeh.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    HR Dashboard - Employee Management
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <style>
        /* Page Header */
        .dashboard-header {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 40px;
            border-radius: 15px;
            margin-bottom: 40px;
            box-shadow: 0 10px 30px rgba(102, 126, 234, 0.2);
            position: relative;
            overflow: hidden;
        }

        .dashboard-header::before {
            content: '';
            position: absolute;
            top: -50%;
            right: -10%;
            width: 300px;
            height: 300px;
            background: radial-gradient(circle, rgba(255,255,255,0.1) 0%, transparent 70%);
            border-radius: 50%;
        }

        .dashboard-header h1 {
            font-size: 2.2em;
            font-weight: 700;
            margin-bottom: 8px;
            position: relative;
            z-index: 1;
        }

        .dashboard-header p {
            opacity: 0.95;
            font-size: 1.1em;
            position: relative;
            z-index: 1;
        }

        /* Stats Cards */
        .stats-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
            gap: 25px;
            margin-bottom: 40px;
        }

        .stat-card {
            background: white;
            padding: 30px;
            border-radius: 15px;
            box-shadow: 0 5px 20px rgba(0, 0, 0, 0.05);
            transition: all 0.3s ease;
            border-left: 5px solid #667eea;
            position: relative;
            overflow: hidden;
        }

        .stat-card::before {
            content: '';
            position: absolute;
            top: 0;
            right: 0;
            width: 100px;
            height: 100px;
            background: linear-gradient(135deg, rgba(102, 126, 234, 0.05) 0%, transparent 100%);
            border-radius: 50%;
            transform: translate(30%, -30%);
        }

        .stat-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 10px 30px rgba(102, 126, 234, 0.15);
        }

        .stat-card:nth-child(1) {
            border-left-color: #667eea;
        }

        .stat-card:nth-child(2) {
            border-left-color: #f093fb;
        }

        .stat-card:nth-child(3) {
            border-left-color: #4facfe;
        }

        .stat-card:nth-child(4) {
            border-left-color: #43e97b;
        }

        .stat-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 15px;
        }

        .stat-icon {
            font-size: 2.5em;
            opacity: 0.8;
        }

        .stat-card h3 {
            font-size: 0.9em;
            color: #718096;
            margin-bottom: 10px;
            text-transform: uppercase;
            letter-spacing: 1px;
            font-weight: 600;
        }

        .stat-card .number {
            font-size: 2.8em;
            font-weight: 700;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            -webkit-background-clip: text;
            -webkit-text-fill-color: transparent;
            background-clip: text;
            margin-bottom: 10px;
        }

        .stat-card .description {
            font-size: 0.85em;
            color: #a0aec0;
        }

        /* Section Title */
        .section-title {
            font-size: 1.6em;
            font-weight: 700;
            color: #2d3748;
            margin-bottom: 25px;
            display: flex;
            align-items: center;
            gap: 12px;
        }

        .section-title::before {
            content: '';
            width: 5px;
            height: 35px;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            border-radius: 3px;
        }

        /* Quick Actions */
        .actions-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
            gap: 25px;
            margin-bottom: 40px;
        }

        .action-card {
            background: white;
            padding: 30px;
            border-radius: 15px;
            box-shadow: 0 5px 20px rgba(0, 0, 0, 0.05);
            transition: all 0.3s ease;
            cursor: pointer;
            text-decoration: none;
            color: inherit;
            display: block;
            position: relative;
            overflow: hidden;
        }

        .action-card::before {
            content: '';
            position: absolute;
            top: 0;
            left: 0;
            right: 0;
            height: 5px;
            background: linear-gradient(90deg, #667eea 0%, #764ba2 100%);
            transform: scaleX(0);
            transition: transform 0.3s ease;
        }

        .action-card:hover::before {
            transform: scaleX(1);
        }

        .action-card:hover {
            transform: translateY(-8px);
            box-shadow: 0 15px 40px rgba(102, 126, 234, 0.2);
        }

        .action-icon {
            width: 65px;
            height: 65px;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            border-radius: 15px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 2em;
            color: white;
            margin-bottom: 20px;
            box-shadow: 0 5px 15px rgba(102, 126, 234, 0.3);
            transition: all 0.3s ease;
        }

        .action-card:hover .action-icon {
            transform: scale(1.1) rotate(5deg);
        }

        .action-card h3 {
            font-size: 1.25em;
            color: #2d3748;
            margin-bottom: 12px;
            font-weight: 700;
        }

        .action-card p {
            font-size: 0.9em;
            color: #718096;
            line-height: 1.6;
        }

        /* Recent Activity */
        .activity-section {
            background: white;
            padding: 35px;
            border-radius: 15px;
            box-shadow: 0 5px 20px rgba(0, 0, 0, 0.05);
        }

        .activity-list {
            list-style: none;
        }

        .activity-item {
            padding: 18px 0;
            border-bottom: 1px solid #e2e8f0;
            display: flex;
            align-items: center;
            gap: 18px;
            transition: all 0.3s ease;
        }

        .activity-item:hover {
            background: #f7fafc;
            padding-left: 10px;
            border-radius: 8px;
        }

        .activity-item:last-child {
            border-bottom: none;
        }

        .activity-icon {
            width: 45px;
            height: 45px;
            background: linear-gradient(135deg, #f0f4ff 0%, #e9ecff 100%);
            border-radius: 12px;
            display: flex;
            align-items: center;
            justify-content: center;
            color: #667eea;
            font-size: 1.3em;
            flex-shrink: 0;
        }

        .activity-content {
            flex: 1;
        }

        .activity-text {
            color: #2d3748;
            font-size: 0.95em;
            margin-bottom: 5px;
            font-weight: 500;
        }

        .activity-time {
            color: #a0aec0;
            font-size: 0.8em;
        }

        /* Empty State */
        .empty-state {
            text-align: center;
            padding: 50px 20px;
            color: #a0aec0;
        }

        .empty-state-icon {
            font-size: 4em;
            margin-bottom: 15px;
            opacity: 0.5;
        }

        .empty-state p {
            font-size: 1.1em;
        }

        @media (max-width: 768px) {
            .dashboard-header {
                padding: 30px 25px;
            }

            .dashboard-header h1 {
                font-size: 1.8em;
            }

            .stats-grid {
                grid-template-columns: 1fr;
            }

            .actions-grid {
                grid-template-columns: 1fr;
            }

            .section-title {
                font-size: 1.3em;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Dashboard Header -->
    <div class="dashboard-header">
        <h1>Welcome to HR Dashboard</h1>
        <p>Manage your employees, departments, and human resources efficiently</p>
    </div>

    <!-- Statistics Cards -->
    <div class="stats-grid">
        <div class="stat-card">
            <div class="stat-header">
                <div>
                    <h3>Total Employees</h3>
                    <div class="number">
                        <asp:Label ID="lblTotalEmployees" runat="server" Text="0"></asp:Label>
                    </div>
                    <div class="description">Active employees in system</div>
                </div>
                <div class="stat-icon">👥</div>
            </div>
        </div>

        <div class="stat-card">
            <div class="stat-header">
                <div>
                    <h3>Departments</h3>
                    <div class="number">
                        <asp:Label ID="lblTotalDepartments" runat="server" Text="0"></asp:Label>
                    </div>
                    <div class="description">Total departments</div>
                </div>
                <div class="stat-icon">🏢</div>
            </div>
        </div>

        <div class="stat-card">
            <div class="stat-header">
                <div>
                    <h3>New This Month</h3>
                    <div class="number">
                        <asp:Label ID="lblNewEmployees" runat="server" Text="0"></asp:Label>
                    </div>
                    <div class="description">Newly hired employees</div>
                </div>
                <div class="stat-icon">✨</div>
            </div>
        </div>

        <div class="stat-card">
            <div class="stat-header">
                <div>
                    <h3>On Leave</h3>
                    <div class="number">
                        <asp:Label ID="lblOnLeave" runat="server" Text="0"></asp:Label>
                    </div>
                    <div class="description">Employees on leave</div>
                </div>
                <div class="stat-icon">🏖️</div>
            </div>
        </div>
    </div>

    <!-- Quick Actions -->
    <h2 class="section-title">Quick Actions</h2>
    <div class="actions-grid">
        <a href="EmployeeRegister.aspx" class="action-card">
            <div class="action-icon">👤</div>
            <h3>Register Employee</h3>
            <p>Add new employee information with personal details and photo</p>
        </a>

        <a href="ViewEmployees.aspx" class="action-card">
            <div class="action-icon">📋</div>
            <h3>View Employees</h3>
            <p>Search and view all employee records with filters</p>
        </a>

        <a href="DepartmentManagement.aspx" class="action-card" id="actionDepartments" runat="server">
            <div class="action-icon">🏢</div>
            <h3>Manage Departments</h3>
            <p>Add, edit departments and assign employees</p>
        </a>

        <a href="EmployeeStatus.aspx" class="action-card" id="actionEmployeeStatus" runat="server">
            <div class="action-icon">📊</div>
            <h3>Employee Status</h3>
            <p>Update employee status (Active, Resigned, Leave, etc.)</p>
        </a>

        <a href="RoleManagement.aspx" class="action-card" id="actionRoleManagement" runat="server">
            <div class="action-icon">🎯</div>
            <h3>Manage Roles</h3>
            <p>Define and assign employee roles and positions</p>
        </a>
        <a href="AssignEmployeeDepartment.aspx" class="action-card" id="actionAssignEmployeeDepartment" runat="server">
            <div class="action-icon">🏢</div>
            <h3>Assign Department & Role</h3>
            <p>assign employee in department , role and position</p>
        </a>

    </div>

    <!-- Recent Activity -->
    <h2 class="section-title">Recent Activity</h2>
    <div class="activity-section">
        <asp:Repeater ID="rptRecentActivity" runat="server">
            <ItemTemplate>
                <ul class="activity-list">
                    <li class="activity-item">
                        <div class="activity-icon">📌</div>
                        <div class="activity-content">
                            <div class="activity-text">New User: <%# Eval("EmployeeName") %></div>
                            <div class="activity-time">Department: <%# Eval("Department") %></div>
                        </div>
                    </li>
                </ul>
            </ItemTemplate>
        </asp:Repeater>
        
        <!-- Empty State (if no activities) -->
        <div class="empty-state" id="emptyState" runat="server" visible="false">
            <div class="empty-state-icon">📭</div>
            <p>No recent activity to display</p>
        </div>
    </div>
</asp:Content>