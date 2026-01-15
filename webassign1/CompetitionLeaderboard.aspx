<%@ Page Title="Competition Leaderboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CompetitionLeaderboard.aspx.cs" Inherits="webassign1.CompetitionLeaderboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="text-center mb-5">
        <h1 class="fw-bold text-wu-gee-dark-blue">
            <i class="fa-solid fa-trophy me-2 text-warning"></i>
            <asp:Label ID="lblCompetitionTitle" runat="server" Text="..." />
        </h1>
        <p class="text-muted lead">Rankings by <strong>Score</strong> → <strong>Fastest Time</strong></p>
    </div>

    <asp:Literal ID="litMessage" runat="server" />

    <div class="table-responsive">
        <asp:GridView ID="gvLeaderboard" runat="server"
            AutoGenerateColumns="False"
            CssClass="table table-hover align-middle shadow-sm rounded overflow-hidden leaderboard-grid"
            HeaderStyle-CssClass="bg-wu-gee-teal text-white"
            AlternatingRowStyle-CssClass="bg-light">

            <Columns>
                
                <asp:TemplateField HeaderText="Rank" ItemStyle-Width="90px" ItemStyle-CssClass="text-center fw-bold">
                    <ItemTemplate>
                        <%# Container.DataItemIndex + 1 %>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Student">
                    <ItemTemplate>
                        <span class="fw-semibold text-wu-gee-dark-blue">
                            <%# Eval("StudentName") %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Score ( % )" ItemStyle-Width="120px">
                    <ItemTemplate>
                        <span class="badge bg-success px-3 py-2 fs-6">
                            <%# Eval("Score") %>%
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Time Taken" ItemStyle-Width="140px">
                    <ItemTemplate>
                        <span class="badge bg-secondary text-white px-3 py-2">
                            <%# Eval("FormattedTime") %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Completed On">
                    <ItemTemplate>
                        <span class="text-muted">
                            <%# Eval("DateCompleted", "{0:MMM dd, yyyy HH:mm}") %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>

            <EmptyDataTemplate>
                <div class="alert alert-info p-3 text-center">
                    No participants yet — be the first to enter the leaderboard!
                </div>
            </EmptyDataTemplate>
        </asp:GridView>
    </div>

    <div class="mt-4 text-end">
        <a href="Competitions.aspx" class="btn btn-outline-secondary">← Back to Competitions Hub</a>
    </div>

    
    <style>
        .leaderboard-grid td, 
        .leaderboard-grid th {
            padding: 14px !important;
        }

        .leaderboard-grid tr:hover {
            background-color: rgba(30, 132, 127, 0.07) !important;
        }

        .badge {
            border-radius: 12px;
        }
    </style>

</asp:Content>
