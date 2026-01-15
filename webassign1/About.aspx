<%@ Page Title="About" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="webassign1.About" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main class="about-section py-5">
        <div class="container">
            <div class="text-center mb-5">
                <h1 class="fw-bold text-wu-gee-dark-blue">About WuGee Math</h1>
                <p class="lead text-muted">Making mathematics interactive, visual, and fun for learners of all ages.</p>
            </div>

            <!-- Mission -->
            <div class="row align-items-center mb-5">
                <div class="col-md-6">
                    <img src="/Images/about-mission.png" class="img-fluid rounded shadow-sm" alt="WuGee Mission" />
                </div>
                <div class="col-md-6">
                    <h3 class="fw-semibold text-wu-gee-teal">Our Mission</h3>
                    <p>
                        At <strong>WuGee Math</strong>, our mission is to transform how students learn mathematics.  
                        We believe math should be more than numbers on paper — it should be visual, intuitive, and enjoyable.  
                        Our lessons blend step-by-step explanations, instant feedback, and gamified challenges that make learning both meaningful and fun.
                    </p>
                </div>
            </div>

            <!-- Vision -->
            <div class="row align-items-center mb-5 flex-md-row-reverse">
                <div class="col-md-6">
                    <img src="/Images/about-vision.png" class="img-fluid rounded shadow-sm" alt="WuGee Vision" />
                </div>
                <div class="col-md-6">
                    <h3 class="fw-semibold text-wu-gee-teal">Our Vision</h3>
                    <p>
                        We envision a world where every learner — from primary school to secondary — can  
                        master mathematics at their own pace through personalized, data-driven lessons.  
                        By combining technology and education, WuGee Math helps students build confidence,  
                        curiosity, and critical thinking skills that last a lifetime.
                    </p>
                </div>
            </div>

            <!-- Features -->
            <div class="text-center mb-5">
                <h3 class="fw-semibold text-wu-gee-teal mb-4">Why Learn with WuGee?</h3>
                <div class="row g-4">
                    <div class="col-md-4">
                        <i class="fa-solid fa-lightbulb fa-3x text-wu-gee-teal mb-3"></i>
                        <h5>Interactive Lessons</h5>
                        <p class="text-muted">Engaging visuals, real-time feedback, and fun activities to make every concept clear.</p>
                    </div>
                    <div class="col-md-4">
                        <i class="fa-solid fa-user-graduate fa-3x text-wu-gee-teal mb-3"></i>
                        <h5>Expert Tutors</h5>
                        <p class="text-muted">Learn from experienced educators who simplify complex ideas and inspire curiosity.</p>
                    </div>
                    <div class="col-md-4">
                        <i class="fa-solid fa-trophy fa-3x text-wu-gee-teal mb-3"></i>
                        <h5>Personal Progress Tracking</h5>
                        <p class="text-muted">Stay motivated with visual dashboards that track your goals and achievements.</p>
                    </div>
                </div>
            </div>

            <!-- Tutors / Team -->
            <div class="text-center mb-5">
                <h3 class="fw-semibold text-wu-gee-teal mb-4">Meet Our Tutors</h3>
                <div class="row justify-content-center g-4">
                    <div class="col-md-3">
                        <img src="/Images/tutor1.jpg" class="rounded-circle mb-3 shadow" width="120" height="120" />
                        <h6>Ms. Tan Wei Ling</h6>
                        <p class="small text-muted">Algebra Specialist</p>
                    </div>
                    <div class="col-md-3">
                        <img src="/Images/tutor2.jpg" class="rounded-circle mb-3 shadow" width="120" height="120" />
                        <h6>Mr. Ahmad Rizal</h6>
                        <p class="small text-muted">Geometry & Trigonometry</p>
                    </div>
                    <div class="col-md-3">
                        <img src="/Images/tutor3.png" class="rounded-circle mb-3 shadow" width="120" height="120" />
                        <h6>Dr. Emily Wong</h6>
                        <p class="small text-muted">Calculus & Statistics</p>
                    </div>
                </div>
            </div>

            <!-- CTA -->
            <div class="text-center mt-5">
                <h4 class="fw-bold mb-3">Join thousands of learners mastering math today!</h4>
                <a href="Register.aspx" class="btn btn-wu-gee-primary btn-lg px-5">
                    Get Started <i class="fa-solid fa-arrow-right ms-2"></i>
                </a>
            </div>
        </div>
    </main>
<!-- Small style touch -->
<style>
    .about-section {
        background: linear-gradient(180deg, #f9fdfd 0%, #ffffff 100%);
    }
    .text-wu-gee-dark-blue {
        color: #1c3144;
    }
    .text-wu-gee-teal {
        color: #1e847f;
    }
</style>

</asp:Content>

   
