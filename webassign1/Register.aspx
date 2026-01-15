<%@ Page Title="Create Account — WuGee Math" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="webassign1.Register" %>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <script src="https://www.google.com/recaptcha/api.js" async defer></script>
    
    <div class="register-hero">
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

        <div class="container py-5">
            <div class="row justify-content-center align-items-center min-vh-100">
                <!-- Left Side - Benefits -->
                <div class="col-lg-5 d-none d-lg-block">
                    <div class="benefits-section">
                        <div class="brand-header mb-4 animate-slide-in">
                            <img src="/Images/WuGee_Logo.jpg" alt="WuGee Math" width="60" class="mb-3" />
                            <h1 class="display-4 fw-bold text-wu-gee-dark-blue mb-2">Welcome to WuGee Math</h1>
                            <p class="lead text-muted">Your journey to mathematical excellence starts here</p>
                        </div>

                        <div class="benefit-cards">
                            <div class="benefit-card animate-slide-in" style="animation-delay: 0.2s;">
                                <div class="benefit-icon">
                                    <i class="fa-solid fa-graduation-cap"></i>
                                </div>
                                <div>
                                    <h5 class="fw-bold mb-1">Personalized Learning</h5>
                                    <p class="text-muted mb-0">Adaptive content tailored to your skill level</p>
                                </div>
                            </div>

                            <div class="benefit-card animate-slide-in" style="animation-delay: 0.4s;">
                                <div class="benefit-icon">
                                    <i class="fa-solid fa-chart-line"></i>
                                </div>
                                <div>
                                    <h5 class="fw-bold mb-1">Track Progress</h5>
                                    <p class="text-muted mb-0">Visualize your improvement with detailed analytics</p>
                                </div>
                            </div>

                            <div class="benefit-card animate-slide-in" style="animation-delay: 0.6s;">
                                <div class="benefit-icon">
                                    <i class="fa-solid fa-users"></i>
                                </div>
                                <div>
                                    <h5 class="fw-bold mb-1">Expert Tutors</h5>
                                    <p class="text-muted mb-0">Connect with experienced math educators</p>
                                </div>
                            </div>

                            <div class="benefit-card animate-slide-in" style="animation-delay: 0.8s;">
                                <div class="benefit-icon">
                                    <i class="fa-solid fa-trophy"></i>
                                </div>
                                <div>
                                    <h5 class="fw-bold mb-1">Gamified Experience</h5>
                                    <p class="text-muted mb-0">Earn badges and compete on leaderboards</p>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Right Side - Registration Form -->
                <div class="col-lg-6">
                    <div class="register-card animate-fade-in">
                        <div class="text-center mb-4 d-lg-none">
                            <img src="/Images/WuGee_Logo.jpg" alt="WuGee Math" width="70" class="mb-3" />
                            <h2 class="fw-bold text-wu-gee-dark-blue">Create Your Account</h2>
                            <p class="text-muted">Start your math learning journey today</p>
                        </div>

                        <div class="d-none d-lg-block text-center mb-4">
                            <h2 class="fw-bold text-wu-gee-dark-blue mb-2">Create Your Account</h2>
                            <p class="text-muted">Fill in your details to get started</p>
                        </div>

                        <asp:Literal ID="litMessage" runat="server" />

                        <asp:Panel ID="pnlRegisterForm" runat="server">
                            
                            <!-- Progress Indicator -->
                            <div class="progress-steps mb-4">
                                <div class="step active">
                                    <div class="step-number">1</div>
                                    <div class="step-label">Account</div>
                                </div>
                                <div class="step-line"></div>
                                <div class="step active">
                                    <div class="step-number">2</div>
                                    <div class="step-label">Profile</div>
                                </div>
                                <div class="step-line"></div>
                                <div class="step active">
                                    <div class="step-number">3</div>
                                    <div class="step-label">Role</div>
                                </div>
                            </div>

                            <form>
                                <!-- Account Info -->
                                <div class="form-section mb-4">
                                    <h6 class="section-title mb-3">
                                        <i class="fa-solid fa-user-circle me-2"></i>Account Information
                                    </h6>
                                    
                                    <div class="mb-3">
                                        <label class="form-label">
                                            <i class="fa-solid fa-user me-1 text-wu-gee-teal"></i> Username
                                        </label>
                                        <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control form-control-modern" 
                                            placeholder="Choose a unique username" />
                                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtUsername" 
                                            ErrorMessage="Username is required" CssClass="text-danger small mt-1 d-block"
                                            ForeColor="" ValidationGroup="RegisterUser" />
                                    </div>

                                    <div class="mb-3">
                                        <label class="form-label">
                                            <i class="fa-solid fa-envelope me-1 text-wu-gee-teal"></i> Email Address
                                        </label>
                                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control form-control-modern" 
                                            placeholder="you@example.com" />
                                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" 
                                            ErrorMessage="Email is required" CssClass="text-danger small mt-1 d-block"
                                            ForeColor="" ValidationGroup="RegisterUser" />
                                    </div>

                                    <div class="row g-3">
                                        <div class="col-md-6">
                                            <label class="form-label">
                                                <i class="fa-solid fa-lock me-1 text-wu-gee-teal"></i> Password
                                            </label>
                                            <div class="password-field">
                                                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password"
                                                    CssClass="form-control form-control-modern" placeholder="••••••••" />
                                                <button type="button" class="eye-toggle" 
                                                    onclick="togglePassword('<%= txtPassword.ClientID %>', this)" tabindex="-1">
                                                    <i class="fa-solid fa-eye-slash"></i>
                                                </button>
                                            </div>
                                            <div class="password-strength mt-2">
                                                <div class="strength-bar">
                                                    <div class="strength-fill"></div>
                                                </div>
                                                <small class="strength-text text-muted">Enter password to check strength</small>
                                            </div>
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" 
                                                ErrorMessage="Password is required" CssClass="text-danger small mt-1 d-block"
                                                ForeColor="" ValidationGroup="RegisterUser" />
                                        </div>

                                        <div class="col-md-6">
                                            <label class="form-label">
                                                <i class="fa-solid fa-lock me-1 text-wu-gee-teal"></i> Confirm Password
                                            </label>
                                            <div class="password-field">
                                                <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password"
                                                    CssClass="form-control form-control-modern" placeholder="Re-enter password" />
                                                <button type="button" class="eye-toggle" 
                                                    onclick="togglePassword('<%= txtConfirmPassword.ClientID %>', this)" tabindex="-1">
                                                    <i class="fa-solid fa-eye-slash"></i>
                                                </button>
                                            </div>
                                            <asp:CompareValidator runat="server" ControlToCompare="txtPassword" 
                                                ControlToValidate="txtConfirmPassword" ErrorMessage="Passwords do not match"
                                                CssClass="text-danger small mt-1 d-block" ForeColor="" ValidationGroup="RegisterUser" />
                                        </div>
                                    </div>
                                </div>

                                <!-- Personal Info -->
                                <div class="form-section mb-4">
                                    <h6 class="section-title mb-3">
                                        <i class="fa-solid fa-id-card me-2"></i>Personal Details
                                    </h6>
                                    
                                    <div class="row g-3">
                                        <div class="col-md-6">
                                            <label class="form-label">First Name</label>
                                            <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control form-control-modern" 
                                                placeholder="Your first name" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtFirstName" 
                                                ErrorMessage="First name is required" CssClass="text-danger small mt-1 d-block"
                                                ForeColor="" ValidationGroup="RegisterUser" />
                                        </div>
                                        <div class="col-md-6">
                                            <label class="form-label">Last Name</label>
                                            <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control form-control-modern" 
                                                placeholder="Your last name" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtLastName" 
                                                ErrorMessage="Last name is required" CssClass="text-danger small mt-1 d-block"
                                                ForeColor="" ValidationGroup="RegisterUser" />
                                        </div>
                                    </div>

                                    <div class="row g-3 mt-2">
                                        <div class="col-md-6">
                                            <label class="form-label">Gender</label>
                                            <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select form-control-modern">
                                                <asp:ListItem Value="" Text="Select gender" />
                                                <asp:ListItem Value="M" Text="Male" />
                                                <asp:ListItem Value="F" Text="Female" />
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlGender" InitialValue="" 
                                                ErrorMessage="Gender is required" CssClass="text-danger small mt-1 d-block"
                                                ForeColor="" ValidationGroup="RegisterUser" />
                                        </div>

                                        <div class="col-md-6">
                                            <label class="form-label">Country</label>
                                            <asp:DropDownList ID="ddlCountry" runat="server" CssClass="form-select form-control-modern" 
                                                AppendDataBoundItems="true" />
                                            <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlCountry" InitialValue="" 
                                                ErrorMessage="Country is required" CssClass="text-danger small mt-1 d-block"
                                                ForeColor="" ValidationGroup="RegisterUser" />
                                        </div>
                                    </div>
                                </div>

                                <!-- Role Selection -->
                                <asp:UpdatePanel ID="UpdatePanelRole" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="form-section mb-4">
                                            <h6 class="section-title mb-3">
                                                <i class="fa-solid fa-user-tag me-2"></i>Choose Your Role
                                            </h6>
                                            
                                            <div class="role-selector mb-3">
                                                <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-select form-control-modern" 
                                                    AutoPostBack="True" OnSelectedIndexChanged="ddlRole_SelectedIndexChanged">
                                                    <asp:ListItem Value="" Text="Select your role" />
                                                    <asp:ListItem Value="Student" Text="🎓 Student - I want to learn" />
                                                    <asp:ListItem Value="Parent" Text="👨‍👩‍👧 Parent - Supporting my child" />
                                                    <asp:ListItem Value="Tutor" Text="👨‍🏫 Tutor - I want to teach" />
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlRole" InitialValue="" 
                                                    ErrorMessage="Please select a role" CssClass="text-danger small mt-1 d-block"
                                                    ForeColor="" ValidationGroup="RegisterUser" />
                                            </div>

                                            <asp:Panel ID="pnlStudentType" runat="server" Visible="False" CssClass="student-level-panel">
                                                <label class="form-label">Student Level</label>
                                                <asp:DropDownList ID="ddlStudentType" runat="server" CssClass="form-select form-control-modern">
                                                    <asp:ListItem Value="Primary" Text="📚 Primary School" />
                                                    <asp:ListItem Value="Secondary" Text="📖 Secondary School" />
                                                </asp:DropDownList>
                                            </asp:Panel>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>

                                <!-- reCAPTCHA -->
                                <div class="text-center mb-4">
                                    <div class="d-inline-block">
                                        <div class="g-recaptcha" 
                                            data-sitekey="<%= System.Configuration.ConfigurationManager.AppSettings["RecaptchaSiteKey"] %>">
                                        </div>
                                    </div>
                                </div>

                                <!-- Submit Button -->
                                <div class="d-grid gap-2 mb-4">
                                    <asp:Button ID="btnRegister" runat="server" Text="Create My Account"
                                        CssClass="btn btn-wu-gee-primary btn-lg shadow-sm d-block mx-auto"
                                        OnClick="btnRegister_Click" ValidationGroup="RegisterUser" />
                                </div>

                                <div class="text-center">
                                    <p class="text-muted mb-0">
                                        Already have an account? 
                                        <a href="Login.aspx" class="fw-semibold text-wu-gee-teal text-decoration-none">
                                            Sign in here <i class="fa-solid fa-arrow-right ms-1"></i>
                                        </a>
                                    </p>
                                </div>
                            </form>
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <style>
        :root {
            --wu-gee-teal: #1e847f;
            --wu-gee-teal-light: #3bba9c;
            --wu-gee-dark-blue: #1c3144;
            --wu-gee-light-bg: #d9f1f0;
        }

        .register-hero {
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

        /* Container */
        .container {
            position: relative;
            z-index: 1;
        }

        /* Benefits Section */
        .benefits-section {
            padding-right: 3rem;
        }

        .benefit-card {
            display: flex;
            align-items: start;
            gap: 1rem;
            padding: 1.5rem;
            background: rgba(255, 255, 255, 0.7);
            backdrop-filter: blur(10px);
            border-radius: 16px;
            margin-bottom: 1.5rem;
            border: 1px solid rgba(30, 132, 127, 0.1);
            transition: all 0.3s ease;
        }

        .benefit-card:hover {
            transform: translateX(10px);
            box-shadow: 0 8px 24px rgba(30, 132, 127, 0.15);
            background: rgba(255, 255, 255, 0.9);
        }

        .benefit-icon {
            width: 50px;
            height: 50px;
            background: linear-gradient(135deg, var(--wu-gee-teal), var(--wu-gee-teal-light));
            border-radius: 12px;
            display: flex;
            align-items: center;
            justify-content: center;
            color: white;
            font-size: 1.5rem;
            flex-shrink: 0;
        }

        /* Registration Card */
        .register-card {
            background: rgba(255, 255, 255, 0.95);
            backdrop-filter: blur(20px);
            border-radius: 24px;
            padding: 2.5rem;
            box-shadow: 0 20px 60px rgba(0, 0, 0, 0.1);
            border: 1px solid rgba(255, 255, 255, 0.8);
        }

        /* Progress Steps */
        .progress-steps {
            display: flex;
            align-items: center;
            justify-content: space-between;
            padding: 1rem 0;
        }

        .step {
            display: flex;
            flex-direction: column;
            align-items: center;
            gap: 0.5rem;
            flex: 1;
        }

        .step-number {
            width: 40px;
            height: 40px;
            border-radius: 50%;
            background: #e9ecef;
            color: #6c757d;
            display: flex;
            align-items: center;
            justify-content: center;
            font-weight: bold;
            transition: all 0.3s ease;
        }

        .step.active .step-number {
            background: linear-gradient(135deg, var(--wu-gee-teal), var(--wu-gee-teal-light));
            color: white;
            box-shadow: 0 4px 12px rgba(30, 132, 127, 0.3);
        }

        .step-label {
            font-size: 0.75rem;
            color: #6c757d;
            font-weight: 600;
        }

        .step.active .step-label {
            color: var(--wu-gee-teal);
        }

        .step-line {
            height: 2px;
            background: #e9ecef;
            flex: 1;
            margin: 0 0.5rem;
            position: relative;
            top: -12px;
        }

        /* Form Sections */
        .form-section {
            padding: 1.5rem;
            background: #f8f9fa;
            border-radius: 16px;
            border-left: 4px solid var(--wu-gee-teal);
        }

        .section-title {
            color: var(--wu-gee-dark-blue);
            font-weight: 700;
            font-size: 1rem;
            text-transform: uppercase;
            letter-spacing: 0.5px;
        }

        /* Modern Form Controls */
        .form-label {
            font-weight: 600;
            color: var(--wu-gee-dark-blue);
            font-size: 0.9rem;
            margin-bottom: 0.5rem;
        }

        .form-control-modern,
        .form-select {
            border: 2px solid #e9ecef;
            border-radius: 12px;
            padding: 0.75rem 1rem;
            font-size: 1rem;
            transition: all 0.3s ease;
            background: white;
        }

        .form-control-modern:focus,
        .form-select:focus {
            border-color: var(--wu-gee-teal);
            box-shadow: 0 0 0 4px rgba(30, 132, 127, 0.1);
            outline: none;
        }

        /* Password Field */
        .password-field {
            position: relative;
        }

        .eye-toggle {
            position: absolute;
            right: 1rem;
            top: 50%;
            transform: translateY(-50%);
            background: transparent;
            border: none;
            color: #adb5bd;
            cursor: pointer;
            padding: 0.5rem;
            transition: color 0.2s ease;
        }

        .eye-toggle:hover {
            color: var(--wu-gee-teal);
        }

        /* Password Strength */
        .password-strength {
            margin-top: 0.5rem;
        }

        .strength-bar {
            height: 4px;
            background: #e9ecef;
            border-radius: 4px;
            overflow: hidden;
        }

        .strength-fill {
            height: 100%;
            width: 0%;
            transition: all 0.3s ease;
            border-radius: 4px;
        }

        .strength-text {
            display: block;
            margin-top: 0.25rem;
            font-size: 0.75rem;
        }

        /* Role Selector */
        .role-selector .form-select {
            font-size: 1.05rem;
            padding: 1rem;
        }

        .student-level-panel {
            animation: slideDown 0.3s ease;
            margin-top: 1rem;
        }

        @keyframes slideDown {
            from {
                opacity: 0;
                transform: translateY(-10px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }

        /* Primary Button */
        .btn-wu-gee-primary {
            background: linear-gradient(135deg, var(--wu-gee-teal) 0%, var(--wu-gee-teal-light) 100%);
            border: none;
            color: white;
            font-weight: 600;
            padding: 1rem 2rem;
            border-radius: 12px;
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

        /* Animations */
        @keyframes fadeIn {
            from {
                opacity: 0;
                transform: translateY(20px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }

        @keyframes slideIn {
            from {
                opacity: 0;
                transform: translateX(-30px);
            }
            to {
                opacity: 1;
                transform: translateX(0);
            }
        }

        .animate-fade-in {
            animation: fadeIn 0.6s ease;
        }

        .animate-slide-in {
            animation: slideIn 0.6s ease;
        }

        /* Responsive */
        @media (max-width: 991px) {
            .register-card {
                padding: 2rem;
            }

            .form-section {
                padding: 1rem;
            }

            .math-symbol {
                font-size: 2.5rem;
            }
        }

        @media (max-width: 767px) {
            .progress-steps {
                padding: 0.5rem 0;
            }

            .step-number {
                width: 32px;
                height: 32px;
                font-size: 0.875rem;
            }

            .step-label {
                font-size: 0.65rem;
            }

            .register-card {
                padding: 1.5rem;
            }
        }
    </style>

<script>
        function togglePassword(id, btn) {
            const input = document.getElementById(id);
            const icon = btn.querySelector('i');
            if (input.type === 'password') {
                input.type = 'text';
                icon.classList.remove('fa-eye-slash');
                icon.classList.add('fa-eye');
            } else {
                input.type = 'password';
                icon.classList.remove('fa-eye');
                icon.classList.add('fa-eye-slash');
            }
        }

        // Password strength checker
        document.addEventListener('DOMContentLoaded', function() {
            const passwordField = document.getElementById('<%= txtPassword.ClientID %>');
            if (passwordField) {
                passwordField.addEventListener('input', function () {
                    const password = this.value;
                    const strengthBar = document.querySelector('.strength-fill');
                    const strengthText = document.querySelector('.strength-text');

                    let strength = 0;
                    let strengthLabel = '';
                    let strengthColor = '';

                    if (password.length > 0) {
                        // Length check
                        if (password.length >= 8) strength += 25;
                        if (password.length >= 12) strength += 10;

                        // Character variety
                        if (/[a-z]/.test(password)) strength += 15;
                        if (/[A-Z]/.test(password)) strength += 15;
                        if (/[0-9]/.test(password)) strength += 15;
                        if (/[^a-zA-Z0-9]/.test(password)) strength += 20;

                        if (strength <= 30) {
                            strengthLabel = 'Weak password';
                            strengthColor = '#dc3545';
                        } else if (strength <= 60) {
                            strengthLabel = 'Fair password';
                            strengthColor = '#ffc107';
                        } else if (strength <= 85) {
                            strengthLabel = 'Good password';
                            strengthColor = '#17a2b8';
                        } else {
                            strengthLabel = 'Strong password';
                            strengthColor = '#28a745';
                        }
                    } else {
                        strengthLabel = 'Enter password to check strength';
                        strengthColor = '#6c757d';
                    }

                    strengthBar.style.width = strength + '%';
                    strengthBar.style.backgroundColor = strengthColor;
                    strengthText.textContent = strengthLabel;
                    strengthText.style.color = strengthColor;
                });
            }
        });
</script>

</asp:Content> 