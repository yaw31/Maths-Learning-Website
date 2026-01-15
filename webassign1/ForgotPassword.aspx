<%@ Page Title="Forgot Password" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="ForgotPassword.aspx.cs" Inherits="webassign1.ForgotPassword" %>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="login-hero d-flex align-items-center justify-content-center">

        <div class="math-bg">
            <div class="math-symbol" style="top: 8%; left: 12%; animation-delay: 0s;">π</div>
            <div class="math-symbol" style="top: 70%; left: 10%; animation-delay: 1.5s;">∫</div>
            <div class="math-symbol" style="top: 20%; right: 10%; animation-delay: 1s;">∞</div>
            <div class="math-symbol" style="top: 60%; right: 18%; animation-delay: 3s;">√</div>
            <div class="math-symbol" style="bottom: 10%; left: 45%; animation-delay: 2s;">∑</div>
        </div>

        <div class="login-card p-4 p-md-5 shadow-lg text-center animate__animated animate__fadeInUp">
            
            <div class="mb-4">
                <img src="/Images/WuGee_Logo.jpg" alt="WuGee Math Logo" width="90" class="mb-3" />
                <h2 class="fw-bold text-wu-gee-dark-blue">Forgot Password?</h2>
                <p class="text-muted mb-0">Enter your email and we'll send you a reset link.</p>
            </div>

            <asp:Literal ID="litMessage" runat="server" />

      
            <div class="form-floating mb-4 text-start position-relative">
                <asp:TextBox ID="txtEmail" runat="server"
                    CssClass="form-control form-control-lg input-wide"
                    TextMode="Email" placeholder="you@example.com"></asp:TextBox>
                <label for="<%= txtEmail.ClientID %>">
                    <i class="fa-solid fa-envelope me-1 text-wu-gee-teal"></i> Email Address
                </label>

                <asp:RequiredFieldValidator ID="rfvEmail" runat="server"
                    ControlToValidate="txtEmail"
                    ErrorMessage="Email required."
                    ForeColor="Red" Display="Dynamic"
                    ValidationGroup="ForgotPassword" />
            </div>

      
            <asp:Button ID="btnSendLink" runat="server" Text="Send Reset Link"
                OnClick="btnSendLink_Click"
                CssClass="btn btn-wu-gee-primary btn-lg w-100 mb-3 shadow-sm"
                ValidationGroup="ForgotPassword" />

            <p class="text-muted mt-3">
                Back to  
                <a href="Login.aspx" class="fw-semibold text-wu-gee-teal">Login</a>
            </p>
        </div>

    </div>

    <style>
        :root {
            --wu-gee-teal: #1e847f;
            --wu-gee-teal-light: #3bba9c;
            --wu-gee-dark-blue: #1c3144;
            --wu-gee-light-bg: #d9f1f0;
        }

        .login-hero {
            min-height: 100vh;
            background: linear-gradient(135deg, #d9f1f0 0%, #e0f7fa 40%, #ffffff 100%);
            position: relative;
            overflow: hidden;
        }

        .login-card {
            background: rgba(255, 255, 255, 0.95);
            backdrop-filter: blur(20px);
            border-radius: 24px;
            max-width: 480px;
            width: 100%;
            border: 1px solid rgba(255,255,255,0.8);
            position: relative;
            z-index: 2;
        }

        /* Background Floating Symbols */
        .math-bg {
            position: fixed;
            top: 0; left: 0;
            width: 100%; height: 100%;
            pointer-events: none;
            z-index: 0;
        }

        .math-symbol {
            position: absolute;
            font-size: 3.8rem;
            color: rgba(30,132,127,0.08);
            animation: float 6s ease-in-out infinite;
        }

        @keyframes float {
            0%, 100% { transform: translateY(0px); }
            50% { transform: translateY(-25px); }
        }

        /* Floating Inputs */
        .input-wide {
            padding-left: 1rem !important;
            padding-right: 1rem !important;
            width: 100% !important;
            max-width: 100% !important;
        }

        .form-control:focus {
            border-color: var(--wu-gee-teal);
            box-shadow: 0 0 0 0.25rem rgba(30,132,127,0.25);
        }

        /* Submit Button */
        .btn-wu-gee-primary {
            background: linear-gradient(135deg, var(--wu-gee-teal), var(--wu-gee-teal-light));
            border: none;
            transition: all 0.3s ease;
        }

        .btn-wu-gee-primary:hover {
            transform: translateY(-2px);
            box-shadow: 0 8px 24px rgba(30,132,127,0.3);
        }
    </style>

</asp:Content>
