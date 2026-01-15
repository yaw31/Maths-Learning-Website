<%@ Page Title="Student Progress Report" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="TutorStudentProgress.aspx.cs" Inherits="webassign1.TutorStudentProgress" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    
    <div class="tutor-progress-header text-center text-white p-4 rounded shadow-sm mb-5">
        <h1 class="fw-bold mb-2">
            <i class="fa-solid fa-graduation-cap me-2"></i> Student Progress Report
        </h1>
        <p class="lead mb-0">Overview of every student enrolled in your courses, with progress and scores.</p>
    </div>

   
    <asp:Literal ID="litMessage" runat="server" />

  
    <div class="card shadow-sm border-0 rounded-4">
        <div class="card-header bg-gradient-teal text-white py-3 rounded-top-4">
            <h4 class="mb-0"><i class="fa-solid fa-users-line me-2"></i> Current Enrolled Students</h4>
        </div>
        <div class="card-body bg-light">
            <asp:GridView ID="gvStudentProgress" runat="server"
                AutoGenerateColumns="False"
                CssClass="table table-hover align-middle shadow-sm rounded overflow-hidden"
                DataKeyNames="UserID, CourseID"
                EmptyDataText="No students are currently enrolled in your courses.">

                <HeaderStyle CssClass="bg-wu-gee-teal text-white fw-semibold" />
                <AlternatingRowStyle CssClass="bg-white" />
                <RowStyle CssClass="align-middle" />

                <Columns>
                    <asp:BoundField DataField="Username" HeaderText="Username" ItemStyle-Width="12%" />
                    <asp:BoundField DataField="FirstName" HeaderText="First Name" ItemStyle-Width="12%" />
                    <asp:BoundField DataField="LastName" HeaderText="Last Name" ItemStyle-Width="12%" />
                    <asp:BoundField DataField="CourseName" HeaderText="Course" ItemStyle-Width="15%" />
                    <asp:BoundField DataField="ModuleName" HeaderText="Module" ItemStyle-Width="15%" />

                    <asp:TemplateField HeaderText="Progress" ItemStyle-Width="12%">
                        <ItemTemplate>
                            <div class="progress" style="height: 18px;">
                                <div class="progress-bar
                                    <%# Convert.ToInt32(Eval("ProgressPercent")) >= 80 ? "bg-success" :
                                        (Convert.ToInt32(Eval("ProgressPercent")) >= 50 ? "bg-warning" : "bg-danger") %>"
                                    role="progressbar"
                                    style='width:<%# Eval("ProgressPercent") %>%'>
                                    <%# Eval("ProgressPercent") %>%
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:BoundField DataField="AverageScore" HeaderText="Avg. Score (%)" ItemStyle-Width="10%" />

                    <asp:TemplateField HeaderText="Actions" ItemStyle-Width="12%">
                        <ItemTemplate>
                            <a href='ProgressDetails.aspx?childId=<%# Eval("UserID").ToString().Trim() %>'
                               class="btn btn-sm btn-outline-wu-gee-primary fw-semibold">
                                <i class="fa-solid fa-chart-line me-1"></i> View Details
                            </a>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <div class="mt-4 text-end">
        <a href="TutorDashboard.aspx" class="btn btn-outline-secondary px-4">
            <i class="fa-solid fa-arrow-left me-2"></i> Back to Dashboard
        </a>
    </div>


    <style>
        .tutor-progress-header {
            background: linear-gradient(135deg, #1c3144, #1e847f);
            border-radius: 20px;
        }

        .bg-gradient-teal {
            background: linear-gradient(90deg, #1e847f, #3bba9c);
        }

        .table {
            border-radius: 10px;
            overflow: hidden;
        }

        .table-hover tbody tr:hover {
            background-color: rgba(30, 132, 127, 0.06);
        }

        .btn-outline-wu-gee-primary {
            color: #1e847f;
            border: 2px solid #1e847f;
            transition: all 0.3s ease;
            border-radius: 8px;
        }

        .btn-outline-wu-gee-primary:hover {
            background-color: #1e847f;
            color: white;
            transform: translateY(-2px);
        }

        .progress {
            background-color: #e9ecef;
            border-radius: 10px;
            overflow: hidden;
        }

        .progress-bar {
            font-size: 0.75rem;
            font-weight: 600;
            color: white;
            text-align: center;
        }
    </style>

</asp:Content>
