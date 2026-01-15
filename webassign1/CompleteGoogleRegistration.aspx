<%@ Page Title="Complete Your Account" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CompleteGoogleRegistration.aspx.cs" Inherits="webassign1.CompleteGoogleRegistration" %>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div style="max-width: 600px; margin: 50px auto; padding: 30px; border: 1px solid #ccc; border-radius: 8px; box-shadow: 0 4px 10px rgba(0,0,0,0.1);">
        <h2 class="text-center text-wu-gee-dark-blue mb-4">Complete Your WuGee Account</h2>
        <p class="text-center text-muted">Welcome! We've received your Google info. Please add these last few details to finish setup.</p>
        <hr />
        
        <asp:Literal ID="litMessage" runat="server" />

        <div class="mb-3">
            <asp:Label runat="server" Text="Email (from Google)" CssClass="form-label" />
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" ReadOnly="True" />
        </div>
        <div class="row g-3">
            <div class="col-md-6">
                <asp:Label runat="server" Text="First Name (from Google)" CssClass="form-label" />
                <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control" />
            </div>
            <div class="col-md-6">
                <asp:Label runat="server" Text="Last Name (from Google)" CssClass="form-label" />
                <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control" />
            </div>
        </div>

        <asp:UpdatePanel ID="upnlDynamicFields" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="row g-3 mt-2">
                    <div class="col-md-6">
                        <asp:Label runat="server" Text="Gender" CssClass="form-label fw-bold" />
                        <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select">
                            <asp:ListItem Value="" Text="-- Select Gender --" />
                            <asp:ListItem Value="M" Text="Male" />
                            <asp:ListItem Value="F" Text="Female" />
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlGender" InitialValue="" ErrorMessage="Gender is required." ForeColor="Red" ValidationGroup="GoogleRegister" />
                    </div>

                    <div class="col-md-6">
                        <asp:Label runat="server" Text="Country" CssClass="form-label fw-bold" />
                        <asp:DropDownList ID="ddlCountry" runat="server" CssClass="form-select" AppendDataBoundItems="true" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlCountry" InitialValue="" ErrorMessage="Country is required." ForeColor="Red" ValidationGroup="GoogleRegister" />
                    </div>

                    <div class="col-md-12">
                        <asp:Label runat="server" Text="I am a:" CssClass="form-label fw-bold" />
                        <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-select" AutoPostBack="True" OnSelectedIndexChanged="ddlRole_SelectedIndexChanged">
                            <asp:ListItem Value="" Text="-- Select Your Role --" />
                            <asp:ListItem Value="Student" Text="Student" />
                            <asp:ListItem Value="Parent" Text="Parent" />
                            <asp:ListItem Value="Tutor" Text="Tutor" />
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlRole" InitialValue="" ErrorMessage="Please select a role." ForeColor="Red" ValidationGroup="GoogleRegister" />
                    </div>
                    
                    <asp:Panel ID="pnlStudentType" runat="server" Visible="False" CssClass="col-12 mt-3">
                        <asp:Label runat="server" Text="Student Level:" CssClass="form-label fw-bold" />
                        <asp:DropDownList ID="ddlStudentType" runat="server" CssClass="form-select">
                            <asp:ListItem Value="Primary" Text="Primary School" />
                            <asp:ListItem Value="Secondary" Text="Secondary School" />
                        </asp:DropDownList>
                    </asp:Panel>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel> <asp:ValidationSummary ID="vsGoogleRegister" runat="server" HeaderText="Please fix the following:" ForeColor="Red" ValidationGroup="GoogleRegister" />
        
        <asp:Button ID="btnCompleteRegistration" runat="server" Text="Complete Registration" 
            OnClick="btnCompleteRegistration_Click" 
            CssClass="btn btn-success btn-lg w-100 mt-4" 
            ValidationGroup="GoogleRegister" />
    </div>
</asp:Content>