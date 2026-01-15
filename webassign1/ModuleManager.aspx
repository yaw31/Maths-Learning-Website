<%@ Page Title="Module Manager" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="ModuleManager.aspx.cs" Inherits="webassign1.ModuleManager" ValidateRequestMode="Disabled" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <script src="https://cdn.ckeditor.com/4.22.1/standard/ckeditor.js"></script>


    <!-- Header -->
    <div class="admin-header text-center text-white p-4 rounded shadow-sm mb-5">
        <h1 class="fw-bold mb-2"><i class="fa-solid fa-book me-2"></i>Module Catalog Management</h1>
        <p class="lead mb-0">Content Administrator: Manage the core mathematics modules available in the system.</p>
    </div>

    <!-- Add New Module Card -->
    <div class="card shadow-sm mb-5 border-0 rounded-4">
        <div class="card-header bg-gradient-teal text-white py-3 rounded-top-4">
            <h4 class="mb-0"><i class="fa-solid fa-plus-circle me-2"></i>Add New Module</h4>
        </div>
        <div class="card-body bg-light">
            <div class="row g-3">
                <div class="col-md-6">
                    <asp:Label runat="server" Text="Module Name" CssClass="form-label fw-semibold" />
                    <asp:TextBox ID="txtModuleName" runat="server" CssClass="form-control border-teal shadow-sm" />
                    <asp:RequiredFieldValidator ID="rfvModuleName" runat="server"
                        ControlToValidate="txtModuleName" ErrorMessage="Module Name is required."
                        ForeColor="Red" ValidationGroup="AddModule" />
                </div>

                <div class="col-md-6">
                    <asp:Label runat="server" Text="Target Audience" CssClass="form-label fw-semibold" />
                    <asp:DropDownList ID="ddlTargetAudience" runat="server" CssClass="form-select border-teal shadow-sm">
                        <asp:ListItem Text="Primary School" Value="Primary" />
                        <asp:ListItem Text="Secondary School" Value="Secondary" />
                    </asp:DropDownList>
                </div>

                <div class="col-md-12">
                    <asp:Label runat="server" Text="Description" CssClass="form-label fw-semibold" />
                    <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="3"
                        CssClass="form-control border-teal shadow-sm" />
                    <asp:RequiredFieldValidator ID="rfvDescription" runat="server"
                        ControlToValidate="txtDescription" ErrorMessage="Description is required."
                        ForeColor="Red" ValidationGroup="AddModule" />
                </div>

                <div class="col-md-12">
                    <asp:Label runat="server" Text="Lesson Content (HTML or text)" CssClass="form-label fw-semibold" />
                    <asp:TextBox ID="txtLessonContent" runat="server" TextMode="MultiLine" Rows="8" 
                     CssClass="form-control ckeditor shadow-sm" />
                    
                    <asp:RequiredFieldValidator ID="rfvLesson" runat="server"
                        ControlToValidate="txtLessonContent" ErrorMessage="Lesson content is required."
                        ForeColor="Red" ValidationGroup="AddModule" />
                </div>

                <div class="col-12 text-end mt-3">
                    <asp:Button ID="btnInsertModule" runat="server" Text="Add Module"
                        OnClick="btnInsertModule_Click" CssClass="btn btn-wu-gee-primary px-4 py-2" 
                        ValidationGroup="AddModule" />
                </div>
            </div>

            <asp:Literal ID="litInsertMessage" runat="server" />
        </div>
    </div>

    <!-- Existing Modules Table -->
    <div class="table-section mt-5">
        <h2 class="text-wu-gee-dark-blue mb-3"><i class="fa-solid fa-layer-group me-2"></i>Existing Modules</h2>

        <asp:GridView ID="gvModules" runat="server"
            AutoGenerateColumns="False"
            DataKeyNames="ModuleID"
            CssClass="table table-hover align-middle shadow-sm rounded overflow-hidden"
            OnRowEditing="gvModules_RowEditing"
            OnRowUpdating="gvModules_RowUpdating"
            OnRowDeleting="gvModules_RowDeleting"
            OnRowCancelingEdit="gvModules_RowCancelingEdit">

            <HeaderStyle CssClass="bg-wu-gee-teal text-white fw-semibold" />
            <RowStyle CssClass="bg-white" />
            <AlternatingRowStyle CssClass="bg-light" />
            <PagerStyle CssClass="pagination justify-content-center" />

            <Columns>
                <asp:BoundField DataField="ModuleID" HeaderText="ID" ReadOnly="True" />
                <asp:TemplateField HeaderText="Module Name">
                    <ItemTemplate>
                        <span class="fw-semibold"><%# Eval("ModuleName") %></span>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtModuleNameEdit" runat="server" 
                            Text='<%# Bind("ModuleName") %>' CssClass="form-control border-teal" />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Description" ItemStyle-Width="25%">
                    <ItemTemplate>
                        <%# Eval("Description") %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtDescriptionEdit" runat="server" 
                            Text='<%# Bind("Description") %>' CssClass="form-control border-teal" />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Lesson Content">
                    <ItemTemplate>
                        <%# Truncate(Eval("LessonContent"), 50) %>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtLessonContentEdit" runat="server"
                            Text='<%# Bind("LessonContent") %>' TextMode="MultiLine" Rows="6"
                            CssClass="form-control border-teal" />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Audience">
                    <ItemTemplate>
                        <span class="badge bg-gradient-primary text-black px-3 py-2">
                            <%# Eval("TargetAudience") %>
                        </span>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:DropDownList ID="ddlTargetAudienceEdit" runat="server"
                            SelectedValue='<%# Eval("TargetAudience").ToString().Trim() %>'
                            CssClass="form-select border-teal">
                            <asp:ListItem Text="Primary School" Value="Primary" />
                            <asp:ListItem Text="Secondary School" Value="Secondary" />
                        </asp:DropDownList>
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Level">
                    <ItemTemplate>
                        <span class="badge bg-secondary"><%# Eval("DifficultyLevel") %></span>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtDifficultyLevelEdit" runat="server"
                            Text='<%# Bind("DifficultyLevel") %>' CssClass="form-control border-teal" />
                    </EditItemTemplate>
                </asp:TemplateField>

                
                <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" ItemStyle-Width="150px" />
            </Columns>
        </asp:GridView>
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

        .table-section .table {
            border-radius: 10px;
            overflow: hidden;
        }

        .table-hover tbody tr:hover {
            background-color: rgba(30,132,127,0.05);
        }
    </style>

</asp:Content>
