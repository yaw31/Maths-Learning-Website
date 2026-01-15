<%@ Page Title="Custom Quiz" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TakeTutorQuiz.aspx.cs" Inherits="webassign1.TakeTutorQuiz" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="mb-3 fw-bold text-wu-gee-dark-blue">
    <i class="fa-solid fa-clipboard-question me-2 text-wu-gee-teal"></i>
    <asp:Label ID="lblQuizTitle" runat="server" />
</h1>

<p class="lead text-muted mb-4">
    Answer all questions below and submit your responses.
</p>

<asp:Literal ID="litMessage" runat="server" />

<!-- QUIZ CONTAINER -->
<div class="quiz-container">

    <asp:Repeater ID="rptTutorQuestions" runat="server" OnItemDataBound="rptTutorQuestions_ItemDataBound">
        <ItemTemplate>

            <asp:HiddenField ID="hfTutorQuestionID" runat="server" Value='<%# Eval("TutorQuestionID") %>' />
            <asp:HiddenField ID="hfQuestionType" runat="server" Value='<%# Eval("QuestionType") %>' />
            <asp:HiddenField ID="hfMarks" runat="server" Value='<%# Eval("Marks") %>' />

            <!-- SINGLE QUESTION CARD -->
            <div class="card shadow-sm border-0 rounded-4 mb-4 quiz-question-item">
                <div class="card-header bg-light border-0 py-3 rounded-top-4">
                    <h5 class="fw-bold text-wu-gee-dark-blue mb-0">
                        <%# Eval("QuestionText") %>
                    </h5>

                    <span class="badge bg-gradient-primary text-black px-3 py-2 shadow-sm ms-1">
                        <%# Eval("Marks", "{0} Marks") %>
                    </span>
                </div>

                <div class="card-body px-4 pb-4">

                    <!-- MCQ / TF -->
                    <asp:RadioButtonList ID="rblOptions" runat="server"
                        CssClass="quiz-options"
                        DataTextField="OptionText" 
                        DataValueField="TutorOptionID"
                        Visible="false">
                    </asp:RadioButtonList>

                    <!-- Multiple Select -->
                    <asp:CheckBoxList ID="cblOptions" runat="server"
                        CssClass="quiz-options"
                        DataTextField="OptionText" 
                        DataValueField="TutorOptionID"
                        Visible="false">
                    </asp:CheckBoxList>

                </div>
            </div>

        </ItemTemplate>
    </asp:Repeater>

</div>


<!-- SUBMIT BUTTON -->
<div class="text-center mt-4 mb-5">
    <asp:Button ID="btnSubmitQuiz" runat="server"
        Text="Submit Quiz"
        CssClass="btn btn-wu-gee-primary btn-lg px-5 py-3 shadow-sm"
        OnClick="btnSubmitQuiz_Click"
        OnClientClick="return confirmSubmit();" />
</div>
    <asp:Panel ID="pnlResults" runat="server" Visible="False" 
        CssClass="card shadow-sm mt-4 border-success">
        <div class="card-body text-center p-4">
            
            <h2 class="text-success">Quiz Complete!</h2>
            <asp:Literal ID="litMotivationalMessage" runat="server" />
            
            <div class="row mt-4">
                <div class="col-6">
                    <div class="card bg-light p-3">
                        <h6 class="text-muted">Your Score</h6>
                        <h2 class="text-wu-gee-dark-blue">
                            <asp:Label ID="lblFinalScore" runat="server" Text="80" />%
                        </h2>
                    </div>
                </div>
                <div class="col-6">
                    <div class="card bg-light p-3">
                        <h6 class="text-muted">Correctly Answered</h6>
                        <h2 class="text-wu-gee-dark-blue">
                            <asp:Label ID="lblFinalMarks" runat="server" Text="8 / 10" />
                        </h2>
                    </div>
                </div>
            </div>

            <hr class="my-4" />
            
            <div class="d-flex justify-content-between">
                <asp:Button ID="btnTryAgain" runat="server" Text="Re-attempt Quiz" 
                    OnClick="btnTryAgain_Click" CssClass="btn btn-outline-secondary" />
                
                <asp:HyperLink ID="lnkBackToCourse" runat="server" 
                    CssClass="btn btn-wu-gee-primary">
                    Back to Course
                </asp:HyperLink>
            </div>
        </div>
    </asp:Panel>
   
    
<!-- JS Confirmation (Your original logic) -->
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
            } else if (checkboxes.length > 0) {
                checkboxes.forEach(c => { if (c.checked) answered = true; });
            } else {
                answered = true;
            }

            if (!answered) {
                allAnswered = false;
                break;
            }
        }

        if (allAnswered) return true;

        return confirm("Some questions are unanswered. Do you still want to submit?");
    }
</script>



<style>
    .quiz-container {
        max-width: 900px;
        margin: auto;
    }

    /* Option styling */
    .quiz-options input[type=radio],
    .quiz-options input[type=checkbox] {
        margin-right: 8px;
    }

    .quiz-options label {
        font-size: 1rem;
        margin-bottom: 8px;
        cursor: pointer;
    }

    /* Highlighted hover card effect */
    .quiz-question-item:hover {
        transform: translateY(-4px);
        transition: 0.25s ease;
        box-shadow: 0 10px 26px rgba(0,0,0,0.08);
    }

    /* Teal accent border on focus */
    .quiz-options input:focus-visible {
        outline: 2px solid #1e847f;
    }

    .card-header h5 {
        line-height: 1.4;
    }
</style>

</asp:Content>
