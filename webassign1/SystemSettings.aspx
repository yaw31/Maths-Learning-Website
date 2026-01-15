<%@ Page Title="System Settings" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="SystemSettings.aspx.cs" Inherits="webassign1.SystemSettings" %>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Header -->
    <div class="admin-header text-center text-white p-4 rounded shadow-sm mb-5">
        <h1 class="fw-bold mb-2">
            <i class="fa-solid fa-gear me-2"></i> Global System Configuration
        </h1>
        <p class="lead mb-0">Manage core security policies and platform-wide announcements.</p>
    </div>

    <!-- Message -->
    <asp:Literal ID="litMessage" runat="server" />

    <div class="row g-4 mb-5">
        <!-- Security Settings -->
        <div class="col-lg-6">
            <div class="card shadow-sm border-0 rounded-4 h-100">
                <div class="card-header bg-gradient-teal text-white fw-semibold py-3 rounded-top-4">
                    <i class="fas fa-shield-alt me-2"></i> Security Policies
                </div>
                <div class="card-body bg-light">
                    <div class="mb-4">
                        <label for="<%= txtTimeout.ClientID %>" class="form-label fw-semibold">
                            Session Timeout (minutes)
                        </label>
                        <asp:TextBox ID="txtTimeout" runat="server" Text="60" TextMode="Number"
                            CssClass="form-control d-inline-block fw-semibold text-center"
                            Style="max-width: 120px;" />
                        <div class="form-text text-muted mt-1">
                            Defines how long a user remains logged in while inactive.
                        </div>
                    </div>
                </div>
                <div class="card-footer text-end bg-white border-0 rounded-bottom-4">
                    <asp:Button ID="btnSaveSettings" runat="server" Text="Save Security Settings"
                        OnClick="btnSaveSettings_Click"
                        CssClass="btn btn-wu-gee-primary shadow-sm px-4 fw-semibold" />
                </div>
            </div>
        </div>

        <!-- Announcement Sender -->
        <div class="col-lg-6">
            <div class="card shadow-sm border-0 rounded-4 h-100">
                <div class="card-header bg-gradient-warning text-dark fw-semibold py-3 rounded-top-4">
                    <i class="fas fa-bullhorn me-2"></i> Send New Announcement
                </div>
                <div class="card-body bg-light">
                    <div class="mb-3">
                        <asp:Label runat="server" Text="Title" CssClass="form-label fw-bold" AssociatedControlID="txtAnnouncementTitle" />
                        <asp:TextBox ID="txtAnnouncementTitle" runat="server" CssClass="form-control" placeholder="Enter announcement title" />
                
                        <asp:RequiredFieldValidator ID="rfvTitle" runat="server" 
                            ControlToValidate="txtAnnouncementTitle"
                            ErrorMessage="Title is required." ForeColor="Red" 
                            ValidationGroup="SendAnnouncement" />
                    </div>
                    <div class="mb-3">
                        <asp:Label runat="server" Text="Message" CssClass="form-label fw-bold" AssociatedControlID="txtAnnouncementMessage" />
                        <asp:TextBox ID="txtAnnouncementMessage" runat="server" TextMode="MultiLine" Rows="4"
                            CssClass="form-control" placeholder="Write your announcement message here..." />
                
                        <asp:RequiredFieldValidator ID="rfvMessage" runat="server" 
                            ControlToValidate="txtAnnouncementMessage"
                            ErrorMessage="Message is required." ForeColor="Red" 
                            ValidationGroup="SendAnnouncement" />
                    </div>
                </div>
                <div class="card-footer bg-white border-0 rounded-bottom-4">
                    <asp:Button ID="btnSendAnnouncement" runat="server" Text="Send to All Users"
                        OnClick="btnSendAnnouncement_Click"
                        CssClass="btn btn-warning w-100 fw-semibold shadow-sm" 
                        ValidationGroup="SendAnnouncement" /> </div>
            </div>
        </div>
    </div>

    <hr class="my-5" />

    <!-- Announcement History -->
    <h2 class="mt-4 text-wu-gee-dark-blue fw-bold">
        <i class="fa-solid fa-clock-rotate-left me-2 text-wu-gee-teal"></i> Announcement History
    </h2>

    <asp:GridView ID="gvAnnouncements" runat="server"
        AutoGenerateColumns="False"
        DataKeyNames="AnnouncementID"
        CssClass="table table-hover table-striped align-middle rounded shadow-sm mt-3"
        OnRowDeleting="gvAnnouncements_RowDeleting">
        <HeaderStyle CssClass="bg-wu-gee-teal text-white fw-semibold" />
        <AlternatingRowStyle CssClass="bg-light" />
        <Columns>
            <asp:BoundField DataField="AnnouncementID" HeaderText="ID" ReadOnly="True" ItemStyle-Width="60px" />
            <asp:BoundField DataField="Title" HeaderText="Title" ItemStyle-Width="25%" />
            <asp:BoundField DataField="Message" HeaderText="Message" ItemStyle-Width="45%" />
            <asp:BoundField DataField="CreatedDate" HeaderText="Sent On" DataFormatString="{0:yyyy-MM-dd HH:mm}" ItemStyle-Width="20%" />
            <asp:CommandField ShowDeleteButton="True" ItemStyle-Width="100px" />
        </Columns>
        <EmptyDataTemplate>
            <div class="alert alert-info text-center m-3">No announcements have been made yet.</div>
        </EmptyDataTemplate>
    </asp:GridView>

    <div class="mt-5 text-end">
        <a href="AdminDashboard.aspx" class="btn btn-outline-secondary px-4">
            <i class="fa-solid fa-arrow-left me-2"></i>Back to Dashboard
        </a>
    </div>

    <style>
        .admin-header {
            background: linear-gradient(135deg, #1c3144, #1e847f);
            border-radius: 20px;
        }

        .bg-gradient-teal {
            background: linear-gradient(90deg, #1e847f, #3bba9c);
        }

        .bg-gradient-warning {
            background: linear-gradient(90deg, #ffcc00, #ffb347);
        }

        .card {
            transition: all 0.3s ease;
        }

        .card:hover {
            transform: translateY(-4px);
            box-shadow: 0 8px 18px rgba(0, 0, 0, 0.08);
        }

        .table {
            border-radius: 10px;
            overflow: hidden;
        }

        .table-hover tbody tr:hover {
            background-color: rgba(30, 132, 127, 0.05);
        }
    </style>

</asp:Content>
