<%@ Page Title="Leaderboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Leaderboard.aspx.cs" Inherits="webassign1.Leaderboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-5">
        <h1 class="mb-4 text-wu-gee-dark-blue text-center fw-bold">🏆 Secondary Student Leaderboard</h1>
        <p class="lead text-center text-muted">See how you rank against other students based on your activity and achievements!</p>

        <!-- Rank Calculation Explanation -->
        <div class="alert alert-info shadow-sm" role="alert">
            <h5 class="alert-heading">How is Rank Calculated?</h5>
            <p class="mb-0">Your Total Points are calculated with this formula:
            <br />
            <strong>(Current Streak Days × 10 Points) + (Total Achievements × 50 Points)</strong>
            </p>
        </div>

        <!-- Message Box -->
        <asp:Literal ID="litMessage" runat="server" />

        <!-- Leaderboard Table -->
        <div class="card shadow-sm">
            <div class="card-body">
                <asp:GridView ID="gvLeaderboard" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table table-striped table-bordered table-hover leaderboard-table"
                    EmptyDataText="The leaderboard is currently empty.">
                    
                    <Columns>
                        <asp:BoundField DataField="Rank" HeaderText="#" ItemStyle-Width="5%" />
                        <asp:BoundField DataField="StudentName" HeaderText="Student" />
                        <asp:BoundField DataField="CurrentStreak" HeaderText="🔥 Streak" ItemStyle-Width="10%" />
                        <asp:BoundField DataField="AchievementCount" HeaderText="🏆 Achievements" ItemStyle-Width="15%" />
                        <asp:BoundField DataField="TotalPoints" HeaderText="Total Points" ItemStyle-Width="15%" />
                    </Columns>

                    <HeaderStyle CssClass="bg-light" />
                </asp:GridView>
            </div>
        </div>
    </div>

    <!-- Custom Styles -->
    <style>
        /* Overall page */
        .container {
            max-width: 1200px;
            margin: 0 auto;
        }

        /* Leaderboard Title */
        .fw-bold {
            font-weight: 700;
        }

        .text-wu-gee-dark-blue {
            color: #1c3144;
        }

        /* Leaderboard Table */
        .leaderboard-table th {
            background-color: #f8f9fa;
            color: #1e847f;
            text-align: center;
            font-size: 1.1rem;
        }

        .leaderboard-table td {
            text-align: center;
            font-size: 1.1rem;
            padding: 1rem;
        }

        .leaderboard-table tr:hover {
            background-color: #e6f7f6;
            cursor: pointer;
            transform: scale(1.02);
            transition: all 0.2s ease;
        }

        /* Achievements and Streak columns */
        .leaderboard-table td:nth-child(3), .leaderboard-table td:nth-child(4) {
            font-weight: 600;
            color: #1e847f;
        }

        /* Dynamic badge styles */
        .badge {
            padding: 0.5rem 1rem;
            font-size: 0.85rem;
            border-radius: 50px;
            font-weight: 600;
        }

        .alert-heading {
            font-size: 1.2rem;
            font-weight: 600;
        }

        /* Row highlight on hover */
        .leaderboard-table tr:hover {
            background-color: #f0f8ff;
            transition: background-color 0.3s ease-in-out;
        }

        /* Message Box */
        .alert-info {
            background-color: #d1ecf1;
            border-color: #bee5eb;
        }
    </style>
</asp:Content>

