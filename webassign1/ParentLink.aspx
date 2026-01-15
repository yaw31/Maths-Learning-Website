<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ParentLink.aspx.cs" Inherits="webassign1.ParentLink" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="mb-4 text-wu-gee-dark-blue">Link Student Account</h1>
    <p class="lead">Enter the account details of the student you wish to monitor.</p>

    <div class="card p-4 shadow-sm" style="max-width: 500px;">
        <div class="mb-3">
            <asp:Label runat="server" Text="Student Link Code" CssClass="form-label" />
            <asp:TextBox ID="txtLinkCode" runat="server" CssClass="form-control" 
                placeholder="Enter the 6-character code" />
        </div>
        <asp:Button ID="btnLinkAccount" runat="server" Text="Link Account" 
            OnClick="btnLinkAccount_Click" CssClass="btn btn-wu-gee-primary" />
        <asp:Literal ID="litMessage" runat="server" />
    </div>
    <div class="mt-4 text-end">
    <a href="ParentDashboard.aspx" class="btn btn-outline-secondary px-4">
        <i class="fa-solid fa-arrow-left me-2"></i> Back to Dashboard
    </a>
</div>
</asp:Content>
