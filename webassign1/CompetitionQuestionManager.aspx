<%@ Page Title="Manage Competition Questions" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="CompetitionQuestionManager.aspx.cs" Inherits="webassign1.CompetitionQuestionManager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Header -->
    <div class="admin-header text-center text-white p-4 rounded shadow-sm mb-5">
        <h1 class="fw-bold mb-2"><i class="fa-solid fa-circle-question me-2"></i>Manage Competition Quiz</h1>
        <p class="lead mb-0">Add or remove questions for: 
            <asp:Label ID="lblCompetitionTitle" runat="server" CssClass="fw-semibold text-warning" />
        </p>
    </div>

    <!-- Add New Question -->
    <div class="card shadow-sm mb-5 border-0 rounded-4">
        <div class="card-header bg-gradient-teal text-white py-3 rounded-top-4">
            <h4 class="mb-0"><i class="fa-solid fa-plus-circle me-2"></i>Add New Question to this Quiz</h4>
        </div>

        <div class="card-body bg-light">
            <asp:Literal ID="litInsertMessage" runat="server" />

            <asp:UpdatePanel ID="upnlQuestionType" runat="server">
                <ContentTemplate>

                    <div class="row g-3">
                        <div class="col-md-6">
                            <asp:Label runat="server" Text="Question Type" CssClass="form-label fw-semibold" />
                            <asp:DropDownList ID="ddlType" runat="server" CssClass="form-select border-teal shadow-sm"
                                AutoPostBack="True" OnSelectedIndexChanged="ddlType_SelectedIndexChanged">
                                <asp:ListItem Value="MCQ" Text="Multiple Choice (MCQ)" Selected="True" />
                                <asp:ListItem Value="TF" Text="True/False" />
                                <asp:ListItem Value="MS" Text="Multiple Select" />
                            </asp:DropDownList>
                        </div>

                        <div class="col-md-6">
                            <asp:Label runat="server" Text="Difficulty" CssClass="form-label fw-semibold" />
                            <asp:DropDownList ID="ddlDifficulty" runat="server" CssClass="form-select border-teal shadow-sm">
                                <asp:ListItem Text="Easy" Value="Easy" />
                                <asp:ListItem Text="Medium" Value="Medium" />
                                <asp:ListItem Text="Hard" Value="Hard" />
                            </asp:DropDownList>
                        </div>

                        <div class="col-md-12">
                            <asp:Label runat="server" Text="Question Text" CssClass="form-label fw-semibold" />
                            <asp:TextBox ID="txtQuestionText" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control border-teal shadow-sm" />
                            <asp:RequiredFieldValidator ID="rfvQuestionText" runat="server"
                                ControlToValidate="txtQuestionText" ErrorMessage="Question Text is required."
                                ForeColor="Red" ValidationGroup="AddCompQuestion" />
                        </div>

                        <div class="col-md-12">
                            <asp:Label runat="server" Text="Marks for this question:" CssClass="form-label fw-semibold" />
                            <asp:TextBox ID="txtMarks" runat="server" TextMode="Number" Text="1" CssClass="form-control border-teal shadow-sm" style="max-width:100px;" />
                        </div>
                    </div>

                    <!-- MCQ Panel -->
                    <asp:Panel ID="pnlOptionsMCQ" runat="server" Visible="True" CssClass="mt-4 p-3 bg-white border rounded-3 shadow-sm">
                        <h5 class="text-wu-gee-dark-blue"><i class="fa-solid fa-list-check me-2"></i>MCQ Options (Select one correct answer)</h5>
                        <div class="row g-2 align-items-center mt-2">
                            <div class="col-1 text-center"><asp:RadioButton ID="rbCorrectMCQ" runat="server" GroupName="TutorMCQCorrect" Value="A" Checked="true" /></div>
                            <div class="col-11">
                                <asp:TextBox ID="txtOptionA_MCQ" runat="server" CssClass="form-control border-teal" placeholder="Option A" />
                                <asp:RequiredFieldValidator ID="rfvOptionA_MCQ" runat="server" Enabled="True"
                                    ControlToValidate="txtOptionA_MCQ" ErrorMessage="Option A is required."
                                    ForeColor="Red" ValidationGroup="AddCompQuestion" />
                            </div>

                            <div class="col-1 text-center"><asp:RadioButton ID="rbCorrectMCQ_B" runat="server" GroupName="TutorMCQCorrect" Value="B" /></div>
                            <div class="col-11">
                                <asp:TextBox ID="txtOptionB_MCQ" runat="server" CssClass="form-control border-teal" placeholder="Option B" />
                                <asp:RequiredFieldValidator ID="rfvOptionB_MCQ" runat="server" Enabled="True"
                                    ControlToValidate="txtOptionB_MCQ" ErrorMessage="Option B is required."
                                    ForeColor="Red" ValidationGroup="AddCompQuestion" />
                            </div>

                            <div class="col-1 text-center"><asp:RadioButton ID="rbCorrectMCQ_C" runat="server" GroupName="TutorMCQCorrect" Value="C" /></div>
                            <div class="col-11">
                                <asp:TextBox ID="txtOptionC_MCQ" runat="server" CssClass="form-control border-teal" placeholder="Option C" />
                                <asp:RequiredFieldValidator ID="rfvOptionC_MCQ" runat="server" Enabled="True"
                                    ControlToValidate="txtOptionC_MCQ" ErrorMessage="Option C is required."
                                    ForeColor="Red" ValidationGroup="AddCompQuestion" />
                            </div>

                            <div class="col-1 text-center"><asp:RadioButton ID="rbCorrectMCQ_D" runat="server" GroupName="TutorMCQCorrect" Value="D" /></div>
                            <div class="col-11">
                                <asp:TextBox ID="txtOptionD_MCQ" runat="server" CssClass="form-control border-teal" placeholder="Option D" />
                                <asp:RequiredFieldValidator ID="rfvOptionD_MCQ" runat="server" Enabled="True"
                                    ControlToValidate="txtOptionD_MCQ" ErrorMessage="Option D is required."
                                    ForeColor="Red" ValidationGroup="AddCompQuestion" />
                            </div>
                        </div>
                    </asp:Panel>

                    <!-- Multiple Select Panel -->
                    <asp:Panel ID="pnlOptionsMS" runat="server" Visible="False" CssClass="mt-4 p-3 bg-white border rounded-3 shadow-sm">
                        <h5 class="text-wu-gee-dark-blue"><i class="fa-solid fa-square-check me-2"></i>Multiple Select Options (Check all correct answers)</h5>
                        <div class="row g-2 align-items-center mt-2">
                            <div class="col-1 text-center"><asp:CheckBox ID="chkCorrectMS_A" runat="server" /></div>
                            <div class="col-11">
                                <asp:TextBox ID="txtOptionA_MS" runat="server" CssClass="form-control border-teal" placeholder="Option A" />
                                <asp:RequiredFieldValidator ID="rfvOptionA_MS" runat="server" Enabled="False"
                                    ControlToValidate="txtOptionA_MS" ErrorMessage="Option A is required."
                                    ForeColor="Red" ValidationGroup="AddCompQuestion" />
                            </div>

                            <div class="col-1 text-center"><asp:CheckBox ID="chkCorrectMS_B" runat="server" /></div>
                            <div class="col-11">
                                <asp:TextBox ID="txtOptionB_MS" runat="server" CssClass="form-control border-teal" placeholder="Option B" />
                                <asp:RequiredFieldValidator ID="rfvOptionB_MS" runat="server" Enabled="False"
                                    ControlToValidate="txtOptionB_MS" ErrorMessage="Option B is required."
                                    ForeColor="Red" ValidationGroup="AddCompQuestion" />
                            </div>

                            <div class="col-1 text-center"><asp:CheckBox ID="chkCorrectMS_C" runat="server" /></div>
                            <div class="col-11">
                                <asp:TextBox ID="txtOptionC_MS" runat="server" CssClass="form-control border-teal" placeholder="Option C" />
                                <asp:RequiredFieldValidator ID="rfvOptionC_MS" runat="server" Enabled="False"
                                    ControlToValidate="txtOptionC_MS" ErrorMessage="Option C is required."
                                    ForeColor="Red" ValidationGroup="AddCompQuestion" />
                            </div>

                            <div class="col-1 text-center"><asp:CheckBox ID="chkCorrectMS_D" runat="server" /></div>
                            <div class="col-11">
                                <asp:TextBox ID="txtOptionD_MS" runat="server" CssClass="form-control border-teal" placeholder="Option D" />
                                <asp:RequiredFieldValidator ID="rfvOptionD_MS" runat="server" Enabled="False"
                                    ControlToValidate="txtOptionD_MS" ErrorMessage="Option D is required."
                                    ForeColor="Red" ValidationGroup="AddCompQuestion" />
                            </div>
                        </div>
                    </asp:Panel>

                    <!-- True/False Panel -->
                    <asp:Panel ID="pnlOptionsTF" runat="server" Visible="False" CssClass="mt-4 p-3 bg-white border rounded-3 shadow-sm">
                        <h5 class="text-wu-gee-dark-blue"><i class="fa-solid fa-toggle-on me-2"></i>True/False Answer</h5>
                        <asp:RadioButtonList ID="rblCorrectTF" runat="server" CssClass="form-check form-check-inline">
                            <asp:ListItem Value="True" Text="True" Selected="True" />
                            <asp:ListItem Value="False" Text="False" />
                        </asp:RadioButtonList>
                    </asp:Panel>

                </ContentTemplate>
            </asp:UpdatePanel>

            <div class="col-12 text-end mt-4">
                <asp:Button ID="btnInsertQuestion" runat="server" Text="Add Question" OnClick="btnInsertQuestion_Click"
                    CssClass="btn btn-wu-gee-primary px-4 py-2" ValidationGroup="AddCompQuestion" />
            </div>
        </div>
    </div>

    <!-- Table -->
    <div class="table-section mt-5">
        <h2 class="text-wu-gee-dark-blue mb-3"><i class="fa-solid fa-list-ul me-2"></i>Questions in this Quiz</h2>

        <asp:GridView ID="gvCompetitionQuestions" runat="server"
            AutoGenerateColumns="False" DataKeyNames="CompetitionQuestionID"
            CssClass="table table-hover align-middle shadow-sm rounded overflow-hidden"
            OnRowEditing="gvCompetitionQuestions_RowEditing"
            OnRowUpdating="gvCompetitionQuestions_RowUpdating"
            OnRowDeleting="gvCompetitionQuestions_RowDeleting"
            OnRowCancelingEdit="gvCompetitionQuestions_RowCancelingEdit">

            <HeaderStyle CssClass="bg-wu-gee-teal text-white fw-semibold" />
            <AlternatingRowStyle CssClass="bg-light" />

            <Columns>
                <asp:BoundField DataField="CompetitionQuestionID" HeaderText="ID" ReadOnly="True" ItemStyle-Width="50px" />
                <asp:TemplateField HeaderText="Type">
                    <ItemTemplate><span class="badge bg-gradient-primary text-black px-3 py-2"><%# Eval("QuestionType") %></span></ItemTemplate>
                    <EditItemTemplate>
                        <asp:DropDownList ID="ddlQuestionTypeEdit" runat="server" SelectedValue='<%# Bind("QuestionType") %>' CssClass="form-select border-teal">
                            <asp:ListItem Value="MCQ" Text="MCQ" />
                            <asp:ListItem Value="TF" Text="True/False" />
                            <asp:ListItem Value="MS" Text="Multiple Select" />
                        </asp:DropDownList>
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Question">
                    <ItemTemplate><%# Eval("QuestionText") %></ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtQuestionTextEdit" runat="server" Text='<%# Bind("QuestionText") %>' TextMode="MultiLine" Rows="3" CssClass="form-control border-teal" />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Manage Answer">
                    <ItemTemplate>
                        <a href='ManageCompetitionOptions.aspx?CompQID=<%# Eval("CompetitionQuestionID") %>' class="btn btn-sm btn-outline-wu-gee-primary">
                            <i class="fa-solid fa-sliders me-1"></i> Manage Options
                        </a>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Marks" ItemStyle-Width="80px">
                    <ItemTemplate><span class="badge bg-light text-dark fs-6"><%# Eval("Marks") %></span></ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtMarksEdit" runat="server" Text='<%# Bind("Marks") %>' TextMode="Number" CssClass="form-control border-teal text-center" style="max-width:80px;" />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" ItemStyle-Width="150px" />
            </Columns>

            <EmptyDataTemplate>
                <div class="alert alert-info text-center m-3">No questions have been added to this quiz yet.</div>
            </EmptyDataTemplate>
        </asp:GridView>
    </div>

    <div class="mt-4 text-end">
        <asp:HyperLink ID="lnkBackToManager" runat="server" NavigateUrl="~/CompetitionManager.aspx" CssClass="btn btn-outline-secondary">
            <i class="fa-solid fa-arrow-left me-2"></i>Back to Competition Manager
        </asp:HyperLink>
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
            background-color: rgba(30,132,127,0.05);

        }
        .table { 
            border-radius: 10px; 
            overflow: hidden; 

        }
    </style>

</asp:Content>
