<%@ Page Title="WuGee Math Modules" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Modules.aspx.cs" Inherits="webassign1.Modules" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Header -->
    <div class="text-center mb-5">
        <h1 class="fw-bold text-wu-gee-dark-blue">Explore Math Learning Modules</h1>
        <p class="lead text-muted">Learn, practice, and master — one topic at a time.</p>
    </div>

    <!-- Search and Filter -->
    <div class="row align-items-center mb-5 g-3">
        <div class="col-md-3" ID="divAudience" runat="server">
            <asp:DropDownList ID="ddlAudience" runat="server" CssClass="form-select form-select-lg shadow-sm">
                <asp:ListItem Text="All Levels" Value="All" />
                <asp:ListItem Text="Primary School" Value="Primary" />
                <asp:ListItem Text="Secondary School" Value="Secondary" />
            </asp:DropDownList>
        </div>

        <div class="col-md-7" ID="divSearch" runat="server">
            <div class="input-group">
                <span class="input-group-text bg-wu-gee-teal text-black"><i class="fa-solid fa-search"></i></span>
                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control form-control-lg" placeholder="Search for Algebra, Fractions, Geometry..."></asp:TextBox>
            </div>
        </div>

        <div class="col-md-2" ID="divButton" runat="server">
            <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" CssClass="btn btn-wu-gee-primary btn-lg w-100 shadow-sm" />
        </div>
    </div>

    <!-- Module Cards -->
    <div class="row" id="moduleGrid">
        <asp:Repeater ID="rptCourses" runat="server">
            <ItemTemplate>
                <div class="col-lg-4 col-md-6 mb-4">
                    <div class="card module-card h-100 shadow-sm">
                        <div class="card-img-top position-relative overflow-hidden">
                            <img src="Images/module_background.png" class="img-fluid rounded-top" alt='<%# Eval("ModuleName") %>' />
                                <span class='position-absolute top-0 start-0 m-2 badge 
                                    <%# Eval("TargetAudience").ToString() == "Primary" ? "primary-badge" : "secondary-badge" %>'>
                                    <%# Eval("TargetAudience") %>
                                </span>
                        </div>

                        <div class="card-body">
                            <h5 class="card-title text-wu-gee-dark-blue fw-bold"><%# Eval("ModuleName") %></h5>
                            <p class="card-text text-muted" style="min-height:70px;"><%# Eval("Description") %></p>
                        </div>

                        <div class="card-footer bg-white border-0 d-flex justify-content-between align-items-center">
                            <span class="badge bg-secondary px-3 py-2">Level <%# Eval("DifficultyLevel") %></span>
                            <a href="ModulesDetails.aspx?id=<%# Eval("ModuleID") %>" class="btn btn-sm btn-outline-wu-gee-primary fw-semibold">View Details</a>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <!-- No Courses Message -->
    <div runat="server" id="divNoCourses" class="alert alert-info mt-4 text-center shadow-sm" visible="false">
        <i class="fa-solid fa-circle-info me-2"></i>
        No modules match your current search or filter criteria.
    </div>

    <!-- Custom Styles -->
    <style>
        .module-card .badge {
            font-size: 0.9rem;
            font-weight: 700;
            letter-spacing: 0.3px;
            padding: 0.5rem 0.9rem;
            border-radius: 50px;
            border: none;
            box-shadow: 0 3px 8px rgba(0, 0, 0, 0.15);
            text-transform: uppercase;
            backdrop-filter: blur(4px);
            transition: all 0.3s ease;
        }
        .module-card .badge.primary-badge {
            background: linear-gradient(135deg, #4ecdc4, #1e847f);
            color: #fff;
        }
        .module-card .badge.secondary-badge {
            background: linear-gradient(135deg, #8e9efc, #6f6fcf);
            color: #fff;
        }
        .module-card .badge:hover {
            transform: scale(1.05);
            box-shadow: 0 5px 12px rgba(0,0,0,0.25);
        }
        .btn-outline-wu-gee-primary {
            color: #1e847f;
            border: 2px solid #1e847f;
            background-color: transparent;
            transition: all 0.3s ease;
        }

        .btn-outline-wu-gee-primary:hover {
            background-color: #1e847f;
            color: #fff;
            transform: translateY(-2px);
        }
      
        .form-select, .form-control {
            border-radius: 10px;
        }

        .input-group-text {
            border-radius: 10px 0 0 10px;
            font-size: 1.1rem;
        }

        body {
            background: #f8fafc;
        }

        h1 {
            font-weight: 700;
            letter-spacing: -0.5px;
        }

        p.lead {
            color: #5f6b7a;
        }
    </style>

</asp:Content>
