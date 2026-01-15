<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ViewCourse.aspx.cs" Inherits="webassign1.ViewCourse" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="mb-2 text-wu-gee-dark-blue fw-bold">
    <asp:Label ID="lblCourseName" runat="server" />
</h1>
<p class="lead text-muted">
    Taught by: <asp:Label ID="lblTutorName" runat="server" />
</p>

<asp:Literal ID="litMessage" runat="server" />
<hr class="mb-4" />

<div class="row g-5">

    <!-- LEFT: Course Modules -->
    <div class="col-lg-7">
        <h3 class="text-wu-gee-teal fw-semibold">
            <i class="fa-solid fa-book me-2"></i> Course Modules
        </h3>
        <p class="text-muted mb-4">Click a module to begin learning & attempt quizzes.</p>

        <asp:Repeater ID="rptCourseModules" runat="server">
            <ItemTemplate>

                <div class="card shadow-sm border-0 rounded-4 mb-3 module-card">
                    <div class="card-body py-3 px-4">

                        <div class="d-flex justify-content-between align-items-center">
                            
                            <!-- Module Name & Audience -->
                            <div>
                                <h5 class="fw-bold text-wu-gee-dark-blue mb-1">
                                    <%# Eval("ModuleName") %>
                                </h5>
                                <span class="badge bg-gradient-primary text-black px-3 py-2 shadow-sm">
                                    <%# Eval("TargetAudience") %>
                                </span>
                            </div>

                            <!-- Start Button -->
                            <a href='TakeQuiz.aspx?ModuleID=<%# Eval("ModuleID") %>&CourseID=<%# Eval("CourseID") %>' 
                               class="btn btn-wu-gee-primary px-4 py-2 shadow-sm">
                                Start Module →
                            </a>

                        </div>

                    </div>
                </div>

            </ItemTemplate>
        </asp:Repeater>

        <asp:Panel ID="pnlNoModules" runat="server" Visible="False">
            <div class="alert alert-info p-2">This course has no modules yet.</div>
        </asp:Panel>
    </div>


    <!-- RIGHT: Assignments + Notes -->
    <div class="col-lg-5">

        <!-- Assignments -->
        <h3 class="text-wu-gee-teal fw-semibold">
            <i class="fa-solid fa-list-check me-2"></i> Assignments & Quizzes
        </h3>
        <p class="text-muted mb-4">Your tutor’s custom tasks for this course.</p>

        <asp:Repeater ID="rptAssignments" runat="server">
            <ItemTemplate>
                <div class="card shadow-sm mb-3">
                    <div class="card-header">
                        <strong><%# Eval("Title") %></strong>
                        <span class="badge bg-info float-end"><%# Eval("AssignmentType") %></span>
                    </div>
                    <div class="card-body">
                         <p class="card-text"><%# Eval("Notes") %></p>
                 
                         <asp:Panel runat="server" Visible='<%# !string.IsNullOrEmpty(Eval("TutorFileName").ToString()) %>'>
                             <hr />
                             <strong>Attached File:</strong>
                             <asp:HyperLink runat="server"
                                 NavigateUrl='<%# ResolveUrl(Eval("TutorFilePath").ToString()) %>' 
                                 Text='<%# Eval("TutorFileName") %>' 
                                 Target="_blank"
                                 CssClass="btn btn-sm btn-outline-primary ms-2">
                                 <i class="fa fa-download me-1"></i> Download
                             </asp:HyperLink>
                         </asp:Panel>
                         <br />
                         <small class="text-muted">Due: <%# Eval("DueDate", "{0:yyyy-MM-dd}") %></small>
                    </div>
                    <div class="card-footer">
                        <a href='<%# GetStudentActionUrl(Eval("AssignmentID"), Eval("AssignmentType")) %>' 
                           class="btn btn-sm btn-wu-gee-primary">
                            <%# GetStudentActionText(Eval("AssignmentType"), Eval("HasSubmitted")) %>
                        </a>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>

        <asp:Panel ID="pnlNoAssignments" runat="server" Visible="False">
            <div class="alert alert-info p-2">No assignments or quizzes have been added yet.</div>
        </asp:Panel>


        <!-- Notes -->
        <h3 class="text-wu-gee-teal fw-semibold mt-5">
            <i class="fa-solid fa-note-sticky me-2"></i> Tutor Notes
        </h3>
        <p class="text-muted mb-4">Materials and read-only content prepared by your tutor.</p>

        <asp:Repeater ID="rptNotes" runat="server">
            <ItemTemplate>

                <div class="card shadow-sm border-0 rounded-4 mb-3 bg-light">
                    <div class="card-header bg-light border-0 fw-bold text-wu-gee-dark-blue">
                        <%# Eval("Title") %>
                    </div>
                    <div class="card-body">
                        <p class="mb-0 text-muted"><%# Eval("Notes") %></p>
                    </div>
                </div>

            </ItemTemplate>
        </asp:Repeater>

        <asp:Panel ID="pnlNoNotes" runat="server" Visible="False">
            <div class="alert alert-info p-2">No notes have been added.</div>
        </asp:Panel>

    </div>
</div>



<div class="mt-5 text-end">
    <a href="MyCourses.aspx" class="btn btn-outline-secondary px-4">
        ← Back to My Courses
    </a>
</div>


<style>
    .module-card:hover {
        transform: translateY(-4px);
        transition: 0.25s ease;
        box-shadow: 0 8px 22px rgba(0,0,0,0.10) !important;
    }

    .badge {
        font-size: 0.85rem;
    }

    .card-header {
        border-radius: 12px 12px 0 0 !important;
    }

    .card {
        border-radius: 16px !important;
    }
</style>

</asp:Content>
