<%@ Page Title="WuGee Admin Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="webassign1.AdminDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- HEADER SECTION -->
    <div class="admin-header text-center py-4 mb-4 shadow-sm rounded">
        <h1 class="fw-bold text-white mb-2">WuGee Administrator Dashboard</h1>
        <p class="lead mb-0 text-light">
            Welcome, <asp:Label ID="lblAdminName" runat="server" Text="Admin User"></asp:Label> 👋<br />
            Manage learning content, users, and system policies efficiently.
        </p>
    </div>

    <!-- NAVIGATION TABS -->
    <ul class="nav nav-tabs border-0 mb-4 justify-content-center" id="adminTabs" role="tablist">
        <li class="nav-item" role="presentation" runat="server" id="liContentTab">
            <button class="nav-link active fw-semibold px-4 py-2 rounded-pill" id="content-tab" data-bs-toggle="tab" data-bs-target="#content" type="button" role="tab">
                <i class="fa-solid fa-layer-group me-2"></i> Content Management
            </button>
        </li>
        <li class="nav-item" role="presentation" runat="server" id="liSystemTab">
            <button class="nav-link active fw-semibold px-4 py-2 rounded-pill" id="system-tab" data-bs-toggle="tab" data-bs-target="#system" type="button" role="tab">
                <i class="fa-solid fa-gear me-2"></i> System & User Management
            </button>
        </li>
    </ul>

    <!-- TAB CONTENT -->
    <div class="tab-content pt-3" id="adminTabsContent">

        <!-- CONTENT MANAGEMENT TAB -->
        <asp:Panel ID="pnlContentAdmin" runat="server" CssClass="tab-pane fade show active" role="tabpanel">
            <div class="text-center mb-4">
                <h3 class="text-wu-gee-teal fw-bold"><i class="fa-solid fa-cubes me-2"></i>Content, Questions & Achievements</h3>
                <p class="text-muted">Manage and update all learning materials across WuGee Math.</p>
            </div>

            <div class="row g-4">
                <!-- MODULES -->
                <div class="col-md-3">
                    <div class="admin-card card p-3 shadow-sm h-100 text-center">
                        <div class="admin-icon bg-gradient-primary mx-auto mb-3">
                            <i class="fa-solid fa-book-open"></i>
                        </div>
                        <h5>Modules & Topics</h5>
                        <p class="text-muted small">Add, edit, and restructure modules.</p>
                        <asp:Button ID="btnManageModules" runat="server" Text="Manage Modules" 
                            OnClick="btnManageModules_Click" CssClass="btn btn-outline-wu-gee-primary btn-sm" />
                    </div>
                </div>

                <!-- QUESTIONS -->
                <div class="col-md-3">
                    <div class="admin-card card p-3 shadow-sm h-100 text-center">
                        <div class="admin-icon bg-gradient-primary mx-auto mb-3">
                            <i class="fa-solid fa-question-circle"></i>
                        </div>
                        <h5>Question Bank</h5>
                        <p class="text-muted small">Manage MCQs and problem questions.</p>
                        <asp:Button ID="btnManageQuestions" runat="server" Text="Question Manager" 
                            OnClick="btnManageQuestions_Click" CssClass="btn btn-outline-wu-gee-primary btn-sm" />
                    </div>
                </div>

                <!-- ACHIEVEMENTS -->
                <div class="col-md-3">
                    <div class="admin-card card p-3 shadow-sm h-100 text-center">
                        <div class="admin-icon bg-gradient-primary mx-auto mb-3">
                            <i class="fa-solid fa-trophy"></i>
                        </div>
                        <h5>Achievements</h5>
                        <p class="text-muted small">Define and manage gamified badges.</p>
                        <asp:Button ID="btnManageAchievements" runat="server" Text="Achievement Manager" 
                            OnClick="btnManageAchievements_Click" CssClass="btn btn-outline-wu-gee-primary btn-sm" />
                    </div>
                </div>

                <!-- COMPETITIONS -->
                <div class="col-md-3">
                    <div class="admin-card card p-3 shadow-sm h-100 text-center">
                        <div class="admin-icon bg-gradient-primary mx-auto mb-3">
                            <i class="fa-solid fa-medal"></i>
                        </div>
                        <h5>Competitions</h5>
                        <p class="text-muted small">Manage time-based student challenges.</p>
                        <asp:Button ID="btnManageCompetitions" runat="server" 
                            Text="Competition Manager" OnClick="btnManageCompetitions_Click" 
                            CssClass="btn btn-outline-wu-gee-primary btn-sm" />
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- SYSTEM & USER MANAGEMENT TAB -->
        <asp:Panel ID="pnlSystemAdmin" runat="server" CssClass="tab-pane fade" role="tabpanel">
            <div class="text-center mb-4">
                <h3 class="text-wu-gee-teal fw-bold"><i class="fa-solid fa-users-gear me-2"></i>User & Security Management</h3>
                <p class="text-muted">Control system access, view logs, and manage global settings.</p>
            </div>

            <div class="row g-4">
                <!-- USER MANAGER -->
                <div class="col-md-4">
                    <div class="admin-card card p-3 shadow-sm h-100 text-center">
                        <div class="admin-icon bg-gradient-secondary mx-auto mb-3">
                            <i class="fa-solid fa-user-shield"></i>
                        </div>
                        <h5>User Accounts & Roles</h5>
                        <p class="text-muted small">Create, update, suspend or delete accounts.</p>
                        <asp:Button ID="btnManageUsers" runat="server" Text="User Manager" 
                            OnClick="btnManageUsers_Click" CssClass="btn btn-outline-wu-gee-primary btn-sm" />
                    </div>
                </div>

                <!-- LOGS -->
                <div class="col-md-4">
                    <div class="admin-card card p-3 shadow-sm h-100 text-center">
                        <div class="admin-icon bg-gradient-secondary mx-auto mb-3">
                            <i class="fa-solid fa-clipboard-list"></i>
                        </div>
                        <h5>System Logs</h5>
                        <p class="text-muted small">View user activity, error logs, and performance metrics.</p>
                        <asp:Button ID="btnViewLogs" runat="server" Text="View Logs" 
                            OnClick="btnViewLogs_Click" CssClass="btn btn-outline-wu-gee-primary btn-sm" />
                    </div>
                </div>

                <!-- SETTINGS -->
                <div class="col-md-4">
                    <div class="admin-card card p-3 shadow-sm h-100 text-center">
                        <div class="admin-icon bg-gradient-secondary mx-auto mb-3">
                            <i class="fa-solid fa-gears"></i>
                        </div>
                        <h5>System Settings</h5>
                        <p class="text-muted small">Adjust security policies and global announcements.</p>
                        <asp:Button ID="btnSystemSettings" runat="server" Text="System Settings" 
                            OnClick="btnSystemSettings_Click" CssClass="btn btn-outline-wu-gee-primary btn-sm" />
                    </div>
                </div>
            </div>
        </asp:Panel>
    </div>


    <style>
        .admin-header {
            background: linear-gradient(135deg, #1c3144, #1e847f);
            border-radius: 20px;
        }
        .admin-card {
            display: flex;
            flex-direction: column;
            justify-content: space-between;
            text-align: center;
            min-height: 270px; 
        }
        .admin-card .btn {
            width: 80%;
            margin: 0 auto;
            border-radius: 8px;
            font-weight: 600;
            transition: all 0.2s ease-in-out;
        }
        .admin-card .btn:hover {
            transform: translateY(-2px);
            box-shadow: 0 4px 10px rgba(0,0,0,0.1);
        }
        .nav-tabs .nav-link {
            color: #1c3144;
            background-color: #f8fafc;
            border: 1px solid #dee2e6;
            margin: 0 5px;
            transition: all 0.3s ease;
        }
        .nav-tabs .nav-link.active {
            background: linear-gradient(135deg, #1e847f, #3bba9c);
            color: #fff !important;
            border: none;
            box-shadow: 0 3px 10px rgba(30,132,127,0.3);
        }
        .nav-tabs .nav-link:hover {
            transform: translateY(-2px);
        }
        .admin-card {
            border: none;
            border-radius: 15px;
            transition: transform 0.3s ease, box-shadow 0.3s ease;
        }
        .admin-card:hover {
            transform: translateY(-6px);
            box-shadow: 0 12px 24px rgba(0,0,0,0.12);
        }
        .admin-icon {
            width: 60px;
            height: 60px;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 1.5rem;
            color: #fff;
        }
        .bg-gradient-primary {
            background: linear-gradient(135deg, #1e847f, #3bba9c);
        }
        .bg-gradient-secondary {
            background: linear-gradient(135deg, #6f7bf7, #3e4cb8);
        }
    </style>

</asp:Content>
