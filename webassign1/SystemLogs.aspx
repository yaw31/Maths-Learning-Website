<%@ Page Title="System Logs" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="SystemLogs.aspx.cs" Inherits="webassign1.SystemLogs" %>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Header -->
    <div class="admin-header text-center text-white p-4 rounded shadow-sm mb-5">
        <h1 class="fw-bold mb-2"><i class="fa-solid fa-clipboard-list me-2"></i>System Activity & Error Logs</h1>
        <p class="lead mb-0">Monitor recent system events, login activities, and administrative changes.</p>
    </div>

    <!-- Message -->
    <asp:Literal ID="litMessage" runat="server" />

    <!-- Logs Table -->
    <div class="card shadow-sm border-0 rounded-4">
        <div class="card-header bg-gradient-teal text-white py-3 rounded-top-4">
            <h4 class="mb-0"><i class="fa-solid fa-database me-2"></i>Recent System Logs</h4>
        </div>

        <div class="card-body bg-light">
            <asp:Button ID="btnExportExcel" runat="server" Text="Export All to Excel" 
                 OnClick="btnExportExcel_Click" CssClass="btn btn-wu-gee-primary fw-semibold shadow-sm" />
            <asp:GridView ID="gvSystemLogs" runat="server"
                AutoGenerateColumns="False"
                CssClass="table table-hover align-middle shadow-sm rounded overflow-hidden"
                AllowPaging="True"
                PageSize="20"
                OnPageIndexChanging="gvSystemLogs_PageIndexChanging">

                <HeaderStyle CssClass="bg-wu-gee-teal text-white fw-semibold" />
                <AlternatingRowStyle CssClass="bg-light" />
                <PagerStyle CssClass="pagination-container" HorizontalAlign="Center" />

                <Columns>
                    <asp:BoundField DataField="EventTimestamp" HeaderText="Timestamp"
                        DataFormatString="{0:MM/dd/yyyy HH:mm:ss}" ItemStyle-Width="180px" />
                    <asp:BoundField DataField="EventType" HeaderText="Type" ItemStyle-Width="140px" />
                    <asp:BoundField DataField="SourcePage" HeaderText="Source" ItemStyle-Width="180px" />
                    <asp:BoundField DataField="Username" HeaderText="User/Account" ItemStyle-Width="160px" />
                    <asp:BoundField DataField="Message" HeaderText="Details" />
                </Columns>

                <EmptyDataTemplate>
                    <div class="alert alert-info text-center m-3">No system logs available.</div>
                </EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>

    <div class="mt-4 text-end">
        <a href="AdminDashboard.aspx" class="btn btn-outline-secondary px-4">
            <i class="fa-solid fa-arrow-left me-2"></i>Back to Dashboard
        </a>
    </div>

    <!-- Styling -->
    <style>
        .admin-header {
            background: linear-gradient(135deg, #1c3144, #1e847f);
            border-radius: 20px;
        }

        .bg-gradient-teal {
            background: linear-gradient(90deg, #1e847f, #3bba9c);
        }

        .table {
            border-radius: 10px;
            overflow: hidden;
        }

        .table-hover tbody tr:hover {
            background-color: rgba(30, 132, 127, 0.05);
        }

        .pagination-container a, .pagination-container span {
            margin: 0 4px;
            color: #1e847f !important;
        }

        .pagination-container a:hover {
            color: #176d68 !important;
        }
    </style>

</asp:Content>
