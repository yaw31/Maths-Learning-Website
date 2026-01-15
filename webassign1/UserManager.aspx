<%@ Page Title="User Manager" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="UserManager.aspx.cs" Inherits="webassign1.UserManager" %>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Header -->
    <div class="admin-header text-center text-white p-4 rounded shadow-sm mb-5">
        <h1 class="fw-bold mb-2"><i class="fa-solid fa-users-gear me-2"></i>System User Management</h1>
        <p class="lead mb-0">Manage all user accounts, roles, and access permissions.</p>
    </div>

    <!-- Message -->
    <asp:Literal ID="litMessage" runat="server" />
    

    <!-- Create User Card -->
    <div class="card shadow-sm mb-5 border-0 rounded-4">
    <div class="card-header bg-gradient-teal text-white py-3 rounded-top-4">
        <h4 class="mb-0"><i class="fa-solid fa-user-plus me-2"></i>Create New Account</h4>
    </div>

    <asp:UpdatePanel ID="upnlCreateUser" runat="server">
        <ContentTemplate>
            <div class="card-body bg-light">
                <div class="row g-3">
                <asp:Literal ID="litInsertUserMessage" runat="server" />
                    <div class="col-md-3">
                        <asp:Label runat="server" Text="Username" CssClass="form-label fw-semibold" />
                        <asp:TextBox ID="txtNewUsername" runat="server" CssClass="form-control border-teal shadow-sm" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNewUsername"
                            ErrorMessage="Username is required." ForeColor="Red" ValidationGroup="CreateUser" />
                    </div>
                    <div class="col-md-3">
                        <asp:Label runat="server" Text="Password" CssClass="form-label fw-semibold" />
                        <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password" CssClass="form-control border-teal shadow-sm"
                            OnPreRender="txtNewPassword_PreRender" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNewPassword"
                            ErrorMessage="Password is required." ForeColor="Red" ValidationGroup="CreateUser" />
                    </div>
                    <div class="col-md-3">
                        <asp:Label runat="server" Text="First Name" CssClass="form-label fw-semibold" />
                        <asp:TextBox ID="txtNewFirstName" runat="server" CssClass="form-control border-teal shadow-sm" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNewFirstName"
                            ErrorMessage="First Name is required." ForeColor="Red" ValidationGroup="CreateUser" />
                    </div>
                    <div class="col-md-3">
                        <asp:Label runat="server" Text="Last Name" CssClass="form-label fw-semibold" />
                        <asp:TextBox ID="txtNewLastName" runat="server" CssClass="form-control border-teal shadow-sm" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNewLastName"
                            ErrorMessage="Last Name is required." ForeColor="Red" ValidationGroup="CreateUser" />
                    </div>
                    <div class="col-md-3">
                        <asp:Label runat="server" Text="Email" CssClass="form-label fw-semibold" />
                        <asp:TextBox ID="txtNewEmail" runat="server" CssClass="form-control border-teal shadow-sm" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNewEmail"
                            ErrorMessage="Email is required." ForeColor="Red" ValidationGroup="CreateUser" />
                    </div>

                    <div class="col-md-3">
                        <asp:Label runat="server" Text="Gender" CssClass="form-label fw-semibold" />
                        <asp:DropDownList ID="ddlNewGender" runat="server" CssClass="form-select border-teal shadow-sm" >
                            <asp:ListItem Value="" Text="-- Select Gender --" />
                            <asp:ListItem Value="M" Text="Male" />
                            <asp:ListItem Value="F" Text="Female" />
                           </asp:DropDownList>
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlNewGender"
                            InitialValue="" ErrorMessage="Gender is required." ForeColor="Red" ValidationGroup="CreateUser" />
                    </div>

                    <div class="col-md-3">
                        <asp:Label runat="server" Text="Country" CssClass="form-label fw-semibold" />
                        <asp:DropDownList ID="ddlNewCountry" runat="server" CssClass="form-select border-teal shadow-sm" AppendDataBoundItems="true" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlNewCountry"
                            InitialValue="" ErrorMessage="Country is required." ForeColor="Red" ValidationGroup="CreateUser" />
                    </div>

                    <div class="col-md-3">
                        <asp:Label runat="server" Text="Role" CssClass="form-label fw-semibold" />
                        <asp:DropDownList ID="ddlNewRole" runat="server" CssClass="form-select border-teal shadow-sm"
                            OnSelectedIndexChanged="ddlNewRole_SelectedIndexChanged" AutoPostBack="true" >
                                <asp:ListItem Value="" Text="-- Select Role --" />
                                <asp:ListItem Value="STUDENT" Text="Student" /> 
                                <asp:ListItem Value="TUTOR" Text="Tutor" /> 
                                <asp:ListItem Value="PARENT" Text="Parent" />
                                <asp:ListItem Value="CONTENTADMIN" Text="Content Admin" />
                                <asp:ListItem Value="SYSTEMADMIN" Text="System Admin" />
                            </asp:DropDownList>
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlNewRole"
                            InitialValue="" ErrorMessage="Role is required." ForeColor="Red" ValidationGroup="CreateUser" />
                    </div>
                    
                    <asp:Panel ID="pnlNewStudentType" runat="server" Visible="False" CssClass="col-md-6">
                        <asp:Label runat="server" Text="Student Type (if Role is Student)" CssClass="form-label fw-semibold" />
                        <asp:DropDownList ID="ddlNewStudentType" runat="server" CssClass="form-select border-teal shadow-sm">
                            <asp:ListItem Value="Primary" Text="Primary" />
                            <asp:ListItem Value="Secondary" Text="Secondary" />
                        </asp:DropDownList>
                    </asp:Panel>

                    <div class="col-12 text-end mt-3">
                        <asp:Button ID="btnInsertNewUser" runat="server" Text="Create User"
                            OnClick="btnInsertNewUser_Click"
                            CssClass="btn btn-wu-gee-primary px-4 py-2"
                            ValidationGroup="CreateUser" />
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>

    <!-- Existing Users -->
    <h2 class="text-wu-gee-dark-blue mb-3"><i class="fa-solid fa-table-list me-2"></i>Existing Users</h2>
    <asp:UpdatePanel ID="upnlUserGrid" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
        <asp:GridView ID="gvUsers" runat="server"
            AutoGenerateColumns="False" DataKeyNames="UserID"
            CssClass="table table-hover align-middle shadow-sm rounded overflow-hidden"
            OnRowEditing="gvUsers_RowEditing"
            OnRowUpdating="gvUsers_RowUpdating"
            OnRowDeleting="gvUsers_RowDeleting"
            OnRowCancelingEdit="gvUsers_RowCancelingEdit">

            <HeaderStyle CssClass="bg-wu-gee-teal text-white fw-semibold" />
            <AlternatingRowStyle CssClass="bg-light" />

            <Columns>
                <asp:BoundField DataField="UserID" HeaderText="ID" ReadOnly="True" ItemStyle-Width="70px" />

                <asp:TemplateField HeaderText="Username">
                    <ItemTemplate><asp:Label runat="server" Text='<%# Eval("Username") %>'></asp:Label></ItemTemplate>
                    <EditItemTemplate><asp:TextBox ID="txtUsernameEdit" runat="server" Text='<%# Bind("Username") %>' CssClass="form-control border-teal" /></EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Email">
                    <ItemTemplate><asp:Label runat="server" Text='<%# Eval("Email") %>'></asp:Label></ItemTemplate>
                    <EditItemTemplate><asp:TextBox ID="txtEmailEdit" runat="server" Text='<%# Bind("Email") %>' CssClass="form-control border-teal" /></EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="First Name">
                    <ItemTemplate><asp:Label runat="server" Text='<%# Eval("FirstName") %>'></asp:Label></ItemTemplate>
                    <EditItemTemplate><asp:TextBox ID="txtFirstNameEdit" runat="server" Text='<%# Bind("FirstName") %>' CssClass="form-control border-teal" /></EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Last Name">
                    <ItemTemplate><asp:Label runat="server" Text='<%# Eval("LastName") %>'></asp:Label></ItemTemplate>
                    <EditItemTemplate><asp:TextBox ID="txtLastNameEdit" runat="server" Text='<%# Bind("LastName") %>' CssClass="form-control border-teal" /></EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Gender" ItemStyle-Width="90px">
                    <ItemTemplate><asp:Label runat="server" Text='<%# Eval("Gender") %>'></asp:Label></ItemTemplate>
                    <EditItemTemplate>
                        <asp:DropDownList ID="ddlGenderEdit" runat="server" SelectedValue='<%# Eval("Gender").ToString().Trim() %>' CssClass="form-select border-teal">
                            <asp:ListItem Value="M" Text="Male" />
                            <asp:ListItem Value="F" Text="Female" />
                            <asp:ListItem Value="Other" Text="Other" />
                        </asp:DropDownList>
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Country">
                    <ItemTemplate><asp:Label runat="server" Text='<%# Eval("Country") %>'></asp:Label></ItemTemplate>
                    <EditItemTemplate>
                        <asp:DropDownList ID="ddlCountryEdit" runat="server" CssClass="form-select border-teal" AppendDataBoundItems="true" />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Role" ItemStyle-Width="150px">
                    <ItemTemplate><span class="badge bg-gradient-primary text-black px-3 py-2"><%# Eval("Role") %></span></ItemTemplate>
                    <EditItemTemplate>
                        <asp:DropDownList ID="ddlRoleEdit" runat="server" SelectedValue='<%# Eval("Role").ToString().Trim().ToUpper() %>' CssClass="form-select border-teal">
                            <asp:ListItem Value="STUDENT" Text="Student" />
                            <asp:ListItem Value="TUTOR" Text="Tutor" />
                            <asp:ListItem Value="PARENT" Text="Parent" />
                            <asp:ListItem Value="CONTENTADMIN" Text="Content Admin" />
                            <asp:ListItem Value="SYSTEMADMIN" Text="System Admin" />
                        </asp:DropDownList>
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Type" ItemStyle-Width="110px">
                    <ItemTemplate><asp:Label runat="server" Text='<%# Eval("StudentType") %>'></asp:Label></ItemTemplate>
                    <EditItemTemplate>
                        <asp:Panel ID="pnlStudentType" runat="server" Visible='<%# Eval("Role").ToString().Trim().ToUpper() == "STUDENT" %>'>
                            <asp:DropDownList ID="ddlStudentTypeEdit" runat="server"
                                SelectedValue='<%# Eval("StudentType") == DBNull.Value ? "" : Eval("StudentType").ToString().Trim() %>'
                                CssClass="form-select border-teal">
                                <asp:ListItem Value="" Text="N/A" />
                                <asp:ListItem Value="Primary" Text="Primary" />
                                <asp:ListItem Value="Secondary" Text="Secondary" />
                            </asp:DropDownList>
                        </asp:Panel>
                        <asp:Label runat="server" Visible='<%# Eval("Role").ToString().Trim().ToUpper() != "STUDENT" %>' Text="N/A" />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" ItemStyle-Width="150px" />
            </Columns>
        </asp:GridView>
        </ContentTemplate>
   </asp:UpdatePanel>
    <div class="mt-4 text-end">
        <a href="AdminDashboard.aspx" class="btn btn-outline-secondary px-4">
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
            background-color: rgba(30, 132, 127, 0.05);
        }

        .table {
            border-radius: 10px;
            overflow: hidden;
        }
    </style>

</asp:Content>
