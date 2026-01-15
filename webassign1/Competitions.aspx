<%@ Page Title="Competitions" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Competitions.aspx.cs" Inherits="webassign1.Competitions" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Header -->
    <div class="competition-header text-center text-white p-4 rounded shadow-sm mb-5">
        <h1 class="fw-bold mb-2">
            🏆 Active Competitions
        </h1>
        <p class="lead mb-0">
            Test your math mastery and challenge students worldwide! Competitions are open for a limited time.
        </p>
    </div>

    <asp:Literal ID="litMessage" runat="server" />

    <!-- Competitions List -->
    <asp:Repeater ID="rptCompetitions" runat="server">
        <ItemTemplate>
            <div class="card competition-card mb-4 shadow-sm border-0">
                <div class="card-body p-4">
                    <div class="row align-items-center">
                        
                        <!-- Left: Info -->
                        <div class="col-md-8">
                            <h4 class="fw-bold text-wu-gee-teal mb-2">
                                <i class="fa-solid fa-trophy me-2 text-warning"></i>
                                <%# Eval("Title") %>
                            </h4>
                            <p class="card-text text-muted mb-3">
                                <%# Eval("Description") %>
                            </p>

                            <asp:Label runat="server"
                                Text='<%# (DateTime)Eval("EndDate") >= DateTime.Now ? "ACTIVE" : "ENDED" %>'
                                CssClass='<%# (DateTime)Eval("EndDate") >= DateTime.Now ? "badge bg-gradient-success px-3 py-2 shadow-sm" : "badge bg-gradient-secondary px-3 py-2" %>' />

                            <small class="text-muted ms-3">
                                <%# (DateTime)Eval("EndDate") >= DateTime.Now ? "Ends:" : "Ended on:" %>
                                <span class="fw-semibold"><%# Eval("EndDate", "{0:MMM dd, yyyy}") %></span>
                            </small>
                        </div>

                        <!-- Right: Buttons -->
                        <div class="col-md-4 text-end">
                            <asp:HyperLink ID="lnkStart" runat="server"
                                NavigateUrl='<%# "TakeCompetition.aspx?CompID=" + Eval("CompetitionID") %>'
                                CssClass="btn btn-lg btn-wu-gee-primary px-4 py-2"
                                Visible='<%# (DateTime)Eval("EndDate") >= DateTime.Now %>'>
                                <i class="fa-solid fa-play me-2"></i> Start Challenge
                            </asp:HyperLink>

                            <asp:HyperLink ID="lnkLeaderboard" runat="server"
                                NavigateUrl='<%# "CompetitionLeaderboard.aspx?CompID=" + Eval("CompetitionID") %>'
                                CssClass="btn btn-lg btn-outline-secondary px-4 py-2"
                                Visible='<%# (DateTime)Eval("EndDate") < DateTime.Now %>'>
                                <i class="fa-solid fa-ranking-star me-2"></i> View Leaderboard
                            </asp:HyperLink>
                        </div>
                    </div>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>

    <!-- No Competition Panel -->
    <asp:Panel ID="pnlNoCompetitions" runat="server" Visible="False">
        <div class="alert alert-info text-center mt-4">
            🚀 There are no active competitions right now. Check back soon for the next challenge!
        </div>
    </asp:Panel>


    <style>
        .competition-header {
            background: linear-gradient(135deg, #1c3144, #1e847f);
            border-radius: 20px;
        }

        .competition-card {
            border-radius: 16px;
            transition: all 0.3s ease;
            background-color: #ffffff;
        }

        .competition-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 10px 24px rgba(0, 0, 0, 0.12);
        }

        .btn-wu-gee-primary {
            background: linear-gradient(90deg, #1e847f, #3bba9c);
            color: #fff;
            border: none;
            border-radius: 10px;
            font-weight: 600;
            transition: 0.3s ease;
        }

        .btn-wu-gee-primary:hover {
            background: linear-gradient(90deg, #176d68, #2a9d8f);
            box-shadow: 0 6px 14px rgba(23, 109, 104, 0.3);
            transform: translateY(-2px);
        }

        .bg-gradient-success {
            background: linear-gradient(90deg, #2ecc71, #27ae60);
            color: #fff !important;
            font-weight: 600;
        }

        .bg-gradient-secondary {
            background: linear-gradient(90deg, #7f8c8d, #95a5a6);
            color: #fff !important;
            font-weight: 600;
        }

        .text-wu-gee-teal {
            color: #1e847f !important;
        }

        .card-text {
            font-size: 0.95rem;
        }
    </style>
</asp:Content>
