<%@ Page Title="Manage Tutor Quiz Options" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ManageTutorOptions.aspx.cs" Inherits="webassign1.ManageTutorOptions" %>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <!-- PAGE HEADER -->
    <div class="admin-header text-center text-white p-4 rounded shadow-sm mb-4">
        <h1 class="fw-bold mb-1">
            <i class="fa-solid fa-sliders me-2"></i>
            Manage Quiz Options
        </h1>
        <p class="mb-0 opacity-75">Edit, add, or remove answer options for this question.</p>
    </div>

    <div class="mb-4">
        <h4 class="text-wu-gee-dark-blue">Question:</h4>
        <p class="lead"><asp:Label ID="lblQuestionText" runat="server" /></p>
        <asp:Literal ID="litMessage" runat="server" />
    </div>

    <!-- ADD OPTION CARD -->
    <div class="card shadow-sm mb-5 border-0 rounded-4">
        <div class="card-header bg-gradient-teal text-white py-3 rounded-top-4">
            <h4 class="mb-0"><i class="fa-solid fa-plus-circle me-2"></i>Add New Option</h4>
        </div>

        <div class="card-body bg-light">
            <div class="row g-3">

                <div class="col-md-8">
                    <asp:Label runat="server" Text="Option Text" CssClass="form-label fw-semibold" />
                    <asp:TextBox ID="txtOptionText" runat="server" CssClass="form-control border-teal shadow-sm" />
                    <asp:RequiredFieldValidator ID="rfvOptionText" runat="server"
                        ControlToValidate="txtOptionText"
                        ErrorMessage="Option text is required."
                        ForeColor="Red"
                        ValidationGroup="AddTutorOption" />
                </div>

                <div class="col-md-2">
                    <asp:Label runat="server" Text="Correct?" CssClass="form-label fw-semibold" />
                    <div class="mt-2">
                        <asp:CheckBox ID="chkIsCorrect" runat="server" CssClass="form-check-input" />
                    </div>
                </div>

                <div class="col-md-2 text-end align-self-end">
                    <asp:Button ID="btnInsertOption" runat="server" Text="Add Option"
                        OnClick="btnInsertOption_Click"
                        CssClass="btn btn-wu-gee-primary px-4"
                        ValidationGroup="AddTutorOption" />
                </div>

            </div>
        </div>
    </div>

    <!-- OPTION LIST -->
    <h3 class="text-wu-gee-dark-blue mb-3">
        <i class="fa-solid fa-list-check me-2"></i>
        Current Options
    </h3>

    <asp:GridView ID="gvTutorOptions" runat="server"
        AutoGenerateColumns="False"
        DataKeyNames="TutorOptionID"
        CssClass="table table-hover align-middle shadow-sm rounded overflow-hidden"
        OnRowDeleting="gvTutorOptions_RowDeleting"
        OnRowEditing="gvTutorOptions_RowEditing"
        OnRowUpdating="gvTutorOptions_RowUpdating"
        OnRowCancelingEdit="gvTutorOptions_RowCancelingEdit">

        <HeaderStyle CssClass="bg-wu-gee-teal text-white fw-semibold" />
        <AlternatingRowStyle CssClass="bg-light" />

        <Columns>

            <asp:BoundField DataField="TutorOptionID" HeaderText="ID" ReadOnly="True" ItemStyle-Width="60px" />

            <asp:TemplateField HeaderText="Option Text" ItemStyle-Width="60%">
                <ItemTemplate>
                    <span class="text-wu-gee-dark-blue fw-semibold">
                        <%# Eval("OptionText") %>
                    </span>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtOptionTextEdit" runat="server"
                        Text='<%# Bind("OptionText") %>'
                        CssClass="form-control form-control-sm border-teal" />
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Correct?" ItemStyle-Width="120px">
                <ItemTemplate>
                    <span class="badge <%# (bool)Eval("IsCorrect") ? "bg-success" : "bg-secondary" %> px-3 py-2">
                        <%# (bool)Eval("IsCorrect") ? "YES" : "NO" %>
                    </span>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:CheckBox ID="chkIsCorrectEdit" runat="server"
                        Checked='<%# Bind("IsCorrect") %>' CssClass="form-check-input" />
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:CommandField 
                ShowEditButton="True" 
                ShowDeleteButton="True" 
                ItemStyle-Width="150px"
                EditText="Edit"
                DeleteText="Delete"
                ControlStyle-CssClass="btn btn-sm btn-outline-secondary me-1" />
        </Columns>

    </asp:GridView>

    <div class="mt-4 text-end">
        <asp:HyperLink ID="lnkBackToQuiz" runat="server"
            CssClass="btn btn-outline-secondary">
            ← Back to Quiz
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
            background-color: rgba(30, 132, 127, 0.08);
        }
        .table {
            border-radius: 10px;
            overflow: hidden;
        }
    </style>

</asp:Content>
