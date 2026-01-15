<%@ Page Title="Manage My Courses" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="TutorCourseList.aspx.cs" Inherits="webassign1.TutorCourseList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Header -->
    <div class="tutor-header text-center text-white p-4 rounded shadow-sm mb-5">
        <h1 class="fw-bold mb-2">
            <i class="fa-solid fa-book me-2"></i> My Courses
        </h1>
        <p class="lead mb-0">Create new courses or manage existing ones easily.</p>
    </div>

    <!-- Message -->
    <asp:Literal ID="litMessage" runat="server" />

    <!-- Create Course Card -->
    <div class="card shadow-sm border-0 rounded-4 mb-5">
        <div class="card-header bg-gradient-teal text-white fw-semibold py-3 rounded-top-4">
            <i class="fa-solid fa-plus-circle me-2"></i> Create a New Course
        </div>
        <div class="card-body bg-light">
            <div class="row g-3 align-items-end">
                <div class="col-md-6">
                    <asp:Label runat="server" Text="Course Name" CssClass="form-label fw-semibold" />
                    <asp:TextBox ID="txtCourseName" runat="server" CssClass="form-control" placeholder="Enter course title" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCourseName"
                        ErrorMessage="Course Name is required." ForeColor="Red" ValidationGroup="CreateCourse" />
                </div>
                <div class="col-md-3 d-flex align-items-center">
                    <div class="form-check mt-4">
                        <asp:CheckBox ID="chkIsPublic" runat="server" CssClass="form-check-input" />
                        <label class="form-check-label ms-1 fw-semibold" for="chkIsPublic">
                            Make this course public?
                        </label>
                    </div>
                </div>
                <div class="col-md-3 text-end">
                    <asp:Button ID="btnCreateCourse" runat="server" Text="Create Course"
                        OnClick="btnCreateCourse_Click" CssClass="btn btn-wu-gee-primary w-100 fw-semibold"
                        ValidationGroup="CreateCourse" />
                </div>
            </div>
        </div>
    </div>

    <!-- Course List -->
    <div class="card shadow-sm border-0 rounded-4">
        <div class="card-header bg-gradient-teal text-white fw-semibold py-3 rounded-top-4">
            <i class="fa-solid fa-layer-group me-2"></i> My Existing Courses
        </div>
        <div class="card-body bg-light">
            <asp:GridView ID="gvCourses" runat="server"
                AutoGenerateColumns="False"
                CssClass="table table-hover align-middle rounded shadow-sm overflow-hidden"
                DataKeyNames="CourseID"
                OnRowDeleting="gvCourses_RowDeleting">

                <HeaderStyle CssClass="bg-wu-gee-teal text-white fw-semibold" />
                <AlternatingRowStyle CssClass="bg-white" />
                <RowStyle CssClass="align-middle" />

                <Columns>
                    <asp:BoundField DataField="CourseName" HeaderText="Course Name" ItemStyle-Width="30%" />
                    <asp:BoundField DataField="CourseCode" HeaderText="Course Code" ItemStyle-Width="20%" />

                    <asp:TemplateField HeaderText="Is Public?" ItemStyle-Width="15%">
                        <ItemTemplate>
                            <span class="badge <%# Convert.ToBoolean(Eval("IsPublic")) ? "bg-success" : "bg-secondary" %>">
                                <%# Convert.ToBoolean(Eval("IsPublic")) ? "Public" : "Private" %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Manage" ItemStyle-Width="20%">
                        <ItemTemplate>
                            <a href='CourseManager.aspx?CourseID=<%# Eval("CourseID") %>'
                               class="btn btn-sm btn-outline-wu-gee-primary fw-semibold">
                                <i class="fa-solid fa-pen-to-square me-1"></i> Manage
                            </a>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:CommandField ShowDeleteButton="True"
                        ButtonType="Button"
                        ControlStyle-CssClass="btn btn-sm btn-danger fw-semibold"
                        ItemStyle-Width="15%" />
                </Columns>

                <EmptyDataTemplate>
                    <div class="alert alert-info text-center m-3">
                        You have not created any courses yet.
                    </div>
                </EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>

    <!-- Back Button -->
    <div class="mt-5 text-end">
        <a href="TutorDashboard.aspx" class="btn btn-outline-secondary px-4">
            <i class="fa-solid fa-arrow-left me-2"></i> Back to Dashboard
        </a>
    </div>

    <!-- Styling -->
    <style>
        .tutor-header {
            background: linear-gradient(135deg, #1c3144, #1e847f);
            border-radius: 20px;
        }
        .bg-gradient-teal {
            background: linear-gradient(90deg, #1e847f, #3bba9c);
        }
        .btn-wu-gee-primary {
            background: #1e847f;
            color: #fff;
            border: none;
            border-radius: 8px;
            transition: all 0.3s ease;
        }
        .btn-wu-gee-primary:hover {
            background: #176d68;
            transform: translateY(-2px);
            box-shadow: 0 5px 12px rgba(30, 132, 127, 0.3);
        }
        .btn-outline-wu-gee-primary {
            color: #1e847f;
            border: 2px solid #1e847f;
            border-radius: 8px;
            transition: all 0.3s ease;
        }
        .btn-outline-wu-gee-primary:hover {
            background: #1e847f;
            color: #fff;
            transform: translateY(-2px);
        }
        .table {
            border-radius: 10px;
            overflow: hidden;
        }
        .table-hover tbody tr:hover {
            background-color: rgba(30, 132, 127, 0.06);
        }
        .badge {
            font-size: 0.85rem;
            padding: 0.4em 0.7em;
        }
    </style>

</asp:Content>
