<%@ Page Title="Verify Your Email" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="VerifyEmail.aspx.cs" Inherits="webassign1.VerifyEmail" %>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="login-hero d-flex align-items-center justify-content-center">
        <div class="login-card p-4 p-md-5 shadow-lg text-center">
            <h2 class="fw-bold text-wu-gee-dark-blue">Account Verification</h2>
            <hr />
            <asp:Literal ID="litMessage" runat="server" />
        </div>
    </div>
</asp:Content>