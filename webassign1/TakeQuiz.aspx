<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TakeQuiz.aspx.cs" Inherits="webassign1.TakeQuiz" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
    <h1 class="mb-3 fw-bold text-wu-gee-dark-blue">
    <i class="fa-solid fa-book me-2 text-wu-gee-teal"></i>
    <asp:Label ID="lblModuleName" runat="server" />
</h1>

<asp:Literal ID="litMessage" runat="server" />

<!-- LESSON CONTENT PANEL -->
<asp:Panel ID="pnlLesson" runat="server" Visible="true">
    <div class="card shadow-sm border-0 rounded-4 mb-5">
        <div class="card-header bg-light py-3 rounded-top-4">
            <h4 class="fw-bold text-wu-gee-dark-blue mb-0">
                <i class="fas fa-book-open me-2 text-wu-gee-teal"></i>
                Lesson Content
            </h4>
        </div>
        <div class="card-body fs-5">
            <asp:Literal ID="litLessonContent" runat="server" />
        </div>
    </div>

    <asp:Button ID="btnStartQuiz" runat="server"
        Text="Start Quiz"
        CssClass="btn btn-wu-gee-primary btn-lg px-5 py-3 shadow-sm"
        OnClick="btnStartQuiz_Click" />
</asp:Panel>


<!-- QUIZ PANEL -->
<asp:Panel ID="pnlQuiz" runat="server" Visible="false">

    <h2 class="fw-bold text-wu-gee-teal mb-2">
        <i class="fa-solid fa-clipboard-question me-2"></i>Quiz
    </h2>
    <p class="text-muted mb-3">Answer all questions based on the lesson you just learned.</p>

    <div class="quiz-container">

        <asp:Repeater ID="rptQuestions" runat="server" OnItemDataBound="rptQuestions_ItemDataBound">
            <ItemTemplate>

                <asp:HiddenField ID="hfQuestionID" runat="server" Value='<%# Eval("QuestionID") %>' />
                <asp:HiddenField ID="hfQuestionType" runat="server" Value='<%# Eval("QuestionType") %>' />
                <asp:HiddenField ID="hfMarks" runat="server" Value='<%# Eval("Marks") %>' />

                <div class="card shadow-sm border-0 rounded-4 mb-4 quiz-question-item">
                    <div class="card-header bg-light py-3 rounded-top-4">
                        <h5 class="fw-bold text-wu-gee-dark-blue mb-0">
                            <%# Eval("QuestionText") %>
                        </h5>

                        <span class="badge bg-gradient-primary text-black px-3 py-2 shadow-sm ms-1">
                            <%# Eval("Marks", "{0} Marks") %>
                        </span>
                    </div>

                    <div class="card-body px-4 pb-4">

                        <!-- Single Answer -->
                        <asp:RadioButtonList ID="rblOptions" runat="server"
                            CssClass="quiz-options"
                            DataTextField="OptionText" DataValueField="OptionID"
                            Visible="false" />

                        <!-- Multiple Select -->
                        <asp:CheckBoxList ID="cblOptions" runat="server"
                            CssClass="quiz-options"
                            DataTextField="OptionText" DataValueField="OptionID"
                            Visible="false" />

                    </div>
                </div>

            </ItemTemplate>
        </asp:Repeater>

    </div>

</asp:Panel>


<!-- SUBMIT BUTTON -->
<div class="text-center mt-4 mb-5">
    <asp:Button ID="btnSubmitQuiz" runat="server"
        Text="Submit Answers"
        CssClass="btn btn-success btn-lg px-5 py-3 shadow-sm"
        OnClick="btnSubmitQuiz_Click"
        OnClientClick="return confirmSubmit();" />
</div>


<!-- RESULTS PANEL -->
<asp:Panel ID="pnlResults" runat="server" Visible="False"
    CssClass="card shadow-sm border-success rounded-4 mt-4">

    <div class="card-body text-center p-4">

        <h2 class="text-success fw-bold mb-3">Quiz Complete!</h2>
        <asp:Literal ID="litMotivationalMessage" runat="server" />

        <div class="row mt-4">
            <div class="col-6">
                <div class="card bg-light p-3 rounded-3 shadow-sm">
                    <h6 class="text-muted">Your Score</h6>
                    <h2 class="text-wu-gee-dark-blue fw-bold">
                        <asp:Label ID="lblFinalScore" runat="server" />%
                    </h2>
                </div>
            </div>

            <div class="col-6">
                <div class="card bg-light p-3 rounded-3 shadow-sm">
                    <h6 class="text-muted">Correctly Answered</h6>
                    <h2 class="text-wu-gee-dark-blue fw-bold">
                        <asp:Label ID="lblFinalMarks" runat="server" />
                    </h2>
                </div>
            </div>
        </div>

        <hr class="my-4" />

        <div class="d-flex justify-content-between">
            <asp:Button ID="btnTryAgain" runat="server"
                Text="Re-attempt Quiz"
                CssClass="btn btn-outline-secondary px-4"
                OnClick="btnTryAgain_Click" />

            <asp:HyperLink ID="lnkBackToModules" runat="server"
                NavigateUrl="~/Modules.aspx"
                CssClass="btn btn-wu-gee-primary px-4">
                Back to All Modules
            </asp:HyperLink>
        </div>

    </div>

</asp:Panel>



<script>
    function confirmSubmit() {
        let allAnswered = true;
        const questions = document.querySelectorAll('.quiz-question-item');

        for (const question of questions) {
            const radios = question.querySelectorAll('input[type=radio]');
            const checkboxes = question.querySelectorAll('input[type=checkbox]');
            let answered = false;

            if (radios.length > 0) {
                radios.forEach(r => { if (r.checked) answered = true; });
            }
            else if (checkboxes.length > 0) {
                checkboxes.forEach(c => { if (c.checked) answered = true; });
            }
            else {
                answered = true;
            }

            if (!answered) {
                allAnswered = false;
                break;
            }
        }

        if (allAnswered) return true;
        return confirm("You have unanswered questions. Submit anyway?");
    }
</script>
<!-- STYLING -->
<style>
    .quiz-container {
        max-width: 900px;
        margin: auto;
    }

    .quiz-options input {
        margin-right: 8px;
    }

    .quiz-options label {
        font-size: 1rem;
        margin-bottom: 8px;
        cursor: pointer;
    }

    .quiz-question-item:hover {
        transform: translateY(-4px);
        transition: 0.25s ease;
        box-shadow: 0 10px 26px rgba(0,0,0,0.08);
    }
</style>

</asp:Content>