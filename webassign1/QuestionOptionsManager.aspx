<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="QuestionOptionsManager.aspx.cs" Inherits="webassign1.QuestionOptionsManager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="mb-4 text-wu-gee-dark-blue">Manage Question Options</h1>
    <asp:Label ID="lblQuestionText" runat="server" CssClass="lead" />
    <asp:Literal ID="litMessage" runat="server" />
    <hr />

    <div class="card shadow-sm mb-4">
        <div class="card-header bg-light">
            <h4>Add New Option</h4>
        </div>
        <div class="card-body">
            <div class="row g-3">
                <div class="col-md-8">
                    <asp:Label runat="server" Text="Option Text (e.g., 'Paris' or 'True')" />
                    <asp:TextBox ID="txtOptionText" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-2">
                    <asp:Label runat="server" Text="Is this correct?" />
                    <asp:CheckBox ID="chkIsCorrect" runat="server" CssClass="form-check-input" />
                </div>
                <div class="col-md-2 text-end">
                    <asp:Button ID="btnInsertOption" runat="server" Text="Add Option" OnClick="btnInsertOption_Click" CssClass="btn btn-success" />
                </div>
            </div>
        </div>
    </div>

    <h3 class="mt-4 text-wu-gee-dark-blue">Current Options</h3>
    <asp:GridView ID="gvOptions" runat="server"
        AutoGenerateColumns="False"
        DataKeyNames="OptionID"
        CssClass="table table-striped table-bordered"
        OnRowDeleting="gvOptions_RowDeleting"
        OnRowEditing="gvOptions_RowEditing"
        OnRowUpdating="gvOptions_RowUpdating"
        OnRowCancelingEdit="gvOptions_RowCancelingEdit">
        <Columns>
            <asp:BoundField DataField="OptionID" HeaderText="ID" ReadOnly="True" />
            
            <asp:TemplateField HeaderText="Option Text">
                <ItemTemplate>
                    <asp:Label runat="server" Text='<%# Eval("OptionText") %>'></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtOptionTextEdit" runat="server" Text='<%# Bind("OptionText") %>' CssClass="form-control" />
                </EditItemTemplate>
            </asp:TemplateField>
            
            <asp:TemplateField HeaderText="Is Correct?">
                <ItemTemplate>
                    <asp:CheckBox ID="chkIsCorrectDisplay" runat="server" Checked='<%# Eval("IsCorrect") %>' Enabled="false" />
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:CheckBox ID="chkIsCorrectEdit" runat="server" Checked='<%# Bind("IsCorrect") %>' />
                </EditItemTemplate>
            </asp:TemplateField>
            
            <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
        </Columns>
    </asp:GridView>
    <div class="mt-4 text-end">
     <a href="QuestionManager.aspx" class="btn btn-outline-secondary mt-3">← Back to Questions</a>
     </div>
</asp:Content>
