<%@ Page Title="Competition" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TakeCompetition.aspx.cs" Inherits="webassign1.TakeCompetition" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
    <div class="timer-bar shadow-sm">
        <div class="container d-flex justify-content-between align-items-center">
            <h5 class="mb-0 text-white">
                <i class="fa-solid fa-hourglass-half me-2"></i>
                <asp:Label ID="lblCompetitionTitle" runat="server" Text="Competition" />
            </h5>
            <div class="bg-light text-dark p-2 rounded">
                <strong style="font-size: 1.2rem;">Time Left: <span id="countdownTimer">00:00</span></strong>
            </div>
        </div>
    </div>
    
    <style>
        .timer-bar {
            background: linear-gradient(90deg, #1e847f, #3bba9c);
            color: white;
            padding: 1rem;
            position: fixed;
            top: 5rem; 
            left: 0;
            right: 0;
            z-index: 100;
        }
        .body-content {
            padding-top: 10rem !important; 
        }
    </style>

    <asp:Literal ID="litMessage" runat="server" />

    <asp:Panel ID="pnlQuiz" runat="server" Visible="false">
    
        <asp:Repeater ID="rptCompetitionQuestions" runat="server" 
            OnItemDataBound="rptCompetitionQuestions_ItemDataBound">
            <ItemTemplate>
                <asp:HiddenField ID="hfCompetitionQuestionID" runat="server" Value='<%# Eval("CompetitionQuestionID") %>' />
                <asp:HiddenField ID="hfQuestionType" runat="server" Value='<%# Eval("QuestionType") %>' />
                <asp:HiddenField ID="hfMarks" runat="server" Value='<%# Eval("Marks") %>' />

                <div class="card shadow-sm mb-4">
                    <div class="card-header bg-light">
                        <asp:Label ID="lblQuestionText" runat="server" CssClass="fw-bold" 
                            Text='<%# Eval("QuestionText") %>' />
                        <asp:Label ID="lblMarks" runat="server" 
                            Text='<%# Eval("Marks", "({0} Marks)") %>' 
                            CssClass="badge bg-secondary ms-2" />
                    </div>
                    <div class="card-body">
                        <asp:RadioButtonList ID="rblOptions" runat="server" 
                            DataTextField="OptionText" DataValueField="CompetitionOptionID" Visible="false" />
                        <asp:CheckBoxList ID="cblOptions" runat="server" 
                            DataTextField="OptionText" DataValueField="CompetitionOptionID" Visible="false" />
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    
        <asp:Button ID="btnSubmitQuiz" runat="server" Text="Submit Final Answers" 
            OnClick="btnSubmitQuiz_Click" CssClass="btn btn-success btn-lg w-100" 
            OnClientClick="return confirm('Are you sure you want to submit? You cannot retake this competition.');" />
    </asp:Panel>

    <script>
        // This function will be called from the server to start the timer
        function startCountdown(serverEndTime) {
            const endTime = new Date(serverEndTime).getTime();
            const timerSpan = document.getElementById('countdownTimer');
            const submitButton = document.getElementById('<%= btnSubmitQuiz.ClientID %>');

            // Update the clock every second
            const timerInterval = setInterval(function () {
                const now = new Date().getTime();
                const distance = endTime - now;

                if (distance < 0) {
                    // Time's up!
                    clearInterval(timerInterval);
                    timerSpan.innerHTML = "00:00";
                    timerSpan.style.color = "red";
                    // Automatically click the submit button
                    if (submitButton) {
                        submitButton.click();
                    }
                } else {
                    // Calculate minutes and seconds
                    const minutes = Math.floor((distance % (1000 * 60 * 60)) / (1000 * 60));
                    const seconds = Math.floor((distance % (1000 * 60)) / 1000);
                    // Format to 00:00
                    timerSpan.innerHTML = ('0' + minutes).slice(-2) + ":" + ('0' + seconds).slice(-2);
                }
            }, 1000);
        }
    </script>
</asp:Content>