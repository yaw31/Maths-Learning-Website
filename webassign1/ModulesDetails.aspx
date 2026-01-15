<%@ Page Title="Modules Details" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" 
    CodeBehind="ModulesDetails.aspx.cs" Inherits="webassign1.ModulesDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
    <asp:Literal ID="litMessage" runat="server" />

    <asp:Panel ID="pnlModuleDetails" runat="server" Visible="false">
        
        <!-- Page Header -->
        <div class="text-center mb-5">
            <h1 class="fw-bold text-wu-gee-dark-blue display-5">
                <i class="fa-solid fa-book-open-reader me-2 text-wu-gee-teal"></i>
                <asp:Label ID="lblModuleName" runat="server" />
            </h1>
            <span class="badge bg-gradient-teal fs-6 px-3 py-2 shadow-sm">
                <asp:Label ID="lblTargetAudience" runat="server" />
            </span>
        </div>

        <div class="row g-4 align-items-start">
            
            <!-- Module Description -->
            <div class="col-lg-8">
                <div class="card border-0 shadow-sm rounded-4 overflow-hidden">
                    <div class="card-header bg-gradient-light py-3 border-bottom">
                        <h4 class="mb-0 text-wu-gee-dark-blue fw-semibold">
                            <i class="fas fa-info-circle me-2 text-wu-gee-teal"></i>
                            Module Description
                        </h4>
                    </div>
                    <div class="card-body bg-white">
                        <asp:Literal ID="litDescription" runat="server" />
                    </div>
                </div>
            </div>

            <!-- Module Status / Progress -->
            <div class="col-lg-4">
                <div class="card shadow-sm border-0 rounded-4 module-status-card sticky-top" style="top: 90px;">
                    <div class="card-body p-4">
                        <h4 class="fw-semibold text-wu-gee-dark-blue mb-3">
                            <i class="fa-solid fa-chart-line me-2 text-wu-gee-teal"></i> Module Status
                        </h4>

                        <asp:Label ID="lblEnrollStatus" runat="server" 
                            CssClass="d-block fs-6 mb-3 fw-semibold text-muted" 
                            Text="Not Enrolled" />

                        <!-- Enroll Button -->
                        <asp:Button ID="btnEnroll" runat="server" Text="Enroll in This Module" 
                            OnClick="btnEnroll_Click" 
                            CssClass="btn btn-lg btn-wu-gee-primary w-100 mb-3 shadow-sm" 
                            Visible="true" />

                        <!-- Progress Section -->
                        <asp:Panel ID="pnlProgress" runat="server" Visible="false">
                            <div class="mb-2 d-flex justify-content-between align-items-center">
                                <span class="fw-semibold text-muted">Completion:</span>
                                <asp:Label ID="lblProgressPercent" runat="server" Text="0%" CssClass="fw-bold text-wu-gee-teal" />
                            </div>
                            <div class="progress mb-3" style="height: 18px; border-radius: 10px;">
                                <div id="progressBar" runat="server"
                                    class="progress-bar bg-wu-gee-teal progress-bar-striped progress-bar-animated"
                                    role="progressbar" style="width: 0%;"></div>
                            </div>

                            <asp:Button ID="btnContinue" runat="server" Text="Start Quiz" 
                                OnClick="btnContinue_Click"
                                CssClass="btn btn-lg btn-success w-100 mt-3 shadow-sm" />
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>

    <!-- 🌿 Styling -->
    <style>
        .bg-gradient-light {
            background: linear-gradient(90deg, #f8fdfd, #f0fdfa);
        }

        .bg-gradient-teal {
            background: linear-gradient(90deg, #1e847f, #3bba9c);
            color: white;
        }

        .btn-wu-gee-primary {
            background: linear-gradient(90deg, #1e847f, #3bba9c);
            color: #fff;
            border: none;
            border-radius: 10px;
            transition: 0.3s ease;
        }

        .btn-wu-gee-primary:hover {
            transform: translateY(-2px);
            background: linear-gradient(90deg, #17665f, #2e9c8a);
        }

        .bg-wu-gee-teal {
            background-color: #1e847f !important;
        }

        .text-wu-gee-dark-blue { color: #1c3144; }
        .text-wu-gee-teal { color: #1e847f; }

        .module-status-card {
            background: #f9fdfd;
            border-left: 5px solid #1e847f;
        }

        .progress {
            background-color: #e8f4f3;
        }

        .progress-bar {
            border-radius: 10px;
            transition: width 0.5s ease;
        }

        .card-header {
            border-bottom: 1px solid rgba(0, 0, 0, 0.08);
        }

        .card-body {
            line-height: 1.6;
        }
    </style>

</asp:Content>
