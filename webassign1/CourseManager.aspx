<%@ Page Title="Course Manager" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="CourseManager.aspx.cs" Inherits="webassign1.CourseManager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- HEADER -->
    <div class="course-header text-center text-white p-4 rounded shadow-sm mb-5">
        <h1 class="fw-bold mb-2">
            <i class="fa-solid fa-chalkboard-user me-2"></i>
            Manage Course:
            <asp:Label ID="lblCourseName" runat="server" Text="..."></asp:Label>
        </h1>
        <p class="lead mb-0">
            Course Code:
            <asp:Label ID="lblCourseCode" runat="server"
                CssClass="badge bg-light text-dark px-3 py-2 fs-6 shadow-sm"
                Text="..."></asp:Label>
        </p>
    </div>

    <asp:Literal ID="litMessage" runat="server" />

    <!-- MAIN GRID SECTIONS -->
    <div class="row g-5">

        <!-- LEFT: Modules -->
        <div class="col-lg-6">
            <div class="card border-0 shadow-sm rounded-4">
                <div class="card-header bg-gradient-teal text-white rounded-top-4 fw-semibold">
                    <i class="fa-solid fa-book me-2"></i> Step 1 — Add Modules to this Course
                </div>
                <div class="card-body bg-light">
                    <p>Select available modules (created by the Admin) to include in your course.</p>

                    <div class="input-group mb-3">
                        <asp:DropDownList ID="ddlAvailableModules" runat="server"
                            CssClass="form-select" DataTextField="ModuleName" DataValueField="ModuleID" />
                        <asp:Button ID="btnAddModule" runat="server" Text="Add Module"
                            OnClick="btnAddModule_Click" CssClass="btn btn-wu-gee-primary" />
                    </div>

                    <h5 class="text-wu-gee-dark-blue mt-4 mb-3">Modules Already in this Course</h5>
                    <asp:GridView ID="gvCourseModules" runat="server"
                        AutoGenerateColumns="False"
                        DataKeyNames="ModuleID"
                        CssClass="table table-hover align-middle rounded overflow-hidden shadow-sm"
                        OnRowDeleting="gvCourseModules_RowDeleting">

                        <HeaderStyle CssClass="bg-wu-gee-teal text-white fw-semibold" />
                        <Columns>
                            <asp:BoundField DataField="ModuleName" HeaderText="Module Name" />
                            <asp:BoundField DataField="TargetAudience" HeaderText="Audience" />
                            <asp:CommandField ShowDeleteButton="True" DeleteText="Remove"
                                ControlStyle-CssClass="btn btn-sm btn-danger" />
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="alert alert-info m-2">No modules have been added to this course yet.</div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>
        </div>

        <!-- RIGHT: Students -->
        <div class="col-lg-6">
            <div class="card border-0 shadow-sm rounded-4">
                <div class="card-header bg-gradient-teal text-white rounded-top-4 fw-semibold">
                    <i class="fa-solid fa-user-graduate me-2"></i> Step 2 — Enroll Students
                </div>
                <div class="card-body bg-light">
                    <p>Select an available student from the list to enroll them.</p>

                    <div class="input-group mb-3">
                        <asp:DropDownList ID="ddlAvailableStudents" runat="server"
                            CssClass="form-select" DataTextField="StudentName" DataValueField="UserID" />
                        <asp:Button ID="btnEnrollStudent" runat="server" Text="Enroll Student"
                            OnClick="btnEnrollStudent_Click" CssClass="btn btn-wu-gee-primary" />
                    </div>

                    <h5 class="text-wu-gee-dark-blue mt-4 mb-3">Currently Enrolled Students</h5>
                    <asp:GridView ID="gvEnrolledStudents" runat="server"
                        AutoGenerateColumns="False"
                        DataKeyNames="UserID"
                        CssClass="table table-hover align-middle rounded overflow-hidden shadow-sm"
                        OnRowDeleting="gvEnrolledStudents_RowDeleting">

                        <HeaderStyle CssClass="bg-wu-gee-teal text-white fw-semibold" />
                        <Columns>
                            <asp:BoundField DataField="UserID" HeaderText="Student ID" />
                            <asp:BoundField DataField="Username" HeaderText="Username" />
                            <asp:BoundField DataField="FirstName" HeaderText="First Name" />
                            <asp:BoundField DataField="LastName" HeaderText="Last Name" />
                            <asp:CommandField ShowDeleteButton="True" DeleteText="Un-enroll"
                                ControlStyle-CssClass="btn btn-sm btn-danger" />
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="alert alert-info m-2">No students are enrolled in this course yet.</div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>

    <!-- ASSIGNMENTS / NOTES -->
    <div class="card border-0 shadow-sm rounded-4 mt-5">
        <div class="card-header bg-gradient-teal text-white fw-semibold rounded-top-4">
            <i class="fa-solid fa-clipboard-list me-2"></i> Step 3 — Add Custom Notes & Assignments
        </div>
        <div class="card-body bg-light">
            <p>Add custom quizzes, notes, or assignments that belong only to this course.</p>

            <asp:UpdatePanel ID="upnlAssignmentType" runat="server">
                <ContentTemplate>
                    <div class="row g-3 mb-4">
                        <div class="col-md-5">
                            <asp:Label runat="server" Text="Title (e.g., 'Week 1 Homework')" CssClass="form-label fw-semibold" />
                            <asp:TextBox ID="txtAssignTitle" runat="server" CssClass="form-control" />
                            <asp:RequiredFieldValidator ID="rfvAssignTitle" runat="server"
                                ControlToValidate="txtAssignTitle" ErrorMessage="Title is required."
                                ForeColor="Red" ValidationGroup="SaveAssignment" />
                        </div>
                        <div class="col-md-3">
                            <asp:Label runat="server" Text="Type" CssClass="form-label fw-semibold" />
                            <asp:DropDownList ID="ddlAssignType" runat="server" CssClass="form-select"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlAssignType_SelectedIndexChanged">
                                <asp:ListItem Value="Assignment" Text="Assignment (Text Submission)" />
                                <asp:ListItem Value="Notes" Text="Notes (Read Only)" />
                                <asp:ListItem Value="CustomQuiz" Text="Custom Quiz (MCQ, etc.)" />
                            </asp:DropDownList>
                        </div>
                        <asp:Panel ID="pnlAssignmentFields" runat="server" CssClass="col-md-4">
                            <asp:Label runat="server" Text="Due Date (Optional)" CssClass="form-label fw-semibold" />
                            <asp:TextBox ID="txtAssignDueDate" runat="server" TextMode="Date" CssClass="form-control" />
                            <asp:RequiredFieldValidator ID="rfvAssignNotes" runat="server"
                                ControlToValidate="txtAssignNotes" ErrorMessage="Due Date is required."
                                ForeColor="Red" ValidationGroup="SaveAssignment" />
                        </asp:Panel>
                        <asp:Panel ID="pnlNotesField" runat="server" CssClass="col-md-12">
                            <asp:Label runat="server" Text="Notes / Content" CssClass="form-label fw-semibold" />
                            <asp:TextBox ID="txtAssignNotes" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control" />                       
                        </asp:Panel>
                          <asp:Panel ID="pnlAssignmentFile" runat="server" Visible="True" CssClass="col-md-12">
                            <asp:Label runat="server" Text="Attach File (Optional)" CssClass="form-label fw-semibold" />
                            <asp:FileUpload ID="fuAssignmentFile" runat="server" CssClass="form-control" />
                        </asp:Panel>
                        <div class="col-md-12 text-end">
                            <asp:Button ID="btnSaveAssignment" runat="server" Text="Save Assignment"
                                OnClick="btnSaveAssignment_Click" CssClass="btn btn-wu-gee-primary px-4 fw-semibold" 
                                ValidationGroup="SaveAssignment" />
                        </div>
                    </div>

                    <h5 class="text-wu-gee-dark-blue mt-4 mb-3">Assignments in this Course</h5>
                    <asp:GridView ID="gvAssignments" runat="server"
                        AutoGenerateColumns="False"
                        DataKeyNames="AssignmentID, AssignmentType"
                        CssClass="table table-hover align-middle rounded overflow-hidden shadow-sm"
                        OnRowDeleting="gvAssignments_RowDeleting">

                        <HeaderStyle CssClass="bg-wu-gee-teal text-white fw-semibold" />
                        <Columns>
                            <asp:BoundField DataField="Title" HeaderText="Title" />
                            <asp:BoundField DataField="AssignmentType" HeaderText="Type" />
                            <asp:BoundField DataField="DueDate" HeaderText="Due Date" DataFormatString="{0:yyyy-MM-dd}" />
                            <asp:TemplateField HeaderText="Actions" ItemStyle-CssClass="text-Right">
                                <ItemTemplate>
                                    <asp:HyperLink runat="server"
                                        NavigateUrl='<%# "GradeAssignment.aspx?AssignmentID=" + Eval("AssignmentID") %>'
                                        CssClass="btn btn-sm btn-success"
                                        Visible='<%# Eval("AssignmentType").ToString() == "Assignment" %>'>
                                        View/Grade Submissions
                                    </asp:HyperLink>
                                    <asp:HyperLink runat="server"
                                        NavigateUrl='<%# "GradeAssignment.aspx?AssignmentID=" + Eval("AssignmentID") %>'
                                        CssClass="btn btn-sm btn-info"
                                        Visible='<%# Eval("AssignmentType").ToString() == "CustomQuiz" %>'>
                                        View Results
                                    </asp:HyperLink>
                                    <asp:HyperLink runat="server"
                                        NavigateUrl='<%# "ManageTutorQuiz.aspx?AssignmentID=" + Eval("AssignmentID") %>'
                                        CssClass="btn btn-sm btn-primary ms-1"
                                        Visible='<%# Eval("AssignmentType").ToString() == "CustomQuiz" %>'>
                                        Edit Quiz
                                    </asp:HyperLink>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:CommandField ShowDeleteButton="True"
                                ControlStyle-CssClass="btn btn-sm btn-danger" />
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="alert alert-info m-2">This course has no assignments or notes yet.</div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="btnSaveAssignment" />
                </Triggers>
            </asp:UpdatePanel>
        </div>
    </div>

    <div class="mt-5 text-end">
        <a href="TutorDashboard.aspx" class="btn btn-outline-secondary px-4">
            <i class="fa-solid fa-arrow-left me-2"></i> Back to Dashboard
        </a>
    </div>


    <style>
        .course-header {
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
            box-shadow: 0 6px 12px rgba(30, 132, 127, 0.3);
        }

        .table-hover tbody tr:hover {
            background-color: rgba(30, 132, 127, 0.06);
        }

        .card {
            transition: all 0.3s ease;
        }

        .card:hover {
            transform: translateY(-3px);
            box-shadow: 0 8px 18px rgba(0, 0, 0, 0.1);
        }
    </style>

</asp:Content>
