<%@ Page Title="Reset Password" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="ResetPassword.aspx.cs" Inherits="webassign1.ResetPassword" %>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="reset-wrapper d-flex justify-content-center align-items-center py-5">

        <div class="reset-card shadow-lg p-4 rounded-4">
            
            <!-- Header -->
            <div class="text-center mb-4">
                <i class="fa-solid fa-lock-open fa-3x text-wu-gee-teal mb-3"></i>
                <h2 class="fw-bold text-wu-gee-dark-blue">Reset Your Password</h2>
                <p class="text-muted">Enter your new password below.</p>
            </div>

            <asp:Literal ID="litMessage" runat="server" />
            <asp:HiddenField ID="hfToken" runat="server" />

            <asp:Panel ID="pnlReset" runat="server" Visible="False">

                <!-- New password -->
                <div class="mb-3 position-relative">
                    <label class="form-label fw-semibold">New Password</label>
                    <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control form-control-lg shadow-sm pe-5"
                        TextMode="Password" placeholder="Enter new password" />
                    <span class="eye-toggle" onclick="togglePassword('<%= txtNewPassword.ClientID %>', this)">
                        <i class="fa-solid fa-eye-slash"></i>
                    </span>

                    <asp:RequiredFieldValidator ID="rfvNewPass" runat="server"
                        ControlToValidate="txtNewPassword"
                        ErrorMessage="New Password is required."
                        ForeColor="Red" ValidationGroup="ResetPassword" />
                </div>

                <!-- Confirm password -->
                <div class="mb-3 position-relative">
                    <label class="form-label fw-semibold">Confirm New Password</label>
                    <asp:TextBox ID="txtConfirmPassword" runat="server"
                        CssClass="form-control form-control-lg shadow-sm pe-5"
                        TextMode="Password" placeholder="Re-enter new password" />

                    <span class="eye-toggle" onclick="togglePassword('<%= txtConfirmPassword.ClientID %>', this)">
                        <i class="fa-solid fa-eye-slash"></i>
                    </span>

                    <div class="text-danger mt-1 small">
                        <asp:RequiredFieldValidator ID="rfvConfirmPass" runat="server"
                            ControlToValidate="txtConfirmPassword"
                            ErrorMessage="Confirm Password is required."
                            Display="Dynamic"
                            ForeColor="Red"
                            ValidationGroup="ResetPassword" />

                        <asp:CompareValidator ID="cvPass" runat="server"
                            ControlToValidate="txtConfirmPassword"
                            ControlToCompare="txtNewPassword"
                            ErrorMessage="Passwords do not match."
                            Display="Dynamic"
                            ForeColor="Red"
                            ValidationGroup="ResetPassword" />
                    </div>
                </div>


                <!-- Submit Button -->
               <div class="text-center">
                    <asp:Button ID="btnResetPassword" runat="server"
                        Text="Set New Password"
                        CssClass="btn btn-wu-gee-primary btn-lg mt-3 shadow-sm"
                        ValidationGroup="ResetPassword"
                        OnClick="btnResetPassword_Click" />
                </div>

            </asp:Panel>
        </div>
    </div>


    <!-- Styles -->
    <style>
        .reset-wrapper {
            min-height: 80vh;
        }

        .reset-card {
            width: 100%;
            max-width: 400px;
            background: #ffffff;
            border-radius: 20px;
            animation: fadeIn 0.4s ease;
        }

        .text-wu-gee-dark-blue {
            color: #1c3144;
        }

        .text-wu-gee-teal {
            color: #1e847f;
        }

        /* Gradient Primary Button */
        .btn-wu-gee-primary {
            background: linear-gradient(90deg, #1e847f, #3bba9c);
            border: none;
            color: white;
            transition: 0.25s ease;
        }

        .btn-wu-gee-primary:hover {
            transform: translateY(-2px);
            box-shadow: 0 8px 16px rgba(0, 0, 0, .15);
        }

        /* Eye Toggle Icon */
        .eye-toggle {
            position: absolute;
            right: 40px;
            top: 56%;
            transform: translateY(-50%);
            cursor: pointer;
            color: #888;
        }

        .eye-toggle:hover {
            color: #1e847f;
        }

        /* Fade-in animation */
        @keyframes fadeIn {
            from { opacity: 0; transform: translateY(15px); }
            to { opacity: 1; transform: translateY(0); }
        }
    </style>


    <!-- Show/Hide Password Script -->
    <script>
        function togglePassword(id, btn) {
            const input = document.getElementById(id);
            const icon = btn.querySelector('i');

            if (input.type === "password") {
                input.type = "text";
                icon.classList.replace("fa-eye-slash", "fa-eye");
            } else {
                input.type = "password";
                icon.classList.replace("fa-eye", "fa-eye-slash");
            }
        }
    </script>

</asp:Content>
