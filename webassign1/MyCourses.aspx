<%@ Page Title="My Courses" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="MyCourses.aspx.cs" Inherits="webassign1.MyCourses" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Page Header -->
    <div class="mycourse-header text-center text-white p-4 rounded shadow-sm mb-5">
        <h1 class="fw-bold mb-2">
            <i class="fa-solid fa-book-open-reader me-2"></i> My Courses
        </h1>
        <p class="lead mb-0">
            View your enrolled tutor-led courses or join new ones using your tutor’s course code.
        </p>
    </div>

    <asp:Literal ID="litMessage" runat="server" />

    <!-- Join New Course -->
    <div class="card shadow-sm mb-5 border-0 join-card">
        <div class="card-header bg-gradient-light fw-semibold">
            <i class="fa-solid fa-key me-2 text-wu-gee-teal"></i> Join a New Course
        </div>
        <div class="card-body">
            <div class="row g-3 align-items-end">
                <div class="col-md-8">
                    <asp:Label runat="server" Text="Enter Course Code:" CssClass="form-label fw-semibold" />
                    <asp:TextBox ID="txtCourseCode" runat="server"
                        CssClass="form-control"
                        placeholder="e.g., A4B2K9" />
                </div>
                <div class="col-md-4">
                    <asp:Button ID="btnJoinCourse" runat="server"
                        Text="Join Course"
                        OnClick="btnJoinCourse_Click"
                        CssClass="btn btn-wu-gee-primary w-100 py-2 fw-semibold" />
                </div>
            </div>
        </div>
    </div>

    <!-- Enrolled Courses -->
    <h2 class="mb-4 text-wu-gee-dark-blue">
        <i class="fa-solid fa-graduation-cap me-2 text-wu-gee-teal"></i> Courses I'm Enrolled In
    </h2>

    <asp:Repeater ID="rptMyCourses" runat="server">
        <ItemTemplate>
            <div class="card mycourse-card shadow-sm mb-4 border-0">
                <div class="card-body p-4">
                    <div class="row align-items-center">
                        <!-- Course Info -->
                        <div class="col-md-8">
                            <h4 class="fw-bold text-wu-gee-dark-blue mb-1">
                                <i class="fa-solid fa-book me-2 text-wu-gee-teal"></i>
                                <%# Eval("CourseName") %>
                            </h4>
                            <p class="text-muted small mb-0">
                                👨‍🏫 Taught by: <strong><%# Eval("TutorName") %></strong>
                            </p>
                        </div>

                        <!-- Button -->
                        <div class="col-md-4 text-end">
                            <a href='ViewCourse.aspx?CourseID=<%# Eval("CourseID") %>'
                                class="btn btn-wu-gee-primary px-4 fw-semibold shadow-sm">
                                <i class="fa-solid fa-arrow-right me-2"></i> View Course
                            </a>
                        </div>
                    </div>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>

    <!-- No Courses -->
    <asp:Panel ID="pnlNoCourses" runat="server" Visible="False">
        <div class="alert alert-info text-center mt-4">
            😅 You are not currently enrolled in any tutor-led courses. Ask your tutor for a code to get started!
        </div>
    </asp:Panel>


    <style>
        .mycourse-header {
            background: linear-gradient(135deg, #1c3144, #1e847f);
            border-radius: 20px;
        }

        .join-card .card-header {
            background: linear-gradient(90deg, #f0f9f9, #e8f6f6);
            border-bottom: 1px solid rgba(0, 0, 0, 0.05);
        }

        .mycourse-card {
            border-radius: 16px;
            background: #ffffff;
            transition: all 0.3s ease;
        }

        .mycourse-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 10px 22px rgba(0, 0, 0, 0.12);
        }

        .btn-wu-gee-primary {
            background: linear-gradient(90deg, #1e847f, #3bba9c);
            color: #fff;
            border: none;
            border-radius: 8px;
            transition: all 0.3s ease;
        }

        .btn-wu-gee-primary:hover {
            background: linear-gradient(90deg, #176d68, #2a9d8f);
            transform: translateY(-2px);
            box-shadow: 0 6px 12px rgba(23, 109, 104, 0.3);
        }

        .text-wu-gee-dark-blue {
            color: #1c3144 !important;
        }

        .text-wu-gee-teal {
            color: #1e847f !important;
        }
    </style>
</asp:Content>
