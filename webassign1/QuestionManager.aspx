<%@ Page Title="Question Manager" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="QuestionManager.aspx.cs" Inherits="webassign1.QuestionManager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Header -->
    <div class="admin-header text-center text-white p-4 rounded shadow-sm mb-5">
        <h1 class="fw-bold mb-2"><i class="fa-solid fa-question-circle me-2"></i>Question Bank Management</h1>
        <p class="lead mb-0">Content Administrator: Add and manage questions for all learning modules.</p>
    </div>

    <!-- Add Question -->
    <div class="card shadow-sm mb-5 border-0 rounded-4">
        <div class="card-header bg-gradient-teal text-white py-3 rounded-top-4">
            <h4 class="mb-0"><i class="fa-solid fa-plus-circle me-2"></i>Add New Question</h4>
        </div>
        <div class="card-body bg-light">
            <asp:Literal ID="litInsertMessage" runat="server" />

            <asp:UpdatePanel ID="upnlQuestionType" runat="server">
                <ContentTemplate>

                    <div class="row g-3">
                        <div class="col-md-4">
                            <asp:Label runat="server" Text="Select Module" CssClass="form-label fw-semibold" />
                            <asp:DropDownList ID="ddlModules" runat="server" DataTextField="ModuleName" DataValueField="ModuleID" CssClass="form-select border-teal shadow-sm" />
                        </div>
                        <div class="col-md-4">
                            <asp:Label runat="server" Text="Question Type" CssClass="form-label fw-semibold" />
                            <asp:DropDownList ID="ddlType" runat="server" CssClass="form-select border-teal shadow-sm"
                                AutoPostBack="True" OnSelectedIndexChanged="ddlType_SelectedIndexChanged">
                                <asp:ListItem Value="MCQ" Text="Multiple Choice (MCQ)" Selected="True" />
                                <asp:ListItem Value="TF" Text="True/False" />
                                <asp:ListItem Value="MS" Text="Multiple Select" />
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-4">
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
                                ForeColor="Red" ValidationGroup="AddQuestion" />
                        </div>

                        <div class="col-md-12">
                            <asp:Label runat="server" Text="Marks for this question:" CssClass="form-label fw-semibold" />
                            <asp:TextBox ID="txtMarks" runat="server" TextMode="Number" Text="1" CssClass="form-control border-teal shadow-sm text-center" style="max-width: 100px;" />
                        </div>
                    </div>

                    <!-- MCQ Options -->
                    <asp:Panel ID="pnlOptionsMCQ" runat="server" Visible="True" CssClass="mt-4 p-3 bg-white border rounded-3 shadow-sm">
                        <h5 class="text-wu-gee-dark-blue"><i class="fa-solid fa-list-check me-2"></i>MCQ Options (Select one correct answer)</h5>
                        <div class="row g-3 align-items-center mt-2">
                            <div class="col-1 text-center">
                                <asp:RadioButton ID="rbCorrectMCQ" runat="server" GroupName="MCQCorrect" Value="A" Checked="true" />
                            </div>
                            <div class="col-11">
                                <asp:TextBox ID="txtOptionA_MCQ" runat="server" CssClass="form-control border-teal" placeholder="Option A" />
                                <asp:RequiredFieldValidator ID="rfvOptionA_MCQ" runat="server"
                                    ControlToValidate="txtOptionA_MCQ" ErrorMessage="Option A is required."
                                    ForeColor="Red" ValidationGroup="AddQuestion" />
                            </div>

                            <div class="col-1 text-center">
                                <asp:RadioButton ID="rbCorrectMCQ_B" runat="server" GroupName="MCQCorrect" Value="B" />
                            </div>
                            <div class="col-11">
                                <asp:TextBox ID="txtOptionB_MCQ" runat="server" CssClass="form-control border-teal" placeholder="Option B" />
                                <asp:RequiredFieldValidator ID="rfvOptionB_MCQ" runat="server"
                                    ControlToValidate="txtOptionB_MCQ" ErrorMessage="Option B is required."
                                    ForeColor="Red" ValidationGroup="AddQuestion" />
                            </div>

                            <div class="col-1 text-center">
                                <asp:RadioButton ID="rbCorrectMCQ_C" runat="server" GroupName="MCQCorrect" Value="C" />
                            </div>
                            <div class="col-11">
                                <asp:TextBox ID="txtOptionC_MCQ" runat="server" CssClass="form-control border-teal" placeholder="Option C" />
                                <asp:RequiredFieldValidator ID="rfvOptionC_MCQ" runat="server"
                                    ControlToValidate="txtOptionC_MCQ" ErrorMessage="Option C is required."
                                    ForeColor="Red" ValidationGroup="AddQuestion" />
                            </div>

                            <div class="col-1 text-center">
                                <asp:RadioButton ID="rbCorrectMCQ_D" runat="server" GroupName="MCQCorrect" Value="D" />
                            </div>
                            <div class="col-11">
                                <asp:TextBox ID="txtOptionD_MCQ" runat="server" CssClass="form-control border-teal" placeholder="Option D" />
                                <asp:RequiredFieldValidator ID="rfvOptionD_MCQ" runat="server"
                                    ControlToValidate="txtOptionD_MCQ" ErrorMessage="Option D is required."
                                    ForeColor="Red" ValidationGroup="AddQuestion" />
                            </div>
                        </div>
                    </asp:Panel>

                    <!-- Multiple Select Options -->
                    <asp:Panel ID="pnlOptionsMS" runat="server" Visible="False" CssClass="mt-4 p-3 bg-white border rounded-3 shadow-sm">
                        <h5 class="text-wu-gee-dark-blue"><i class="fa-solid fa-square-check me-2"></i>Multiple Select Options (Check all correct answers)</h5>
                        <div class="row g-3 align-items-center mt-2">
                            <div class="col-1 text-center">
                                <asp:CheckBox ID="chkCorrectMS_A" runat="server" />
                            </div>
                            <div class="col-11">
                                <asp:TextBox ID="txtOptionA_MS" runat="server" CssClass="form-control border-teal" placeholder="Option A" />
                                <asp:RequiredFieldValidator ID="rfvOptionA_MS" runat="server"
                                    ControlToValidate="txtOptionA_MS" ErrorMessage="Option A is required."
                                    ForeColor="Red" ValidationGroup="AddQuestion" />
                            </div>

                            <div class="col-1 text-center">
                                <asp:CheckBox ID="chkCorrectMS_B" runat="server" />
                            </div>
                            <div class="col-11">
                                <asp:TextBox ID="txtOptionB_MS" runat="server" CssClass="form-control border-teal" placeholder="Option B" />
                                <asp:RequiredFieldValidator ID="rfvOptionB_MS" runat="server"
                                    ControlToValidate="txtOptionB_MS" ErrorMessage="Option B is required."
                                    ForeColor="Red" ValidationGroup="AddQuestion" />
                            </div>

                            <div class="col-1 text-center">
                                <asp:CheckBox ID="chkCorrectMS_C" runat="server" />
                            </div>
                            <div class="col-11">
                                <asp:TextBox ID="txtOptionC_MS" runat="server" CssClass="form-control border-teal" placeholder="Option C" />
                                <asp:RequiredFieldValidator ID="rfvOptionC_MS" runat="server"
                                    ControlToValidate="txtOptionC_MS" ErrorMessage="Option C is required."
                                    ForeColor="Red" ValidationGroup="AddQuestion" />
                            </div>

                            <div class="col-1 text-center">
                                <asp:CheckBox ID="chkCorrectMS_D" runat="server" />
                            </div>
                            <div class="col-11">
                                <asp:TextBox ID="txtOptionD_MS" runat="server" CssClass="form-control border-teal" placeholder="Option D" />
                                <asp:RequiredFieldValidator ID="rfvOptionD_MS" runat="server"
                                    ControlToValidate="txtOptionD_MS" ErrorMessage="Option D is required."
                                    ForeColor="Red" ValidationGroup="AddQuestion" />
                            </div>
                        </div>
                    </asp:Panel>

                    <!-- True / False -->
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
                <asp:Button ID="btnInsertQuestion" runat="server" Text="Add Question and Options"
                    OnClick="btnInsertQuestion_Click" CssClass="btn btn-wu-gee-primary px-4 py-2"
                    ValidationGroup="AddQuestion" />
            </div>
        </div>
    </div>

    <!-- Question Bank Listing -->
