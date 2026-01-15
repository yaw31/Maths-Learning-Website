<%@ Page Title="Manage Competition Options" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="ManageCompetitionOptions.aspx.cs" Inherits="webassign1.ManageCompetitionOptions" %>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Header -->
    <div class="admin-header text-center text-white p-4 rounded shadow-sm mb-5">
        <h1 class="fw-bold mb-2"><i class="fa-solid fa-sliders me-2"></i>Manage Quiz Options</h1>
        <p class="lead mb-0">Add, edit, or remove answer options for this competition question.</p>
    </div>

    <!-- Question Display -->
    <div class="mb-4">
        <h5 class="fw-semibold text-wu-gee-dark-blue">Current Question:</h5>
        <div class="alert alert-info shadow-sm">
            <i class="fa-solid fa-circle-question text-wu-gee-teal me-2"></i>
            <asp:Label ID="lblQuestionText" runat="server" CssClass="fw-semibold" />
        </div>
        <asp:Literal ID="litMessage" runat="server" />
    </div>

    <!-- Add Option Card -->
    <div class="card shadow-sm mb-5 border-0 rounded-4">
        <div class="card-header bg-gradient-teal text-white py-3 rounded-top-4">
            <h4 class="mb-0"><i class="fa-solid fa-plus-circle me-2"></i>Add New Option</h4>
        </div>
        <div class="card-body bg-light">
            <div class="row g-3 align-items-center">
                <div class="col-md-8">
                    <asp:Label runat="server" Text="Option Text (e.g., 'Paris' or 'True')" CssClass="form-label fw-semibold" />
                    <asp:TextBox ID="txtOptionText" runat="server" CssClass="form-control border-teal shadow-sm" />
                    <asp:RequiredFieldValidator ID="rfvOptionText" runat="server"
                        ControlToValidate="txtOptionText"
                        ErrorMessage="Option text is required."
                        ForeColor="Red"
                        ValidationGroup="AddCompOption" />
                </div>

                <div class="col-md-2 text-center">
                    <asp:Label runat="server" Text="Is this correct?" CssClass="form-label fw-semibold d-block" />
                    <asp:CheckBox ID="chkIsCorrect" runat="server" CssClass="form-check-input fs-5" />
                </div>

                <div class="col-md-2 text-end">
                    <asp:Button ID="btnInsertOption" runat="server" Text="Add Option"
                        OnClick="btnInsertOption_Click"
                        CssClass="btn btn-wu-gee-primary px-4"
                        ValidationGroup="AddCompOption" />
                </div>
            </div>
        </div>
    </div>

    <!-- Options Table -->
    <h3 class="text-wu-gee-dark-blue mb-3"><i class="fa-solid fa-list-check me-2"></i>Current Options</h3>
    <asp:GridView ID="gvCompetitionOptions" runat="server"
        AutoGenerateColumns="False"
        DataKeyNames="CompetitionOptionID"
        CssClass="table table-hover align-middle shadow-sm rounded overflow-hidden"
        OnRowDeleting="gvCompetitionOptions_RowDeleting"
        OnRowEditing="gvCompetitionOptions_RowEditing"
        OnRowUpdating="gvCompetitionOptions_RowUpdating"
        OnRowCancelingEdit="gvCompetitionOptions_RowCancelingEdit">

        <HeaderStyle CssClass="bg-wu-gee-teal text-white fw-semibold" />
        <AlternatingRowStyle CssClass="bg-light" />

        <Columns>
            <asp:BoundField DataField="CompetitionOptionID" HeaderText="ID" ReadOnly="True" ItemStyle-Width="60px" />

            <asp:TemplateField HeaderText="Option Text" ItemStyle-Width="60%">
                <ItemTemplate>
                    <asp:Label runat="server" Text='<%# Eval("OptionText") %>'></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtOptionTextEdit" runat="server" Text='<%# Bind("OptionText") %>'
                        CssClass="form-control border-teal shadow-sm" />
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Is Correct?" ItemStyle-Width="120px">
                <ItemTemplate>
                    <span class='<%# (bool)Eval("IsCorrect") ? "badge bg-success" : "badge bg-secondary" %>'>
                        <%# (bool)Eval("IsCorrect") ? "✔ True" : "✖ False" %>
                    </span>
                </ItemTemplate>
                <EditItemTemplate>
                    <div class="form-check text-center">
                        <asp:CheckBox ID="chkIsCorrectEdit" runat="server" Checked='<%# Bind("IsCorrect") %>' CssClass="form-check-input" />
                    </div>
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" ItemStyle-Width="150px" />
        </Columns>

        <EmptyDataTemplate>
            <div class="alert alert-info text-center m-3">No options added for this question yet.</div>
        </EmptyDataTemplate>
    </asp:GridView>

    <div class="mt-4 text-end">
        <asp:HyperLink ID="lnkBackToQuiz" runat="server"
            CssClass="btn btn-outline-secondary px-4">
            <i class="fa-solid fa-arrow-left me-2"></i>Back to Quiz
        </asp:HyperLink>
    </div>

    <!-- Styling -->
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
            background-color: rgba(30, 132, 127, 0.05);
        }

        .table {
            border-radius: 10px;
            overflow: hidden;
        }
    </style>
</asp:Content>
