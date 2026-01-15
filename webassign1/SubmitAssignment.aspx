<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SubmitAssignment.aspx.cs" Inherits="webassign1.SubmitAssignment" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="fw-bold mb-2 text-wu-gee-dark-blue">
    <i class="fa-solid fa-file-lines me-2 text-wu-gee-teal"></i>
    <asp:Label ID="lblAssignmentTitle" runat="server" Text="Assignment Title"></asp:Label>
</h1>

<p class="lead text-muted">Your tutor’s instructions and your submission details are shown below.</p>

<!-- Tutor Instructions -->
<div class="card shadow-sm border-0 rounded-4 mb-4">
    <div class="card-header bg-light rounded-top-4 py-3">
        <h4 class="fw-semibold text-wu-gee-dark-blue mb-0">
            <i class="fa-solid fa-chalkboard-user me-2 text-wu-gee-teal"></i>
            Tutor's Instructions
        </h4>
    </div>

    <div class="card-body fs-5">
        <asp:Literal ID="litTutorNotes" runat="server"></asp:Literal>

        <!-- Tutor Attached File -->
        <asp:Panel ID="pnlTutorFile" runat="server" Visible="False" CssClass="mt-4">
            <hr />
            <p class="fw-semibold mb-2"><i class="fa-solid fa-paperclip me-2 text-wu-gee-teal"></i>Attached File</p>
            <asp:HyperLink ID="lnkTutorFile" runat="server" Target="_blank" 
                CssClass="btn btn-outline-primary px-4 py-2 shadow-sm">
                <i class="fa-solid fa-download me-2"></i> Download File
            </asp:HyperLink>
        </asp:Panel>
    </div>
</div>

<!-- Messages -->
<asp:Literal ID="litMessage" runat="server" />

<!-- Existing Submission -->
<asp:Panel ID="pnlExistingFile" runat="server" Visible="False" 
           CssClass="alert alert-info shadow-sm rounded-3">
    <strong>You have already submitted a file:</strong><br />
    <asp:HyperLink ID="lnkExistingFile" runat="server" Target="_blank" 
        CssClass="fw-bold text-wu-gee-teal" />
</asp:Panel>


<!-- Tutor Feedback -->
<asp:Panel ID="pnlFeedback" runat="server" Visible="False" 
           CssClass="card shadow-sm border-0 rounded-4 bg-light mb-4">
    <div class="card-header bg-light fw-semibold py-2">
        <i class="fa-solid fa-comments me-2 text-wu-gee-teal"></i>Tutor Feedback
    </div>
    <div class="card-body">
        <p class="mb-1"><strong>Grade:</strong> <asp:Label ID="lblGrade" runat="server" /></p>
        <p class="mb-1"><strong>Feedback:</strong></p>
        <asp:Literal ID="litTutorFeedback" runat="server" />
    </div>
</asp:Panel>


<!-- Submission Form -->
<div class="card shadow-sm border-0 rounded-4">
    <div class="card-header bg-light py-3">
        <h4 class="fw-semibold text-wu-gee-dark-blue mb-0">
            <i class="fa-solid fa-upload me-2 text-wu-gee-teal"></i>
            My Submission
        </h4>
    </div>

    <div class="card-body">

        <!-- File Upload -->
        <div class="mb-3">
            <label class="form-label fw-bold">Upload your file (PDF or DOCX)</label>
            <asp:FileUpload ID="fileUploadSubmission" runat="server" CssClass="form-control shadow-sm" />
            <asp:RequiredFieldValidator ID="rfvFile" runat="server"
                ControlToValidate="fileUploadSubmission"
                ErrorMessage="A submission file is required."
                ForeColor="Red" ValidationGroup="SubmitAssign" />
        </div>

        <!-- Student Comments -->
        <div class="mb-3">
            <label class="form-label fw-bold">Comments (Optional)</label>
            <asp:TextBox ID="txtStudentComments" runat="server" TextMode="MultiLine" Rows="3"
                CssClass="form-control shadow-sm" />
        </div>

        <!-- Submit Button -->
        <asp:Button ID="btnSubmitAssignment" runat="server"
            Text="Submit Assignment"
            OnClick="btnSubmitAssignment_Click"
            ValidationGroup="SubmitAssign"
            CssClass="btn btn-wu-gee-primary btn-lg px-4 py-2 shadow-sm mt-2" />

    </div>
</div>

<!-- Back Link -->
<div class="mt-4 text-end">
    <asp:HyperLink ID="lnkBackToCourse" runat="server"
        CssClass="btn btn-outline-secondary px-4 py-2">
        <i class="fa-solid fa-arrow-left me-2"></i>Back to Course
    </asp:HyperLink>
</div>


<style>
    .card:hover {
        transform: translateY(-3px);
        transition: all .2s ease;
        box-shadow: 0 10px 20px rgba(0,0,0,0.08);
    }

    .btn-wu-gee-primary {
        background: linear-gradient(90deg, #1e847f, #3bba9c);
        border: none;
        color: white;
    }

    .btn-wu-gee-primary:hover {
        opacity: 0.9;
        transform: translateY(-2px);
    }

    .text-wu-gee-dark-blue {
        color: #1c3144;
    }

    .text-wu-gee-teal {
        color: #1e847f;
    }
</style>

</asp:Content>