<!-- Question Bank Listing -->
<div class="table-section mt-5">
    <h2 class="text-wu-gee-dark-blue mb-3">
        <i class="fa-solid fa-database me-2"></i>Question Bank Listing
    </h2>

    <asp:UpdatePanel ID="upnlQuestionList" runat="server" UpdateMode="Conditional">
        <ContentTemplate>

            <!-- Filter Bar -->
            <div class="row g-3 mb-4 p-3 bg-light rounded shadow-sm">
                <div class="col-md-9">
                    <asp:Label runat="server" Text="Filter by Module:" CssClass="form-label fw-semibold text-wu-gee-dark-blue" />
                    <asp:DropDownList ID="ddlFilterModule" runat="server"
                        DataTextField="ModuleName" DataValueField="ModuleID"
                        CssClass="form-select border-teal shadow-sm" />
                </div>
                <div class="col-md-3 text-end mt-4 mt-md-0">
                    <asp:Button ID="btnFilter" runat="server" Text="Filter"
                        CssClass="btn btn-wu-gee-primary px-4 py-2 w-100 shadow-sm"
                        OnClick="btnFilter_Click" />
                </div>
            </div>

            <!-- GridView -->
            <asp:GridView ID="gvQuestions" runat="server"
                AutoGenerateColumns="False"
                DataKeyNames="QuestionID, ModuleID"
                CssClass="table table-hover align-middle shadow-sm rounded overflow-hidden"
                OnRowEditing="gvQuestions_RowEditing"
                OnRowUpdating="gvQuestions_RowUpdating"
                OnRowDeleting="gvQuestions_RowDeleting"
                OnRowCancelingEdit="gvQuestions_RowCancelingEdit">

                <HeaderStyle CssClass="bg-wu-gee-teal text-white fw-semibold" />
                <AlternatingRowStyle CssClass="bg-light" />

                <Columns>

                    <asp:BoundField DataField="QuestionID" HeaderText="ID"
                        ReadOnly="True" ItemStyle-Width="70px" />

               
                    <asp:TemplateField HeaderText="Module" ItemStyle-Width="15%">
                        <ItemTemplate>
                            <span class="fw-semibold text-wu-gee-dark-blue">
                                <%# Eval("ModuleName") %>
                            </span>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlModulesEdit" runat="server"
                                DataTextField="ModuleName" DataValueField="ModuleID"
                                CssClass="form-select form-select-sm border-teal" />
                        </EditItemTemplate>
                    </asp:TemplateField>

         
                    <asp:TemplateField HeaderText="Type" ItemStyle-Width="10%">
                        <ItemTemplate>
                            <span class="badge bg-gradient-primary text-black px-3 py-2">
                                <%# Eval("QuestionType") %>
                            </span>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlTypeEdit" runat="server"
                                SelectedValue='<%# Eval("QuestionType").ToString().Trim() %>'
                                CssClass="form-select form-select-sm border-teal">
                                <asp:ListItem Value="MCQ" Text="MCQ" />
                                <asp:ListItem Value="TF" Text="True/False" />
                                <asp:ListItem Value="MS" Text="Multi Select" />
                            </asp:DropDownList>
                        </EditItemTemplate>
                    </asp:TemplateField>

                
                    <asp:TemplateField HeaderText="Question" ItemStyle-Width="40%">
                        <ItemTemplate>
                            <span class="text-muted"><%# Eval("QuestionText") %></span>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtQuestionTextEdit" runat="server"
                                Text='<%# Bind("QuestionText") %>'
                                TextMode="MultiLine" Rows="2"
                                CssClass="form-control form-control-sm border-teal" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    
                    <asp:TemplateField HeaderText="Marks" ItemStyle-Width="10%">
                        <ItemTemplate>
                            <span class="badge bg-light text-dark fs-6 px-3 py-2">
                                <%# Eval("Marks") %>
                            </span>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtMarksEdit" runat="server"
                                Text='<%# Bind("Marks") %>'
                                CssClass="form-control form-control-sm border-teal text-center"
                                TextMode="Number" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:CommandField ShowEditButton="True" ShowDeleteButton="True"
                        ItemStyle-Width="150px" />

                </Columns>
            </asp:GridView>

        </ContentTemplate>
    </asp:UpdatePanel>
</div>



    <div class="mt-5 text-end">
        <a href="AdminDashboard.aspx" class="btn btn-outline-secondary">
            <i class="fa-solid fa-arrow-left me-2"></i>Back to Dashboard
        </a>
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
            border-radius: 10px; overflow: hidden; 

        }
    </style>

</asp:Content>
