<%@ Page Title="FAQ" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FAQ.aspx.cs" Inherits="webassign1.FAQ" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<main class="faq-section py-5">
    <div class="container">
        <div class="text-center mb-5">
            <h1 class="fw-bold text-wu-gee-dark-blue">Frequently Asked Questions</h1>
            <p class="lead text-muted">Find quick answers to common questions about WuGee Math.</p>
        </div>

        <div class="accordion shadow-sm" id="faqAccordion">
            <!-- Q1 -->
            <div class="accordion-item">
                <h2 class="accordion-header" id="headingOne">
                    <button class="accordion-button fw-semibold" type="button" data-bs-toggle="collapse"
                        data-bs-target="#collapseOne" aria-expanded="true" aria-controls="collapseOne">
                        💡 What is WuGee Math?
                    </button>
                </h2>
                <div id="collapseOne" class="accordion-collapse collapse show" aria-labelledby="headingOne"
                    data-bs-parent="#faqAccordion">
                    <div class="accordion-body">
                        WuGee Math is an interactive online learning platform designed to make mathematics more engaging,
                        visual, and personalized. Our lessons include instant feedback, step-by-step guidance, and progress tracking
                        to help students learn at their own pace.
                    </div>
                </div>
            </div>

            <!-- Q2 -->
            <div class="accordion-item">
                <h2 class="accordion-header" id="headingTwo">
                    <button class="accordion-button collapsed fw-semibold" type="button" data-bs-toggle="collapse"
                        data-bs-target="#collapseTwo" aria-expanded="false" aria-controls="collapseTwo">
                        🎓 Who can use WuGee Math?
                    </button>
                </h2>
                <div id="collapseTwo" class="accordion-collapse collapse" aria-labelledby="headingTwo"
                    data-bs-parent="#faqAccordion">
                    <div class="accordion-body">
                        WuGee Math is suitable for <strong>primary and secondary level</strong> learners who want to improve their math skills.  
                        Parents and tutors can also register to monitor student progress or teach through the platform.
                    </div>
                </div>
            </div>

            <!-- Q3 -->
            <div class="accordion-item">
                <h2 class="accordion-header" id="headingThree">
                    <button class="accordion-button collapsed fw-semibold" type="button" data-bs-toggle="collapse"
                        data-bs-target="#collapseThree" aria-expanded="false" aria-controls="collapseThree">
                        🧮 What topics are available on WuGee Math?
                    </button>
                </h2>
                <div id="collapseThree" class="accordion-collapse collapse" aria-labelledby="headingThree"
                    data-bs-parent="#faqAccordion">
                    <div class="accordion-body">
                        We offer a wide range of topics, including:
                        <ul>
                            <li>Arithmetic operations and fractions (Primary level)</li>
                            <li>Algebra, Geometry, and Statistics (Secondary level)</li>
                        </ul>
                        More topics are added regularly to keep up with school curricula.
                    </div>
                </div>
            </div>

            <!-- Q4 -->
            <div class="accordion-item">
                <h2 class="accordion-header" id="headingFour">
                    <button class="accordion-button collapsed fw-semibold" type="button" data-bs-toggle="collapse"
                        data-bs-target="#collapseFour" aria-expanded="false" aria-controls="collapseFour">
                        💰 Is WuGee Math free to use?
                    </button>
                </h2>
                <div id="collapseFour" class="accordion-collapse collapse" aria-labelledby="headingFour"
                    data-bs-parent="#faqAccordion">
                    <div class="accordion-body">
                        Yes! WuGee Math provides <strong>free access</strong> to basic lessons and practice modules.  
                        Premium features, such as tutor-guided sessions or advanced analytics, may be added in the future.
                    </div>
                </div>
            </div>

            <!-- Q5 -->
            <div class="accordion-item">
                <h2 class="accordion-header" id="headingFive">
                    <button class="accordion-button collapsed fw-semibold" type="button" data-bs-toggle="collapse"
                        data-bs-target="#collapseFive" aria-expanded="false" aria-controls="collapseFive">
                        👩‍🏫 How can tutors join WuGee Math?
                    </button>
                </h2>
                <div id="collapseFive" class="accordion-collapse collapse" aria-labelledby="headingFive"
                    data-bs-parent="#faqAccordion">
                    <div class="accordion-body">
                        Tutors can register an account and select the <strong>“Tutor”</strong> role during signup.  
                        They can start creating lessons, managing student groups, and tracking performance.
                    </div>
                </div>
            </div>

            <!-- Q6 -->
            <div class="accordion-item">
                <h2 class="accordion-header" id="headingSix">
                    <button class="accordion-button collapsed fw-semibold" type="button" data-bs-toggle="collapse"
                        data-bs-target="#collapseSix" aria-expanded="false" aria-controls="collapseSix">
                        📞 How can I contact support?
                    </button>
                </h2>
                <div id="collapseSix" class="accordion-collapse collapse" aria-labelledby="headingSix"
                    data-bs-parent="#faqAccordion">
                    <div class="accordion-body">
                        You can reach our support team anytime through our <a href="Contact.aspx" class="text-wu-gee-teal fw-semibold">Contact Page</a>  
                        or email us at <a href="mailto:support@wugeemath.com" class="text-decoration-none">support@wugeemath.com</a>.
                    </div>
                </div>
            </div>
        </div>
    </div>
</main>

<!-- FAQ Styles -->
<style>
    .faq-section {
        background: linear-gradient(180deg, #f9fdfd 0%, #ffffff 100%);
    }
    .accordion-button {
        color: #1c3144;
        background-color: #f8f9fa;
        transition: all 0.2s ease;
    }
    .accordion-button:not(.collapsed) {
        color: #fff;
        background-color: #1e847f;
        box-shadow: inset 0 -1px 0 rgba(0,0,0,.125);
    }
    .accordion-button:focus {
        box-shadow: 0 0 0 .25rem rgba(30,132,127,.25);
    }
    .accordion-body {
        font-size: 1rem;
        color: #333;
    }
    .text-wu-gee-dark-blue {
        color: #1c3144;
    }
    .text-wu-gee-teal {
        color: #1e847f;
    }
</style>

</asp:Content>

