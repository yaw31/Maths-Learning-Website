<%@ Page Title="Progress Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="ProgressDetails.aspx.cs" Inherits="webassign1.ProgressDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Header -->
    <div class="progress-header text-center text-white p-4 rounded shadow-sm mb-5">
        <h1 class="fw-bold mb-2">
            <i class="fa-solid fa-chart-line me-2"></i> Progress Report for
            <asp:Label ID="lblStudentName" runat="server" Text="[Student Name]" />
        </h1>
        <p class="lead mb-0">Detailed performance summary across all enrolled modules.</p>
    </div>

    <!-- Export and Messages -->
    <div class="d-flex justify-content-between align-items-center mb-3 flex-wrap gap-2">
        <asp:Button ID="btnExportExcel" runat="server" Text="📊 Export to Excel"
            OnClick="btnExportExcel_Click" CssClass="btn btn-wu-gee-primary fw-semibold shadow-sm" />
        <asp:Literal ID="litMessage" runat="server" />
    </div>

    <!-- Progress Table -->
    <div class="card shadow-sm border-0 rounded-4">
        <div class="card-header bg-gradient-teal text-white py-3 rounded-top-4">
            <h4 class="mb-0"><i class="fa-solid fa-book-open me-2"></i> Module Progress Overview</h4>
        </div>
        <div class="card-body bg-light">
            <asp:GridView ID="gvModuleProgress" runat="server"
                AutoGenerateColumns="False"
                CssClass="table table-hover align-middle rounded overflow-hidden shadow-sm"
                AllowPaging="True"
                PageSize="10">
                
                <HeaderStyle CssClass="bg-wu-gee-teal text-white fw-semibold" />
                <AlternatingRowStyle CssClass="bg-light" />
                <RowStyle CssClass="align-middle" />
                <PagerStyle CssClass="pagination-container" HorizontalAlign="Center" />

                <Columns>
                    <asp:BoundField DataField="ModuleName" HeaderText="Module Name" ItemStyle-Width="30%" />
                    <asp:BoundField DataField="TargetAudience" HeaderText="Level" ItemStyle-Width="10%" />
                    <asp:BoundField DataField="ProgressPercent" HeaderText="Completion (%)" ItemStyle-Width="15%" />
                    <asp:BoundField DataField="Score" HeaderText="Score" SortExpression="Score" ItemStyle-Width="15%" />
                    <asp:BoundField DataField="TimeSpentMinutes" HeaderText="Time Spent (Min)" ItemStyle-Width="15%" />

                    <asp:TemplateField HeaderText="Status" ItemStyle-Width="15%">
                        <ItemTemplate>
                            <span class='badge rounded-pill fw-semibold px-3 py-2
                                <%# GetStatusClass(Eval("ProgressPercent")) %>'>
                                <%# GetStatusText(Eval("ProgressPercent")) %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>

                <EmptyDataTemplate>
                    <div class="alert alert-info text-center m-3">
                        No progress records available for this student.
                    </div>
                </EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
    <div class="mt-5 text-end">
        <p class="mt-4 t">
            <asp:HyperLink ID="lnkBack" runat="server" CssClass="btn btn-outline-secondary">← Back to Dashboard</asp:HyperLink>
        </p>
        </div>


    <style>
        .progress-header {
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
            background-color: rgba(30, 132, 127, 0.06);
        }

        .badge.low-progress {
            background-color: #f8d7da;
            color: #b02a37;
        }

        .badge.medium-progress {
            background-color: #fff3cd;
            color: #856404;
        }

        .badge.high-progress {
            background-color: #d4edda;
            color: #155724;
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
