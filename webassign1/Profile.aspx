<%@ Page Title="My Profile" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="webassign1.Profile" %>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="mb-4 text-wu-gee-dark-blue">My Account Profile</h1>
    <p class="lead">Manage your personal information and account security.</p>
    
    <asp:Literal ID="litMessage" runat="server" />

    <div class="row g-4">
        <!-- Profile Details Section -->
        <div class="col-lg-6" ID="divProfileDetails" runat="server">
            <div class="card shadow-sm h-100">
                <div class="card-header bg-light">
                    <h4>Profile Details</h4>
                </div>
                <div class="card-body">
                    <!-- Username & User ID (Read-only) -->
                    <div class="row g-3 mb-3">
                        <div class="col-md-6">
                            <asp:Label runat="server" Text="Username" CssClass="form-label" />
                            <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" ReadOnly="True" />
                        </div>
                        <div class="col-md-6">
                            <asp:Label runat="server" Text="User ID" CssClass="form-label" />
                            <asp:TextBox ID="txtUserID" runat="server" CssClass="form-control" ReadOnly="True" />
                        </div>
                    </div>

                    <!-- First Name & Last Name -->
                    <div class="row g-3 mb-3">
                        <div class="col-md-6">
                            <asp:Label runat="server" Text="First Name" CssClass="form-label" />
                            <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control" />
                        </div>
                        <div class="col-md-6">
                            <asp:Label runat="server" Text="Last Name" CssClass="form-label" />
                            <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control" />
                        </div>
                    </div>

                    <!-- Email (Read-only) -->
                    <div class="row g-3 mb-3">
                        <div class="col-md-12">
                            <asp:Label runat="server" Text="Email" CssClass="form-label" />
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" ReadOnly="True" />
                        </div>
                    </div>

                    <!-- Gender & Country Dropdown -->
                    <div class="row g-3 mb-3">
                        <div class="col-md-6">
                            <asp:Label runat="server" Text="Gender" CssClass="form-label" />
                            <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select">
                                <asp:ListItem Value="" Text="-- Select --" />
                                <asp:ListItem Value="M" Text="Male" />
                                <asp:ListItem Value="F" Text="Female" />
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-6">
                            <asp:Label runat="server" Text="Country" CssClass="form-label" />
                            <asp:DropDownList ID="ddlCountry" runat="server" CssClass="form-select" AppendDataBoundItems="true" />
                        </div>
                    </div>

                </div>
                <div class="card-footer text-end">
                    <asp:Button ID="btnUpdateProfile" runat="server" Text="Update Profile" OnClick="btnUpdateProfile_Click" CssClass="btn btn-wu-gee-primary" />
                </div>
            </div>
        </div>

        <!-- Change Password Section -->
        <div class="col-lg-6" ID="divChangePassword" runat="server">
            <div class="card shadow-sm h-100">
                <div class="card-header bg-light">
                    <h4>Change Password</h4>
                </div>
                <div class="card-body">
                    <!-- Current Password -->
                    <div class="mb-3">
                        <asp:Label runat="server" Text="Current Password" CssClass="form-label" />
                        <asp:TextBox ID="txtOldPassword" runat="server" TextMode="Password" CssClass="form-control" />
                    </div>
                    <!-- New Password -->
                    <div class="mb-3">
                        <asp:Label runat="server" Text="New Password" CssClass="form-label" />
                        <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password" CssClass="form-control" />
                    </div>
                    <!-- Confirm New Password -->
                    <div class="mb-3">
                        <asp:Label runat="server" Text="Confirm New Password" CssClass="form-label" />
                        <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" CssClass="form-control" />
                    </div>
                    <!-- Validator -->
                    <asp:CompareValidator ID="cvPassword" runat="server" 
                        ControlToValidate="txtConfirmPassword" 
                        ControlToCompare="txtNewPassword" 
                        ErrorMessage="New passwords do not match." 
                        ForeColor="Red" />
                </div>
                <div class="card-footer text-end">
                    <asp:Button ID="btnChangePassword" runat="server" Text="Change Password" OnClick="btnChangePassword_Click" CssClass="btn btn-danger" />
                </div>
            </div>
        </div>

        <!-- Parent Account Linking-->
        <asp:Panel ID="pnlParentLink" runat="server" Visible="False" CssClass="col-lg-6">
            <div class="card shadow-sm h-100">
                <div class="card-header bg-light">
                    <h4>Link to Parent Account</h4>
                </div>
                <div class="card-body">
                    <p class="text-muted">Generate a one-time code to give to your parent. The code is valid for 24 hours.</p>
                    <div class="input-group mb-3">
                        <asp:TextBox ID="txtLinkCode" runat="server" CssClass="form-control" ReadOnly="True" placeholder="No code generated..." />
                        <asp:Button ID="btnGenerateCode" runat="server" Text="Generate New Code" 
                            OnClick="btnGenerateCode_Click" CssClass="btn btn-wu-gee-primary" />
                    </div>
                    <asp:Literal ID="litCodeMessage" runat="server" />
                </div>
            </div>
        </asp:Panel>
    </div>



<style>
/* Card Styling */
.card {
    border: none;
    border-radius: 15px;
    box-shadow: 0 4px 10px rgba(0,0,0,0.1);
    transition: all 0.3s ease;
}

.card:hover {
    transform: translateY(-5px);
    box-shadow: 0 8px 20px rgba(0,0,0,0.15);
}

/* Input Fields */
.form-control:focus, .form-select:focus {
    border-color: #1e847f;
    box-shadow: 0 0 0 0.2rem rgba(30, 132, 127, 0.25);
}

.input-group .form-control {
    max-width: 75%;
}

/* Buttons */
.btn-wu-gee-primary {
    background: linear-gradient(90deg, #1e847f, #3bba9c);
    color: white;
    border: none;
    transition: transform 0.3s ease;
}

.btn-wu-gee-primary:hover {
    transform: translateY(-3px) scale(1.03);
    box-shadow: 0 8px 20px rgba(30,132,127,0.3);
}

.btn-danger {
    background-color: #e74c3c;
    border: none;
    transition: transform 0.3s ease;
}

.btn-danger:hover {
    transform: translateY(-3px) scale(1.03);
    box-shadow: 0 8px 20px rgba(231, 76, 60, 0.3);
}

/* Parent Linking Section */
#pnlParentLink {
    background-color: #f7f7f7;
    border-radius: 10px;
    padding: 20px;
}

#pnlParentLink .card-header {
    background-color: #1e847f;
    color: white;
    font-weight: bold;
}
</style>
</asp:Content>