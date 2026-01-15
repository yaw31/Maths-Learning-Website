<%@ Page Title="Achievement Manager" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="AchievementManager.aspx.cs" Inherits="webassign1.AchivementManager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Header -->
    <div class="admin-header text-center text-white p-4 rounded shadow-sm mb-5">
        <h1 class="fw-bold mb-2"><i class="fa-solid fa-medal me-2"></i>Gamification Achievement Management</h1>
        <p class="lead mb-0">Define and manage all achievement badges and their visual triggers.</p>
    </div>

    <!-- Add New Achievement -->
    <div class="card shadow-sm mb-5 border-0 rounded-4">
        <div class="card-header bg-gradient-teal text-white py-3 rounded-top-4">
            <h4 class="mb-0"><i class="fa-solid fa-plus-circle me-2"></i>Define New Badge</h4>
        </div>

        <div class="card-body bg-light">
            <div class="row g-3">
                <div class="col-md-6">
                    <asp:Label runat="server" Text="Achievement Name" CssClass="form-label fw-semibold" />
                    <asp:TextBox ID="txtAchievementName" runat="server" CssClass="form-control border-teal shadow-sm" />
                    <asp:RequiredFieldValidator ID="rfvName" runat="server"
                        ControlToValidate="txtAchievementName"
                        ErrorMessage="Achievement Name is required."
                        ForeColor="Red" ValidationGroup="AddAchievement" />
                </div>

                <div class="col-md-6">
                    <asp:Label runat="server" Text="Upload Badge Image" CssClass="form-label fw-semibold" />
                    <asp:FileUpload ID="fuBadgeImage" runat="server" CssClass="form-control border-teal shadow-sm" />
                    <asp:RequiredFieldValidator ID="rfvBadgeImage" runat="server"
                        ControlToValidate="fuBadgeImage"
                        ErrorMessage="An image is required."
                        ForeColor="Red" ValidationGroup="AddAchievement" />
                </div>

                <div class="col-md-6">
                    <asp:Label runat="server" Text="Trigger Category" CssClass="form-label fw-semibold" />
                    <asp:DropDownList ID="ddlTriggerType" runat="server" CssClass="form-select border-teal shadow-sm">
                        <asp:ListItem Value="" Text="-- No Trigger (Manual) --" />
                        <asp:ListItem Value="StreakDay" Text="Streak Reaches X Days" />
                        <asp:ListItem Value="ModuleCompleted" Text="Total Modules Completed Reaches X" />
                        <asp:ListItem Value="AssignmentSubmitted" Text="Total Assignments Submitted Reaches X" />
                        <asp:ListItem Value="QuizScore" Text="Achieve a Quiz Score Above X%" />
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvTriggerType" runat="server"
                        ControlToValidate="ddlTriggerType" InitialValue=""
                        ErrorMessage="Trigger Category is required."
                        ForeColor="Red" ValidationGroup="AddAchievement" />
                </div>

                <div class="col-md-6">
                    <asp:Label runat="server" Text="Trigger Value (The 'X' Number)" CssClass="form-label fw-semibold" />
                    <asp:TextBox ID="txtTriggerValue" runat="server" TextMode="Number" Text="1"
                        CssClass="form-control border-teal shadow-sm" />
                </div>

                <div class="col-md-12">
                    <asp:Label runat="server" Text="Description" CssClass="form-label fw-semibold" />
                    <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="3"
                        CssClass="form-control border-teal shadow-sm" />
                    <asp:RequiredFieldValidator ID="rfvDescription" runat="server"
                        ControlToValidate="txtDescription" ErrorMessage="Description is required."
                        ForeColor="Red" ValidationGroup="AddAchievement" />
                </div>

                <div class="col-12 text-end">
                    <asp:Button ID="btnInsertAchievement" runat="server" Text="Add Achievement"
                        OnClick="btnInsertAchievement_Click"
                        CssClass="btn btn-wu-gee-primary px-4 py-2"
                        ValidationGroup="AddAchievement" />
                </div>
            </div>

            <asp:Literal ID="litMessage" runat="server" />
        </div>
    </div>

    <!-- Achievement List -->
    <div class="table-section mt-5">
        <h2 class="text-wu-gee-dark-blue mb-3"><i class="fa-solid fa-trophy me-2"></i>Defined Achievements</h2>

        <asp:GridView ID="gvAchievements" runat="server"
            AutoGenerateColumns="False"
            DataKeyNames="AchievementID"
            CssClass="table table-hover align-middle shadow-sm rounded overflow-hidden"
            OnRowEditing="gvAchievements_RowEditing"
            OnRowUpdating="gvAchievements_RowUpdating"
            OnRowDeleting="gvAchievements_RowDeleting"
            OnRowCancelingEdit="gvAchievements_RowCancelingEdit">

            <HeaderStyle CssClass="bg-wu-gee-teal text-white fw-semibold" />
            <AlternatingRowStyle CssClass="bg-light" />

            <Columns>
                <asp:BoundField DataField="AchievementID" HeaderText="ID" ReadOnly="True" ItemStyle-Width="50px" />

                <asp:TemplateField HeaderText="Badge" ItemStyle-Width="70px">
                    <ItemTemplate>
                        <img src='<%# Eval("BadgeURL") %>' class="rounded-circle border border-2 border-teal shadow-sm"
                            style="width: 40px; height: 40px; object-fit: cover;" />
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtBadgeURLEdit" runat="server" Text='<%# Bind("BadgeURL") %>' CssClass="form-control form-control-sm border-teal" />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Name" ItemStyle-Width="20%">
                    <ItemTemplate>
                        <span class="fw-semibold text-wu-gee-dark-blue"><%# Eval("AchievementName") %></span>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtAchievementNameEdit" runat="server" Text='<%# Bind("AchievementName") %>' CssClass="form-control form-control-sm border-teal" />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Description" ItemStyle-Width="40%">
                    <ItemTemplate>
                        <span class="text-muted"><%# Eval("Description") %></span>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtDescriptionEdit" runat="server" Text='<%# Bind("Description") %>'
                            TextMode="MultiLine" Rows="2" CssClass="form-control form-control-sm border-teal" />
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Trigger" ItemStyle-Width="15%">
                    <ItemTemplate>
                        <span class="badge bg-gradient-primary text-black px-3 py-2"><%# Eval("TriggerType") %></span>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:DropDownList ID="ddlTriggerTypeEdit" runat="server"
                            SelectedValue='<%# Eval("TriggerType") == DBNull.Value ? "" : Eval("TriggerType") %>'
                            CssClass="form-select form-select-sm border-teal">
                            <asp:ListItem Value="" Text="-- No Trigger --" />
                            <asp:ListItem Value="StreakDay" Text="StreakDay" />
                            <asp:ListItem Value="ModuleCompleted" Text="ModuleCompleted" />
                            <asp:ListItem Value="AssignmentSubmitted" Text="AssignmentSubmitted" />
                            <asp:ListItem Value="QuizScore" Text="QuizScore" />
                        </asp:DropDownList>
                    </EditItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Value" ItemStyle-Width="10%">
                    <ItemTemplate>
                        <span class="badge bg-light text-dark fs-6"><%# Eval("TriggerValue") %></span>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtTriggerValueEdit" runat="server"
                            Text='<%# Bind("TriggerValue") %>' CssClass="form-control form-control-sm border-teal text-center" TextMode="Number" />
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

    <!-- Style -->
    <style>
        .admin-header {
            background: linear-gradient(135deg, #1c3144, #1e847f);
            border-radius: 20px;
        }
        .bg-gradient-teal { background: linear-gradient(90deg, #1e847f, #3bba9c); }
        .border-teal { border: 1px solid #3bba9c !important; }
        .table-hover tbody tr:hover { background-color: rgba(30,132,127,0.05); }
        .table { border-radius: 10px; overflow: hidden; }
    </style>

</asp:Content>
