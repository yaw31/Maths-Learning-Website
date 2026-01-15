<%@ Page Title="Public Course Catalog" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="PublicCourses.aspx.cs" Inherits="webassign1.PublicCourses" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Header -->
    <div class="public-header text-center text-white p-4 rounded shadow-sm mb-5">
        <h1 class="fw-bold mb-2">
            <i class="fa-solid fa-graduation-cap me-2"></i> Public Course Catalog
        </h1>
        <p class="lead mb-0">
            Browse and discover open courses by our tutors. Copy the course code and join from <strong>My Courses</strong>!
        </p>
    </div>

    <!-- Messages -->
    <asp:Literal ID="litMessage" runat="server" />

    <!-- Courses Grid -->
    <div class="row g-4">
        <asp:Repeater ID="rptPublicCourses" runat="server">
            <ItemTemplate>
                <div class="col-lg-6">
                    <div class="card course-card shadow-sm h-100 border-0">
                        <div class="card-body">
                            <h4 class="fw-bold text-wu-gee-dark-blue mb-1">
                                <i class="fa-solid fa-book-open me-2 text-wu-gee-teal"></i>
                                <%# Eval("CourseName") %>
                            </h4>
                            <h6 class="card-subtitle mb-3 text-muted">
                                👨‍🏫 Taught by: <span class="fw-semibold"><%# Eval("TutorName") %></span>
                            </h6>

                            <div class="mb-2">
                                <strong class="text-wu-gee-teal">📘 Course Code:</strong>
                                <span class="badge bg-gradient-secondary fs-6 ms-2">
                                    <%# Eval("CourseCode") %>
                                </span>
                            </div>
                        </div>

                        <div class="card-footer bg-light border-0 d-flex justify-content-between align-items-center">
                            <small class="text-muted">
                                <i class="fa-regular fa-clock me-1"></i> Public enrollment available
                            </small>

                            <asp:HyperLink NavigateUrl="~/MyCourses.aspx" runat="server"
                                Visible='<%# User.Identity.IsAuthenticated %>'
                                CssClass="btn btn-wu-gee-primary btn-sm px-3 py-1 fw-semibold shadow-sm">
                                <i class="fa-solid fa-arrow-right me-1"></i> Join via My Courses
                            </asp:HyperLink>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <!-- Empty State -->
    <asp:Panel ID="pnlNoCourses" runat="server" Visible="False">
        <div class="alert alert-info text-center mt-4">
            🚫 No public courses are available at this time. Please check back later!
        </div>
    </asp:Panel>

    <!-- Styles -->
    <style>
        .public-header {
            background: linear-gradient(135deg, #1c3144, #1e847f);
            border-radius: 20px;
        }

        .course-card {
            border-radius: 16px;
            transition: all 0.3s ease;
            background-color: #fff;
        }

        .course-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 10px 22px rgba(0, 0, 0, 0.12);
        }

        .btn-wu-gee-primary {
            background: linear-gradient(90deg, #1e847f, #3bba9c);
            color: #fff;
            border: none;
            border-radius: 8px;
            transition: 0.3s ease;
        }

        .btn-wu-gee-primary:hover {
            background: linear-gradient(90deg, #176d68, #2a9d8f);
            box-shadow: 0 6px 12px rgba(23, 109, 104, 0.3);
            transform: translateY(-2px);
        }

        .bg-gradient-secondary {
            background: linear-gradient(90deg, #7f8c8d, #95a5a6);
            color: #fff !important;
            font-weight: 600;
            border-radius: 6px;
            padding: 0.35em 0.75em;
        }

        .text-wu-gee-dark-blue {
            color: #1c3144 !important;
        }

        .text-wu-gee-teal {
            color: #1e847f !important;
        }
    </style>
</asp:Content>
