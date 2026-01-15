<%@ Page Title="My Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="StudentDashboard.aspx.cs" Inherits="webassign1.StudentDashboard" %>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

<!-- Achievement Modal -->
<div class="modal fade" id="achievementModal" tabindex="-1" aria-labelledby="achievementModalLabel" aria-hidden="true">
    <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content rounded-4 shadow-lg">
            <div class="modal-header bg-gradient text-white rounded-top">
                <h5 class="modal-title fw-bold" id="achievementModalLabel">
                    <i class="fa-solid fa-trophy me-2"></i> Achievement Unlocked
                </h5>
                <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal"></button>
            </div>
            <div class="modal-body text-center" id="achievementModalDescription"></div>
            <div class="modal-footer justify-content-center">
                <button type="button" class="btn btn-wu-gee-primary px-4" data-bs-dismiss="modal">Close</button>
            </div>
        </div>
    </div>
</div>

<!-- HEADER -->
<div class="dashboard-header p-4 mb-4 rounded shadow-sm text-center text-white">
    <h1 class="fw-bold mb-2">Welcome Back, <asp:Label ID="lblUserName" runat="server" Text=""></asp:Label>!</h1>
    <asp:Literal ID="litDashboardMessage" runat="server"></asp:Literal>
    <p class="lead mb-0">Keep your learning streak alive and chase new achievements! 🚀</p>
</div>

<!--ALERT IF STREAK BROKEN -->
<asp:Panel ID="pnlStreakBroken" runat="server" Visible="False" CssClass="alert alert-danger shadow-sm mb-4 rounded-3">
    <h5 class="alert-heading"><i class="fa-solid fa-heart-crack me-2"></i>Your Streak Has Ended</h5>
    <p>You missed a day while your freeze was on cooldown. Your streak is reset, but your progress is safe.</p>
    <hr>
    <p class="small mb-0">
        <strong>🔥 Previous streak:</strong> <asp:Label ID="lblPreviousStreak" runat="server" /> days<br />
        <strong>🏆 Longest streak:</strong> <asp:Label ID="lblLongestStreak" runat="server" /> days<br />
        <strong>📘 Total learning days:</strong> <asp:Label ID="lblTotalLearningDays" runat="server" />
    </p>
</asp:Panel>

<!-- STATS CARDS -->
<div class="row g-4 mb-4">
    <!-- Daily Streak -->
    <div class="col-md-4 mx-auto">
        <div class="card streak-card text-center shadow-sm border-0">
            <div class="card-body">
                <h6 class="text-uppercase fw-bold text-muted">Daily Streak 🔥</h6>
                <h1 class="display-4 fw-bold text-wu-gee-dark-blue mb-2">
                    <asp:Label ID="lblStreak" runat="server" Text="0" />
                </h1>
                <p class="text-muted mb-2">Days in a row</p>

                <!-- Freeze Info -->
                <asp:Panel ID="pnlFreezeAvailable" runat="server" Visible="False">
                    <span class="badge bg-freeze-available">
                        <i class="fa-solid fa-snowflake me-1"></i> Streak Freeze Available
                    </span>
                </asp:Panel>

                <asp:Panel ID="pnlFreezeUsed" runat="server" Visible="False">
                    <span class="badge bg-freeze-used">
                        <i class="fa-solid fa-snowflake me-1"></i> Freeze Used
                    </span>
                    <asp:Label ID="lblFreezeCooldown" runat="server" CssClass="d-block small mt-1 text-muted" />
                </asp:Panel>
            </div>
        </div>
    </div>

    <!-- Secondary Stats -->
    <asp:Panel ID="pnlSecondaryStats" runat="server" Visible="false" CssClass="col-md-8">
        <div class="row g-4">
            <div class="col-md-6">
                <div class="card shadow-sm border-0 text-center stat-card">
                    <div class="card-body">
                        <h6 class="text-uppercase text-muted">Avg. Accuracy 📊</h6>
                        <h1 class="fw-bold text-wu-gee-dark-blue">
                            <asp:Label ID="lblAvgAccuracy" runat="server" Text="--%" />
                        </h1>
                        <p class="text-muted small">Across all quizzes</p>
                    </div>
                </div>
            </div>

            <div class="col-md-6">
                <div class="card shadow-sm border-0 text-center stat-card">
                    <div class="card-body">
                        <h6 class="text-uppercase text-muted">Current Rank 🏆</h6>
                        <h1 class="fw-bold text-wu-gee-dark-blue">
                            <asp:Label ID="lblCurrentRank" runat="server" Text="--" />
                        </h1>
                        <asp:HyperLink runat="server" NavigateUrl="~/Leaderboard.aspx" CssClass="btn btn-outline-wu-gee-primary btn-sm mt-2">
                            View Full Leaderboard
                        </asp:HyperLink>
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>
</div>

