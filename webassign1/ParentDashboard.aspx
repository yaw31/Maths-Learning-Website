<%@ Page Title="Parent Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ParentDashboard.aspx.cs" Inherits="webassign1.ParentDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<!-- HEADER -->
<div class="dashboard-header text-center p-4 mb-4 text-white rounded shadow-sm">
    <h1 class="fw-bold mb-2">My Child's Learning Journey 📘</h1>
    <p class="lead mb-0">Welcome, <asp:Label ID="lblParentName" runat="server" Text="Parent Name"></asp:Label>.  
    Track your child’s growth, streaks, and learning achievements.</p>
</div>

<!-- LINK BUTTON -->
<div class="text-end mb-4">
    <a href="ParentLink.aspx" class="btn btn-outline-wu-gee-primary shadow-sm">
        <i class="fas fa-link me-1"></i> Link Another Student Account
    </a>
</div>

<!-- CHILD PROGRESS CARDS -->
<asp:Repeater ID="rptChildren" runat="server" OnItemDataBound="rptChildren_ItemDataBound" OnItemCommand="rptChildren_ItemCommand">
    <ItemTemplate>
        <div class="card shadow-sm border-0 mb-4 child-card">
            <div class="card-header bg-gradient text-white d-flex justify-content-between align-items-center rounded-top">
                <h4 class="mb-0 text-black"><i class="fa-solid fa-child-reaching me-2"></i><%# Eval("StudentName") %></h4>
                <asp:LinkButton ID="btnRemove" runat="server" 
                    CommandName="Unlink" 
                    CommandArgument='<%# Eval("StudentUserID") %>'
                    CssClass="btn btn-sm btn-danger"
                    OnClientClick="return confirm('Are you sure you want to unlink this student?');">
                    <i class="fas fa-times me-1"></i> Unlink
                </asp:LinkButton>
            </div>

            <div class="card-body p-4">
                <div class="row align-items-center">
                    <!-- STREAK SECTION -->
                    <div class="col-md-4 text-center border-end">
                        <h6 class="text-muted text-uppercase small">Daily Streak</h6>
                        <h2 class='<%# GetStreakClass(Eval("StreakDays")) %> mb-0 fw-bold'>
                            <%# Eval("StreakDays") %> <span class="fs-5 fw-normal text-muted">days</span>
                        </h2>
                        <p class="small text-secondary mt-1"><%# Eval("StreakMessage") %></p>
                    </div>

                    <!-- PROGRESS TABLE -->
                    <div class="col-md-8 ps-md-4 mt-3 mt-md-0">
                        <h6 class="text-muted text-uppercase small mb-2">Progress Summary</h6>
                        <div class="table-responsive">
                            <table class="table table-borderless table-sm align-middle mb-0">
                                <tr>
                                    <td><i class="fa-solid fa-layer-group me-2 text-wu-gee-teal"></i>Modules Completed:</td>
                                    <td>
                                        <span class="badge bg-success px-3 py-2"><%# Eval("ModulesCompleted") %></span>
                                        <small class="text-muted"> / <%# Eval("TotalModules") %></small>
                                    </td>
                                </tr>
                                <tr>
                                    <td><i class="fa-solid fa-chart-pie me-2 text-wu-gee-teal"></i>Average Score:</td>
                                    <td><span class="badge bg-light text-dark fs-6 px-3"><%# Eval("AverageScore") %></span></td>
                                </tr>
                                <tr>
                                    <td><i class="fa-solid fa-clock me-2 text-wu-gee-teal"></i>Total Time Spent:</td>
                                    <td><span class="badge bg-info text-dark px-3"><%# Eval("TotalTimeSpent") %> mins</span></td>
                                </tr>
                                <tr>
                                    <td><i class="fa-solid fa-calendar-day me-2 text-wu-gee-teal"></i>Last Activity:</td>
                                    <td><%# Eval("LastActiveDate") %></td>
                                </tr>
                            </table>
                        </div>
                        <a href='ProgressDetails.aspx?childId=<%# Eval("StudentUserID") %>' class="btn btn-sm btn-outline-wu-gee-primary mt-3 float-end shadow-sm">
                            <i class="fa-solid fa-arrow-right me-1"></i> View Module Details
                        </a>
                    </div>
                </div>
            </div>
        </div>
    </ItemTemplate>
</asp:Repeater>

<!-- NO CHILDREN -->
<div runat="server" id="divNoChildren" class="alert alert-info mt-4 shadow-sm text-center" visible="false">
    <i class="fa-solid fa-circle-info me-2"></i>No student accounts are linked yet. Link your child’s WuGee account to view progress.
</div>

<style>
.dashboard-header {
    background: linear-gradient(135deg, #1e847f, #3bba9c);
    border-radius: 20px;
}
.child-card {
    transition: transform 0.3s ease, box-shadow 0.3s ease;
}
.child-card:hover {
    transform: translateY(-4px);
    box-shadow: 0 8px 18px rgba(0, 0, 0, 0.08);
}
.bg-gradient {
    background: linear-gradient(135deg, #1e847f, #3bba9c);
}
.table td {
    padding-top: 0.4rem;
    padding-bottom: 0.4rem;
}
.badge {
    border-radius: 8px;
    font-weight: 600;
}
</style>

</asp:Content>
