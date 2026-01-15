<%@ Page Title="Competition Manager" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="CompetitionManager.aspx.cs" Inherits="webassign1.CompetitionManager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="admin-header text-center text-white p-4 rounded shadow-sm mb-5">
        <h1 class="fw-bold mb-2"><i class="fa-solid fa-flag-checkered me-2"></i>Competition Manager</h1>
        <p class="lead mb-0">Create and manage time-bound competitions for students.</p>
    </div>

    <!-- Create New Competition -->
    <div class="card shadow-sm mb-5 border-0 rounded-4">
        <div class="card-header bg-gradient-teal text-white py-3 rounded-top-4">
            <h4 class="mb-0"><i class="fa-solid fa-plus-circle me-2"></i>Create New Competition</h4>
        </div>

        <div class="card-body bg-light">
            <asp:Literal ID="litMessage" runat="server" />

            <div class="row g-3">
                <div class="col-md-12">
                    <asp:Label runat="server" Text="Competition Title" CssClass="form-label fw-semibold" />
                    <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control border-teal shadow-sm" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTitle" ErrorMessage="Title is required." ForeColor="Red" ValidationGroup="NewComp" />
                </div>

                <div class="col-md-12">
                    <asp:Label runat="server" Text="Description" CssClass="form-label fw-semibold" />
                    <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control border-teal shadow-sm" />
                </div>

                <div class="col-md-4">
                    <asp:Label runat="server" Text="Start Date & Time" CssClass="form-label fw-semibold" />
                    <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control border-teal shadow-sm" TextMode="DateTimeLocal" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtStartDate" ErrorMessage="Start Date is required." ForeColor="Red" ValidationGroup="NewComp" />
                </div>

                <div class="col-md-4">
                    <asp:Label runat="server" Text="End Date & Time" CssClass="form-label fw-semibold" />
                    <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control border-teal shadow-sm" TextMode="DateTimeLocal" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEndDate" ErrorMessage="End Date is required." ForeColor="Red" ValidationGroup="NewComp" />
                </div>

                <div class="col-md-4">
                    <asp:Label runat="server" Text="Duration (Minutes)" CssClass="form-label fw-semibold" />
                    <asp:TextBox ID="txtDuration" runat="server" TextMode="Number" CssClass="form-control border-teal shadow-sm" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtDuration" ErrorMessage="Duration is required." ForeColor="Red" ValidationGroup="NewComp" />
                </div>

                <div class="col-12 text-end">
                    <asp:Button ID="btnCreateCompetition" runat="server" Text="Create Competition"
                        OnClick="btnCreateCompetition_Click"
                        CssClass="btn btn-wu-gee-primary px-4 py-2"
                        ValidationGroup="NewComp" />
                </div>
            </div>
        </div>
    </div>

    <!-- Competitions Table -->
    <div class="table-section mt-5">
        <h2 class="text-wu-gee-dark-blue mb-3"><i class="fa-solid fa-trophy me-2"></i>Active & Upcoming Competitions</h2>

        <asp:GridView ID="gvCompetitions" runat="server"
            AutoGenerateColumns="False"
            DataKeyNames="CompetitionID"
            CssClass="table table-hover align-middle shadow-sm rounded overflow-hidden"
            OnRowDeleting="gvCompetitions_RowDeleting">

            <HeaderStyle CssClass="bg-wu-gee-teal text-white fw-semibold" />
            <AlternatingRowStyle CssClass="bg-light" />

            <Columns>
                <asp:BoundField DataField="Title" HeaderText="Title" />
                <asp:BoundField DataField="StartDate" HeaderText="Starts" DataFormatString="{0:g}" />
                <asp:BoundField DataField="EndDate" HeaderText="Ends" DataFormatString="{0:g}" />
                <asp:BoundField DataField="DurationMinutes" HeaderText="Duration (Min)" />

                <asp:TemplateField HeaderText="Manage" ItemStyle-Width="160px">
                    <ItemTemplate>
                        <a href='CompetitionQuestionManager.aspx?CompetitionID=<%# Eval("CompetitionID") %>'
                           class="btn btn-sm btn-outline-wu-gee-primary me-2">
                           <i class="fa-solid fa-pen-to-square me-1"></i>Manage Questions
                        </a>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:CommandField ShowDeleteButton="True" ItemStyle-Width="100px" />
            </Columns>
        </asp:GridView>
    </div>

    <div class="mt-5 text-end">
        <a href="AdminDashboard.aspx" class="btn btn-outline-secondary">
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

        .border-teal {
            border: 1px solid #3bba9c !important;
        }

        .table-hover tbody tr:hover {
            background-color: rgba(30, 132, 127, 0.05);
        }

        .table {
            border-radius: 10px;
            overflow: hidden;
        }
    </style>
</asp:Content>
