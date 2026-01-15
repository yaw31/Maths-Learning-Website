<%@ Page Title="Login — WuGee Math" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="webassign1.Login" %>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <script src="https://www.google.com/recaptcha/api.js" async defer></script>

    <div class="login-hero d-flex align-items-center justify-content-center">
        <!-- Animated Background Elements -->
        <div class="math-bg">
            <div class="math-symbol" style="top: 10%; left: 15%; animation-delay: 0s;">π</div>
            <div class="math-symbol" style="top: 70%; left: 10%; animation-delay: 2s;">∑</div>
            <div class="math-symbol" style="top: 20%; right: 10%; animation-delay: 1s;">∞</div>
            <div class="math-symbol" style="top: 60%; right: 20%; animation-delay: 3s;">√</div>
            <div class="math-symbol" style="top: 85%; left: 50%; animation-delay: 1.5s;">∫</div>
            <div class="geometric-shape circle" style="top: 15%; right: 25%;"></div>
            <div class="geometric-shape triangle" style="bottom: 20%; left: 20%;"></div>
            <div class="geometric-shape square" style="top: 50%; left: 5%;"></div>
        </div>

        <div class="login-card p-4 p-md-5 shadow-lg text-center animate__animated animate__fadeInUp">
            <div class="mb-4">
                <img src="/Images/WuGee_Logo.jpg" alt="WuGee Math Logo" width="90" class="mb-3" />
                <h2 class="fw-bold text-wu-gee-dark-blue">Welcome Back</h2>
                <p class="text-muted mb-0">Sign in to continue learning smarter.</p>
            </div>

            <asp:Label ID="lblMessage" runat="server" CssClass="text-danger fw-semibold d-block mb-2"></asp:Label>

            <!-- Username -->
            <div class="form-floating mb-3 text-start">
                <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control form-control-lg input-wide" placeholder="Username"></asp:TextBox>
                <label for="txtUsername"><i class="fa-solid fa-user me-1 text-wu-gee-teal"></i> Username</label>
            </div>

            <!-- Password (with eye icon) -->
            <div class="position-relative mb-4">
                <div class="form-floating text-start">
                    <asp:TextBox ID="txtPassword" runat="server"
                        CssClass="form-control form-control-lg input-wide"
                        TextMode="Password" placeholder="Password"></asp:TextBox>
                    <label for="txtPassword"><i class="fa-solid fa-lock me-1 text-wu-gee-teal"></i> Password</label>
                </div>

                <!-- Eye icon -->
                <span class="toggle-password" onclick="togglePassword()" title="Show or hide password">
                    <i class="fa-solid fa-eye-slash"></i>
                </span>
            </div>
            <div class="text-start mb-3" style="margin-top: -10px;">
                <a href="ForgotPassword.aspx" class="fw-semibold text-wu-gee-teal small">Forgot Password?</a>
            </div>
            <!-- Login Button -->
            <asp:Button ID="btnLogin" runat="server" Text="Login"
                CssClass="btn btn-wu-gee-primary btn-lg w-100 mb-3 shadow-sm"
                OnClick="btnLogin_Click" />

            <asp:Panel ID="pnlRecaptcha" runat="server" Visible="False" CssClass="mb-3">
                <div class="d-flex justify-content-center">
                    <div class="g-recaptcha" 
                        data-sitekey="<%= System.Configuration.ConfigurationManager.AppSettings["RecaptchaSiteKey"] %>">
                    </div>
                </div>
            </asp:Panel>

            <div class="position-relative my-3">
                <hr class="m-0">
                <span class="or-text bg-white px-2 text-muted">or</span>
            </div>

            <!-- Google Sign-In -->
            <button type="button" runat="server" id="btnGoogleLogin"
                onserverclick="btnGoogleLogin_Click"
                class="btn google-btn w-100 shadow-sm mb-3">
                <img src="<%= ResolveUrl("~/Images/GoogleLogo.png") %>" alt="Google logo" class="me-2" />
                <span>Sign in with Google</span>
            </button>

            <p class="mt-4 text-muted">
                Don't have an account?
                <a href="Register.aspx" class="fw-semibold text-wu-gee-teal">Create one</a>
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

        /* Hero Section */
        .login-hero {
            min-height: 100vh;
            background: linear-gradient(135deg, #d9f1f0 0%, #e0f7fa 40%, #f0f9ff 70%, #ffffff 100%);
            position: relative;
            overflow: hidden;
        }

        /* Animated Math Background */
        .math-bg {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            pointer-events: none;
            z-index: 0;
        }

        .math-symbol {
            position: absolute;
            font-size: 4rem;
            color: rgba(30, 132, 127, 0.08);
            font-weight: bold;
            animation: float 6s ease-in-out infinite;
        }

        .geometric-shape {
            position: absolute;
            opacity: 0.05;
            animation: rotate 20s linear infinite;
        }

        .geometric-shape.circle {
            width: 150px;
            height: 150px;
            border: 3px solid var(--wu-gee-teal);
            border-radius: 50%;
        }

        .geometric-shape.triangle {
            width: 0;
            height: 0;
            border-left: 75px solid transparent;
            border-right: 75px solid transparent;
            border-bottom: 130px solid var(--wu-gee-teal);
        }

        .geometric-shape.square {
            width: 120px;
            height: 120px;
            border: 3px solid var(--wu-gee-teal);
            transform: rotate(45deg);
        }

        @keyframes float {
            0%, 100% { transform: translateY(0px) rotate(0deg); }
            50% { transform: translateY(-30px) rotate(5deg); }
        }

        @keyframes rotate {
            from { transform: rotate(0deg); }
            to { transform: rotate(360deg); }
        }

        /* Card */
        .login-card {
            background: rgba(255, 255, 255, 0.95);
            backdrop-filter: blur(20px);
            border-radius: 24px;
            max-width: 480px;
            width: 100%;
            position: relative;
            z-index: 1;
            border: 1px solid rgba(255, 255, 255, 0.8);
        }

        .text-wu-gee-dark-blue {
            color: var(--wu-gee-dark-blue);
        }

        .text-wu-gee-teal {
            color: var(--wu-gee-teal);
        }

        /* Wider input fields */
        .input-wide {
            width: 100%;
            min-width: 100%;
            padding-left: 1rem;
            padding-right: 3rem !important; 
        }

        /* Eye icon styling */
        .toggle-password {
            position: absolute;
            right: 15px;
            top: 22px; 
            cursor: pointer;
            color: #999;
            font-size: 1.2rem;
            z-index: 10; 
            transition: color 0.2s ease;
        }

        .toggle-password:hover {
            color: var(--wu-gee-teal);
        }

        .form-control:focus {
            border-color: var(--wu-gee-teal);
            box-shadow: 0 0 0 0.25rem rgba(30, 132, 127, 0.25);
        }

        .btn-wu-gee-primary {
            background: linear-gradient(135deg, var(--wu-gee-teal) 0%, var(--wu-gee-teal-light) 100%);
            border: none;
            transition: all 0.3s ease;
            position: relative;
            overflow: hidden;
        }

        .btn-wu-gee-primary::before {
            content: '';
            position: absolute;
            top: 0;
            left: -100%;
            width: 100%;
            height: 100%;
            background: linear-gradient(90deg, transparent, rgba(255,255,255,0.3), transparent);
            transition: left 0.5s ease;
        }

        .btn-wu-gee-primary:hover {
            transform: translateY(-2px);
            box-shadow: 0 8px 24px rgba(30, 132, 127, 0.3);
        }

        .btn-wu-gee-primary:hover::before {
            left: 100%;
        }

        .google-btn {
            display: flex;
            align-items: center;
            justify-content: center;
            background-color: #fff;
            border: 2px solid #e9ecef;
            border-radius: 12px;
            font-weight: 600;
            color: #555;
            transition: all 0.3s ease;
            height: 48px;
        }

        .google-btn img {
            width: 22px;
            height: 22px;
        }

        .google-btn:hover {
            background-color: #f6f6f6;
            border-color: var(--wu-gee-teal);
            transform: translateY(-2px);
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
        }

        .or-text {
            position: absolute;
            top: -10px;
            left: 50%;
            transform: translateX(-50%);
            font-size: 0.85rem;
        }

        @keyframes fadeInUp {
            from {opacity: 0; transform: translateY(30px);}
            to {opacity: 1; transform: translateY(0);}
        }

        .animate__fadeInUp {
            animation: fadeInUp 0.7s ease-out;
        }

        /* Responsive */
        @media (max-width: 991px) {
            .login-card {
                padding: 2rem !important;
            }

            .math-symbol {
                font-size: 3rem;
            }
        }

        @media (max-width: 767px) {
            .login-card {
                padding: 1.5rem !important;
            }

            .math-symbol {
                font-size: 2.5rem;
            }
        }

        @media (max-width: 576px) {
            .login-hero {
                padding: 1rem;
            }

            h2 {
                font-size: 1.5rem;
            }

            .geometric-shape {
                display: none;
            }
        }
    </style>

    <!-- JS for toggle eye -->
    <script>
        function togglePassword() {
            const passwordBox = document.getElementById('<%= txtPassword.ClientID %>');
            const icon = document.querySelector('.toggle-password i');

            if (passwordBox.type === "password") {
                passwordBox.type = "text";
                icon.classList.remove("fa-eye-slash");
                icon.classList.add("fa-eye");
            } else {
                passwordBox.type = "password";
                icon.classList.remove("fa-eye");
                icon.classList.add("fa-eye-slash");
            }
        }
    </script>

</asp:Content>