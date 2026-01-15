<%@ Page Title="Grade Assignment" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="GradeAssignment.aspx.cs" Inherits="webassign1.GradeAssignment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Header -->
    <div class="grade-header text-center text-white p-4 rounded shadow-sm mb-5">
        <h1 class="fw-bold mb-2">
            <i class="fa-solid fa-clipboard-check me-2"></i>
            Grade Submissions for:
            <asp:Label ID="lblAssignmentTitle" runat="server" Text="[Assignment Title]" />
        </h1>
        <p class="lead mb-0">View student submissions and provide grades or feedback.</p>
    </div>

    <!-- Message -->
    <asp:Literal ID="litMessage" runat="server" />

    <!-- Submissions Table -->
    <div class="card border-0 shadow-sm rounded-4">
        <div class="card-header bg-gradient-teal text-white fw-semibold rounded-top-4">
            <i class="fa-solid fa-file-lines me-2"></i> Student Submissions
        </div>
        <div class="card-body bg-light">
            <asp:GridView ID="gvSubmissions" runat="server"
                AutoGenerateColumns="False"
                DataKeyNames="SubmissionID"
                CssClass="table table-hover align-middle rounded overflow-hidden shadow-sm"
                OnRowEditing="gvSubmissions_RowEditing"
                OnRowUpdating="gvSubmissions_RowUpdating"
                OnRowCancelingEdit="gvSubmissions_RowCancelingEdit">

                <HeaderStyle CssClass="bg-wu-gee-teal text-white fw-semibold" />
                <AlternatingRowStyle CssClass="bg-white" />
                <RowStyle CssClass="align-middle" />

                <Columns>
                    <asp:BoundField DataField="Username" HeaderText="Student" ItemStyle-Width="15%" ReadOnly="True" />
                    <asp:BoundField DataField="SubmissionDate" HeaderText="Submitted On" 
                        DataFormatString="{0:yyyy-MM-dd HH:mm}" ItemStyle-Width="18%" ReadOnly="True" />

                    <asp:TemplateField HeaderText="Submission File">
                        <ItemTemplate>
                            <asp:HyperLink runat="server"
                                NavigateUrl='<%# Eval("FilePath") %>' 
                                Text='<%# Eval("FileName") %>' 
                                Target="_blank"
                                ToolTip="Click to download file" />
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:HyperLink runat="server"
                                NavigateUrl='<%# Eval("FilePath") %>' 
                                Text='<%# Eval("FileName") %>' 
                                Target="_blank" />
                        </EditItemTemplate>
                    </asp:TemplateField>
    
                    <asp:TemplateField HeaderText="Comments">
                        <ItemTemplate>
                            <asp:Label runat="server" Text='<%# Truncate(Eval("SubmissionText"), 100) %>'></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox runat="server" Text='<%# Eval("SubmissionText") %>' TextMode="MultiLine" 
                                Rows="5" CssClass="form-control" ReadOnly="True" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                <asp:TemplateField HeaderText="Grade" ItemStyle-Width="10%">
                    <ItemTemplate>
                        <span class='badge <%# string.IsNullOrEmpty(Eval("TutorGrade")?.ToString()) 
                            ? "bg-danger" : "bg-success" %> fs-6'>
                            <%# string.IsNullOrEmpty(Eval("TutorGrade")?.ToString()) 
                                ? "Not Graded" : Eval("TutorGrade").ToString() %>
                        </span>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtTutorGrade" runat="server"
                            Text='<%# Bind("TutorGrade") %>'
                            CssClass="form-control text-center fw-semibold" />
                    </EditItemTemplate>
                </asp:TemplateField>


                    <asp:TemplateField HeaderText="Feedback" ItemStyle-Width="20%">
                        <ItemTemplate>
                            <span class="text-muted">
                                <%# Truncate(Eval("TutorFeedback"), 80) %>
                            </span>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtTutorFeedback" runat="server"
                                Text='<%# Bind("TutorFeedback") %>'
                                TextMode="MultiLine" Rows="3" CssClass="form-control" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:CommandField ShowEditButton="True" EditText="Grade"
                        ControlStyle-CssClass="btn btn-sm btn-wu-gee-primary fw-semibold" />
                </Columns>

                <EmptyDataTemplate>
                    <div class="alert alert-info text-center m-3">
                        No submissions have been made for this assignment yet.
                    </div>
                </EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>

    <!-- Back -->
    <div class="mt-4 text-end">
        <asp:HyperLink ID="lnkBackToCourse" runat="server"
            CssClass="btn btn-outline-secondary px-4">
            <i class="fa-solid fa-arrow-left me-2"></i> Back to Course Manager
        </asp:HyperLink>
    </div>

    <!-- Styling -->
    <style>
        .grade-header {
            background: linear-gradient(135deg, #1c3144, #1e847f);
            border-radius: 20px;
        }
        .badge.bg-success {
            background-color: #2ecc71 !important; 
        }
        .badge.bg-danger {
            background-color: #e74c3c !important; 
        }
        .bg-gradient-teal {
            background: linear-gradient(90deg, #1e847f, #3bba9c);
        }
        .btn-wu-gee-primary {
            background: #1e847f;
            color: #fff;
            border: none;
            border-radius: 8px;
            transition: all 0.3s ease;
        }
        .btn-wu-gee-primary:hover {
            background: #176d68;
            transform: translateY(-2px);
            box-shadow: 0 6px 12px rgba(30, 132, 127, 0.3);
        }
        .table-hover tbody tr:hover {
            background-color: rgba(30, 132, 127, 0.06);
        }
        .badge {
            font-size: 0.9rem;
            padding: 0.45em 0.7em;
            border-radius: 0.6em;
        }
        .card {
            transition: all 0.3s ease;
        }
        .card:hover {
            transform: translateY(-3px);
            box-shadow: 0 8px 18px rgba(0, 0, 0, 0.1);
        }
        .text-muted {
            font-size: 0.9rem;
        }
    </style>

</asp:Content>
