<%@ Page Title="Tutor Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TutorDashboard.aspx.cs" Inherits="webassign1.TutorDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Header -->
    <div class="tutor-header text-center text-white p-4 rounded shadow-sm mb-5">
        <h1 class="fw-bold mb-2"><i class="fa-solid fa-chalkboard-user me-2"></i>Tutor Dashboard</h1>
        <p class="lead mb-0">
            Welcome, <asp:Label ID="lblTutorName" runat="server" Text="Tutor"></asp:Label>.  
            Manage your teaching and track student progress.
        </p>
    </div>

    <!-- Message -->
    <asp:Literal ID="litMessage" runat="server" />

    <!-- Main Tools -->
    <div class="row g-4 mt-4">

        <!-- Manage My Courses -->
        <div class="col-md-6">
            <div class="card tutor-card p-4 shadow-sm h-100 text-center">
                <div class="icon-circle bg-gradient-primary mb-3">
                    <i class="fa-solid fa-edit text-white"></i>
                </div>
                <h4 class="fw-bold text-wu-gee-dark-blue">Manage My Courses</h4>
                <p class="text-muted small mb-3">Create new courses, edit existing ones, and manage modules.</p>
                <asp:Button ID="btnManageCourses" runat="server" Text="Go to Course Manager"
                    OnClick="btnManageCourses_Click" CssClass="btn btn-wu-gee-primary w-75 mx-auto" />

            </div>
        </div>

        <!-- View Student Progress -->
        <div class="col-md-6">
            <div class="card tutor-card p-4 shadow-sm h-100 text-center">
                <div class="icon-circle bg-gradient-success mb-3">
                    <i class="fa-solid fa-users-line text-white"></i>
                </div>
                <h4 class="fw-bold text-wu-gee-dark-blue">View Student Progress</h4>
                <p class="text-muted small mb-3">See a detailed report of all students enrolled in your courses.</p>
                <asp:Button ID="btnViewProgress" runat="server" Text="Go to Progress Report"
                    OnClick="btnViewProgress_Click" CssClass="btn btn-wu-gee-primary w-75 mx-auto" />
            </div>
        </div>

    </div>

    <!-- Styling -->
    <style>
        .tutor-header {
            background: linear-gradient(135deg, #1c3144, #1e847f);
            border-radius: 20px;
        }
        .tutor-card {
            border-radius: 14px;
            transition: all 0.3s ease;
            border: none;
            background-color: #fff;
        }
        .tutor-card:hover {
            transform: translateY(-6px);
            box-shadow: 0 10px 24px rgba(0, 0, 0, 0.1);
        }
        .icon-circle {
            width: 70px;
            height: 70px;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 1.8rem;
            margin: 0 auto;
            box-shadow: 0 4px 10px rgba(0, 0, 0, 0.25);
        }
        .bg-gradient-primary {
            background: linear-gradient(135deg, #1e847f, #3bba9c);
        }
        .bg-gradient-success {
            background: linear-gradient(135deg, #2ecc71, #27ae60);
        }
        .btn-wu-gee-primary {
            background: linear-gradient(90deg, #1e847f, #3bba9c);
            color: #fff !important;
            border: none;
            border-radius: 8px;
            font-weight: 600;
            padding: 12px 24px !important;
            text-align: center;
            display: inline-block;
            transition: all 0.3s ease;
            min-width: 200px; 
        }
        .btn-wu-gee-primary:hover {
            background: linear-gradient(90deg, #176d68, #2fa98e);
            box-shadow: 0 6px 14px rgba(30, 132, 127, 0.3);
            transform: translateY(-2px);
        }
    </style>

</asp:Content>