<!-- QUICK ACTIONS + ACHIEVEMENTS -->
<div class="row mt-4 g-4">
    <!-- Quick Actions -->
    <div class="col-lg-7">
        <h3 class="text-wu-gee-dark-blue mb-3">
            <i class="fa-solid fa-rocket text-wu-gee-teal me-2"></i> Quick Actions
        </h3>
        <div class="list-group shadow-sm rounded overflow-hidden">
            <a href="MyCourses.aspx" class="list-group-item list-group-item-action">
                <i class="fa-solid fa-book-open-reader text-wu-gee-teal me-2"></i> My Tutor Courses
                <p class="small text-muted mb-0 ms-4">Continue lessons assigned by your tutor.</p>
            </a>
            <a href="Modules.aspx" class="list-group-item list-group-item-action">
                <i class="fa-solid fa-lightbulb text-wu-gee-teal me-2"></i> Self-Study Modules
                <p class="small text-muted mb-0 ms-4">Practice new topics and quizzes independently.</p>
            </a>
            <a href="PublicCourses.aspx" class="list-group-item list-group-item-action">
                <i class="fa-solid fa-users-line text-wu-gee-teal me-2"></i> Public Courses
                <p class="small text-muted mb-0 ms-4">Join open learning sessions with a code.</p>
            </a>
            <a href="Competitions.aspx" class="list-group-item list-group-item-action" ID="lnkCompetitions" runat="server" Visible="False">
                <i class="fa-solid fa-trophy text-wu-gee-teal me-2"></i> Competitions
                <p class="small text-muted mb-0 ms-4">Challenge peers and climb the leaderboard!</p>
            </a>
        </div>
    </div>

    <!-- Achievements -->
    <div class="col-lg-5">
        <h3 class="text-wu-gee-dark-blue mb-3">
            <i class="fa-solid fa-medal text-wu-gee-teal me-2"></i> My Achievements
        </h3>
        <div class="card shadow-sm border-0">
            <div class="card-body">
                <asp:Repeater ID="rptAchievements" runat="server">
                    <HeaderTemplate>
                        <div class="d-flex flex-wrap justify-content-start gap-3">
                    </HeaderTemplate>
                    <ItemTemplate>
                        <a href="#" class="card achievement-item text-center p-2 text-decoration-none" 
                           style="width:100px; border:1px solid #eee; border-radius:10px; transition:all .3s"
                           data-bs-toggle="modal" data-bs-target="#achievementModal"
                           data-name="<%# Eval("AchievementName") %>"
                           data-description="<%# Eval("Description") %>">
                            <img src='<%# Eval("BadgeURL") %>' alt='<%# Eval("AchievementName") %>' 
                                 class="mx-auto mb-2" style="width:45px;height:45px;" />
                            <small class="fw-semibold text-dark"><%# Eval("AchievementName") %></small>
                        </a>
                    </ItemTemplate>
                    <FooterTemplate></div></FooterTemplate>
                </asp:Repeater>
                <asp:Panel ID="pnlNoAchievements" runat="server" Visible="False">
                    <p class="text-muted mb-0 text-center">No achievements yet — start learning to earn badges!</p>
                </asp:Panel>
            </div>
        </div>
    </div>
</div>

<style>
.dashboard-header {
    background: linear-gradient(135deg, #1c3144, #1e847f);
    color: white;
    border-radius: 20px;
}
.streak-card {
    background: linear-gradient(135deg, #c2f5e9, #9ae3d4);
    border-radius: 15px;
}
.bg-freeze-available {
    background: linear-gradient(135deg, #b3ecff, #66d9ff);
    color: #003366;
    font-weight: 600;
}
.bg-freeze-used {
    background: linear-gradient(135deg, #99c2ff, #3366ff);
    color: white;
    font-weight: 600;
}
.stat-card {
    border-radius: 15px;
    transition: transform 0.3s ease;
}
.stat-card:hover {
    transform: translateY(-4px);
}
.achievement-item:hover {
    transform: translateY(-4px);
    box-shadow: 0 6px 12px rgba(0,0,0,0.1);
}
.list-group-item {
    border: none;
    border-bottom: 1px solid #f0f0f0;
    transition: background-color 0.3s;
}
.list-group-item:hover {
    background-color: #f7fdfd;
}
.bg-gradient {
    background: linear-gradient(135deg, #1e847f, #3bba9c);
}
</style>

<!-- JS -->
<script>
    var achievementModal = document.getElementById('achievementModal');
    achievementModal.addEventListener('show.bs.modal', function (event) {
        var button = event.relatedTarget;
        var name = button.getAttribute('data-name');
        var description = button.getAttribute('data-description');
        document.getElementById('achievementModalLabel').textContent = name;
        document.getElementById('achievementModalDescription').textContent = description;
    });
</script>

</asp:Content>
