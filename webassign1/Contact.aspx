<%@ Page Title="Contact" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" 
    CodeBehind="Contact.aspx.cs" Inherits="webassign1.Contact" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

<main class="contact-section py-5">
    <div class="container">
        
        <!-- HEADER -->
        <div class="text-center mb-5">
            <h1 class="fw-bold text-wu-gee-dark-blue display-5">
                <i class="fa-solid fa-envelope-circle-check me-2 text-wu-gee-teal"></i> Contact Us
            </h1>
            <p class="lead text-muted">
                Have questions or feedback? We’d love to hear from you.
            </p>
        </div>

        <div class="row g-5 align-items-stretch">
            
            <!-- CONTACT INFO CARD -->
            <div class="col-lg-5">
                <div class="card shadow-sm border-0 h-100 gradient-info-card text-white">
                    <div class="card-body p-4">
                        <h4 class="fw-semibold mb-3">
                            <i class="fa-solid fa-headset me-2"></i> Get in Touch
                        </h4>
                        <p class="small opacity-90">
                            Whether you’re a student seeking help, a parent curious about our learning programs,
                            or a tutor interested in joining our team — we’re always ready to connect!
                        </p>
                        <hr class="border-light opacity-50" />
                        <ul class="list-unstyled mt-3">
                            <li class="mb-3">
                                <i class="fa-solid fa-envelope me-2"></i>
                                <strong>Email:</strong> 
                                <a href="mailto:support@wugeemath.com" class="link-light text-decoration-none">
                                    support@wugeemath.com
                                </a>
                            </li>
                            <li class="mb-3">
                                <i class="fa-solid fa-phone me-2"></i>
                                <strong>Phone:</strong> +60 12-345 6789
                            </li>
                            <li class="mb-3">
                                <i class="fa-solid fa-location-dot me-2"></i>
                                <strong>Address:</strong> WuGee Math HQ, Kuala Lumpur, Malaysia (Online Platform)
                            </li>
                            <li class="mb-3">
                                <i class="fa-solid fa-clock me-2"></i>
                                <strong>Office Hours:</strong> Mon – Fri, 9:00 AM – 6:00 PM (GMT+8)
                            </li>
                        </ul>
                        <div class="d-flex gap-3 fs-4 mt-4">
                            <a href="https://www.instagram.com/wugee_math_learn/" target="_blank" 
                               class="social-icon text-white">
                                <i class="fab fa-instagram"></i>
                            </a>
                        </div>
                    </div>
                </div>
            </div>

            <!-- CONTACT FORM CARD -->
            <div class="col-lg-7">
                <div class="card shadow-sm border-0 rounded-4">
                    <div class="card-body p-4">
                        <h4 class="fw-semibold text-wu-gee-teal mb-3">Send Us a Message</h4>
                        <p class="text-muted mb-4 small">
                            Fill out the form below, and we’ll get back to you within 24 hours.
                        </p>

                        <asp:Literal ID="litMessage" runat="server" />

                        <div class="mb-3">
                            <label class="form-label fw-semibold">Full Name</label>
                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control form-control-lg shadow-sm" placeholder="Enter your name" />
                            <asp:RequiredFieldValidator ID="rfvName" runat="server" 
                                ControlToValidate="txtName" ErrorMessage="Full Name is required." 
                                ForeColor="Red" ValidationGroup="ContactForm" />
                        </div>

     
                        <div class="mb-3">
                            <label class="form-label fw-semibold">Email</label>
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control form-control-lg shadow-sm" placeholder="you@example.com" />
                            <asp:RequiredFieldValidator ID="rfvEmail" runat="server"
                                ControlToValidate="txtEmail" ErrorMessage="Email is required."
                                ForeColor="Red" ValidationGroup="ContactForm" />
                            <asp:RegularExpressionValidator ID="revEmail" runat="server"
                                ControlToValidate="txtEmail" ErrorMessage="Please enter a valid email address."
                                ValidationExpression="^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$"
                                ForeColor="Red" ValidationGroup="ContactForm" />
                        </div>

          
                        <div class="mb-3">
                            <label class="form-label fw-semibold">Subject</label>
                            <asp:TextBox ID="txtSubject" runat="server" CssClass="form-control form-control-lg shadow-sm" placeholder="Subject of your message" />
                            <asp:RequiredFieldValidator ID="rfvSubject" runat="server"
                                ControlToValidate="txtSubject" ErrorMessage="Subject is required."
                                ForeColor="Red" ValidationGroup="ContactForm" />
                        </div>

       
                        <div class="mb-3">
                            <label class="form-label fw-semibold">Message</label>
                            <asp:TextBox ID="txtMessage" runat="server" TextMode="MultiLine" Rows="4"
                                CssClass="form-control form-control-lg shadow-sm" placeholder="Write your message here..." />
                            <asp:RequiredFieldValidator ID="rfvMessage" runat="server"
                                ControlToValidate="txtMessage" ErrorMessage="Message is required."
                                ForeColor="Red" ValidationGroup="ContactForm" />
                        </div>

                        <div class="text-end mt-4">
                            <asp:Button ID="btnSend" runat="server" Text="Send Message"
                                CssClass="btn btn-wu-gee-primary btn-lg px-5 shadow-sm"
                                OnClick="btnSend_Click" ValidationGroup="ContactForm" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</main>

<style>
    .contact-section {
        background: linear-gradient(180deg, #eaf8f6 0%, #ffffff 100%);
        min-height: 100vh;
    }

    .gradient-info-card {
        background: linear-gradient(145deg, #1e847f, #3bba9c);
        border-radius: 16px;
    }

    .social-icon {
        color: #fff;
        transition: all 0.3s ease;
    }

    .social-icon:hover {
        transform: translateY(-3px) scale(1.1);
        color: #f4fdfc;
    }

    .form-control-lg {
        border-radius: 10px;
        border: 1px solid #cfe7e5;
    }

    .btn-wu-gee-primary {
        background: linear-gradient(90deg, #1e847f, #3bba9c);
        border: none;
        color: white;
        border-radius: 10px;
        transition: 0.3s ease;
    }

    .btn-wu-gee-primary:hover {
        background: linear-gradient(90deg, #17665f, #2e9c8a);
        transform: translateY(-2px);
    }

    .text-wu-gee-dark-blue { color: #1c3144; }
    .text-wu-gee-teal { color: #1e847f; }
</style>

</asp:Content>
