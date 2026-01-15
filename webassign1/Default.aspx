<%@ Page Title="WuGee Math — Learn, Practice, Shine"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Default.aspx.cs"
    Inherits="webassign1._Default" %>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">

<!-- Extra Libraries -->
<link href="https://cdnjs.cloudflare.com/ajax/libs/aos/2.3.4/aos.css" rel="stylesheet" />
<link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" rel="stylesheet" />

<style>
/* ---------------- HERO SECTION ---------------- */
.hero-section {
    background-image: url('/Images/math-background.jpg');
    background-size: cover;
    background-position: center;
    position: relative;
    color: white;
    display: flex;
    align-items: center;
    justify-content: center;
    min-height: 600px;
    overflow: hidden;
}
.hero-section::before {
    content: "";
    position: absolute;
    inset: 0;
    background: rgba(0,0,0,0.6);
    z-index: 1;
}
.hero-section .container {
    position: relative;
    z-index: 2;
}
.hero-glass {
    background: rgba(255,255,255,0.08);
    border: 1px solid rgba(255,255,255,0.2);
    backdrop-filter: blur(6px);
    border-radius: 20px;
    padding: 3rem;
}
.hero-float {
    position: absolute;
    opacity: 0.2;
    font-size: 3rem;
    animation: floatY 7s ease-in-out infinite, driftX 20s linear infinite;
}
.hero-float:nth-child(1){ top:10%; left:8%; animation-delay:0s; }
.hero-float:nth-child(2){ top:20%; right:10%; animation-delay:.8s; }
.hero-float:nth-child(3){ bottom:16%; left:12%; animation-delay:1.4s; }
.hero-float:nth-child(4){ bottom:12%; right:16%; animation-delay:2.1s; }

@keyframes floatY { 0%,100%{transform:translateY(0);} 50%{transform:translateY(-18px);} }
@keyframes driftX { 0%,100%{transform:translateX(0);} 50%{transform:translateX(12px);} }

.hero-logo {
    width: 120px;
    height: auto;
}
.btn-wu-gee-primary {
    background: linear-gradient(90deg,#1e847f,#3bba9c);
    color: white;
    border: none;
    transition: all .3s ease;
}
.btn-wu-gee-primary:hover {
    transform: translateY(-2px);
    box-shadow: 0 6px 15px rgba(30,132,127,0.25);
}
.btn-outline-contrast {
    color: white;
    border: 2px solid #fff;
    transition: all .3s ease;
}
.btn-outline-contrast:hover {
    background: #fff;
    color: #1e847f;
}

/* ---------------- TOPICS SECTION ---------------- */
#topics {
    padding: 80px 0;
    background: #ffffff;
}
#topics .feature-card {
    border: none;
    border-radius: 15px;
    transition: all 0.3s ease;
}
#topics .feature-card:hover {
    transform: translateY(-6px);
    box-shadow: 0 8px 18px rgba(0,0,0,0.1);
}

/* ---------------- WHY US SECTION ---------------- */
#stats {
    background: #f9fdfd;
    padding: 80px 0;
}
#stats h2 {
    font-weight: 700;
    color: #1c3144;
}
.stat {
    font-size: 2.4rem;
    font-weight: 800;
    color: #1e847f;
}

/* ---------------- TESTIMONIALS SECTION ---------------- */
#testimonials {
    background: #ffffff;
    padding: 80px 0;
}
#testimonials h2 {
    color: #1c3144;
    font-weight: 700;
}
.avatar {
    width: 70px;
    height: 70px;
    border-radius: 50%;
    border: 3px solid #fff;
    box-shadow: 0 4px 10px rgba(0,0,0,0.1);
}

/* ---------------- TUTORS SECTION ---------------- */
#tutors {
    background: #f9f9f9;
    padding: 80px 0;
}
#tutors img {
    border-radius: 50%;
    transition: all 0.3s ease;
}
#tutors img:hover {
    transform: scale(1.08);
}

/* ---------------- PARTNERS SECTION ---------------- */
#partners {
    padding: 70px 0;
}
#partners img {
    transition: transform 0.3s ease;
}
#partners img:hover {
    transform: scale(1.1);
}

/* ---------------- CTA SECTION ---------------- */
.cta-banner {
    background: linear-gradient(135deg,#1e847f,#3bba9c);
    padding: 90px 0;
}
.cta-banner .btn {
    background: #fff;
    color: #1e847f;
    font-weight: 600;
    border-radius: 50px;
    transition: all .3s ease;
}
.cta-banner .btn:hover {
    background: #f1f1f1;
    transform: scale(1.05);
}
</style>

<!-- HERO -->
<header class="hero-section text-center">
    <i class="fa-solid fa-plus hero-float"></i>
    <i class="fa-solid fa-xmark hero-float"></i>
    <i class="fa-solid fa-square-root-variable hero-float"></i>
    <i class="fa-solid fa-infinity hero-float"></i>

    <div class="container hero-glass">
        <img src="/Images/WuGee_Logo.jpg" alt="WuGee Math Logo" class="hero-logo mb-3" />
        <h1 class="mb-3 fw-bold">Master Math with Confidence</h1>
        <p class="lead mb-4"><span id="typed"></span></p>
        <div class="d-flex justify-content-center gap-3">
            <a href="/Register.aspx" class="btn btn-wu-gee-primary"><i class="fa-solid fa-rocket me-2"></i> Start Learning</a>
            <a href="#topics" class="btn btn-outline-contrast">Explore Topics</a>
        </div>
    </div>
</header>

<!-- TOPICS -->
<section id="topics" class="bg-light">
  <div class="container">
    <div class="text-center mb-5" data-aos="fade-up">
      <span class="tag">Structured Learning • Age-Based Levels • Interactive Practice</span>
      <h2 class="mt-3">Choose Your Learning Level</h2>
      <p class="text-muted">Start from the basics or challenge yourself with advanced math problems — WuGee Math grows with you!</p>
    </div>

    <div class="row g-4">
      <!-- Combined Card -->
      <div class="col-md-12" data-aos="zoom-in">
        <div class="card feature-card h-100 shadow-sm border-0">
          <div class="row g-0 align-items-center">
            <div class="col-lg-6 text-center p-4">
              <i class="fa-solid fa-child-reaching fa-4x text-primary mb-3"></i>
              <i class="fa-solid fa-user-graduate fa-4x text-success mb-3 ms-3"></i>
              <h4 class="card-title mb-3">Primary & Secondary Levels</h4>
              <p class="text-muted">
                Learn math from fundamental operations to algebra and graphing — all in one smooth path designed for your pace.
              </p>
              <a href="Modules.aspx" class="btn btn-outline-wu-gee-primary mt-2 px-4">
                Explore All Levels
              </a>
            </div>
            <div class="col-lg-6 p-4">
              <ul class="text-start text-muted small">
                <li><b>Primary:</b> Arithmetic, fractions, measurement, and word problems.</li>
                <li><b>Secondary:</b> Algebra, linear equations, graphing, and problem solving.</li>
                <li><b>Interactive Practice:</b> Step-by-step hints, real-world examples.</li>
                <li><b>Progress Tracking:</b> Streaks, achievements, and detailed analytics.</li>
              </ul>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</section>


<!-- WHY US -->
<section id="stats">
    <div class="container">
        <div class="row align-items-center g-5">
            <div class="col-lg-6" data-aos="fade-right">
                <h2>Why Learners Love WuGee</h2>
                <ul class="list-unstyled mt-3">
                    <li><i class="fa-solid fa-check text-success me-2"></i> Bite-size lessons with instant feedback</li>
                    <li><i class="fa-solid fa-check text-success me-2"></i> Visual explanations & step-by-step hints</li>
                    <li><i class="fa-solid fa-check text-success me-2"></i> Practice sets that adapt to your pace</li>
                </ul>
            </div>
            <div class="col-lg-6 text-center" data-aos="fade-left">
                <div class="row g-4">
                    <div class="col-6"><div class="stat" data-count="12000">0</div><div class="text-muted">Learners</div></div>
                    <div class="col-6"><div class="stat" data-count="320">0</div><div class="text-muted">Lessons</div></div>
                    <div class="col-6"><div class="stat" data-count="94">0</div><div class="text-muted">Satisfaction %</div></div>
                    <div class="col-6"><div class="stat" data-count="850">0</div><div class="text-muted">5★ Reviews</div></div>
                </div>
            </div>
        </div>
    </div>
</section>

<!-- TESTIMONIALS -->
<section id="testimonials">
    <div class="container text-center">
        <h2 data-aos="fade-up">What Students Say</h2>
        <p class="text-muted mb-5">Real improvement, real confidence.</p>
        <div id="reviewCarousel" class="carousel slide" data-bs-ride="carousel" data-aos="zoom-in" data-bs-interval="2500">

            <div class="carousel-inner">
                <div class="carousel-item active">
                    <p class="mx-auto" style="max-width:700px;">“The visual hints made Algebra click for me. I finally enjoy math!”</p>
                    <img src="/Images/student1.jpg" class="avatar mt-3" alt="Student A" />
                    <div class="small text-muted mt-2">Midoriya — Year 11</div>
                </div>
                <div class="carousel-item">
                    <p class="mx-auto" style="max-width:700px;">“Short lessons + practice sets = perfect for busy schedule.”</p>
                    <img src="/Images/student2.png" class="avatar mt-3" alt="Student B" />
                    <div class="small text-muted mt-2">Bakugo — SPM</div>
                </div>
                <div class="carousel-item">
                    <p class="mx-auto" style="max-width:700px;">“My test scores went up 20%. The steps are so clear.”</p>
                    <img src="/Images/student3.jpg" class="avatar mt-3" alt="Student C" />
                    <div class="small text-muted mt-2">Shoto — O-Level</div>
                </div>
            </div>
        </div>
    </div>
</section>

<!-- TUTORS -->
<section id="tutors">
    <div class="container text-center">
        <h2 data-aos="fade-up">Meet Our Tutors</h2>
        <p class="text-muted">Qualified educators who make math easy and fun.</p>
        <div class="row mt-4 g-4">
            <div class="col-md-3" data-aos="zoom-in">
                <img src="/Images/tutor1.jpg" width="120" height="120" class="shadow" />
                <h6>Mr. Gojo</h6><p class="small text-muted">Algebra Specialist</p>
            </div>
            <div class="col-md-3" data-aos="zoom-in" data-aos-delay="100">
                <img src="/Images/tutor2.jpg" width="120" height="120" class="shadow" />
                <h6>Mr. Ziraya</h6><p class="small text-muted">Geometry & Trigonometry</p>
            </div>
            <div class="col-md-3" data-aos="zoom-in" data-aos-delay="200">
                <img src="/Images/tutor3.png" width="120" height="120" class="shadow" />
                <h6>Dr. Koro</h6><p class="small text-muted">Calculus & Statistics</p>
            </div>
            <div class="col-md-3" data-aos="zoom-in" data-aos-delay="300">
                <img src="/Images/tutor4.jpg" width="120" height="120" class="shadow" />
                <h6>Mr. Kishibe</h6><p class="small text-muted">Exam Preparation Coach</p>
            </div>
        </div>
    </div>
</section>

<!-- PARTNERS -->
<section id="partners" class="text-center bg-white">
    <div class="container">
        <h2 data-aos="fade-up">Supported By</h2>
        <p class="text-muted mb-4">WuGee Math collaborates with educational institutions and communities to inspire students worldwide.</p>
        <div class="d-flex justify-content-center flex-wrap align-items-center gap-4" data-aos="zoom-in">
            <img src="/Images/apu_logo.jpg" alt="Partner 1" height="90" class="shadow-sm rounded bg-light p-2" />
        </div>
    </div>
</section>

<!-- CTA -->
<section id="enroll" class="cta-banner text-center text-white">
    <div class="container" data-aos="zoom-in">
        <h2 class="mb-3">Ready to Level Up Your Math?</h2>
        <p class="mb-4">Join thousands of learners and start your journey today.</p>
        <a href="/Register.aspx" class="btn wu-gee-cta-final" id="confettiBtn">Create Free Account</a>
    </div>
</section>

<!-- JS -->
<script src="https://cdn.jsdelivr.net/npm/typed.js@2.1.0/dist/typed.umd.js"></script>
<script src="https://cdnjs.cloudflare.com/ajax/libs/aos/2.3.4/aos.js"></script>
<script src="https://cdn.jsdelivr.net/npm/canvas-confetti@1.9.3/dist/confetti.browser.min.js"></script>

<script>
    new Typed('#typed', {
        strings: ['Visual lessons you can feel.', 'Practice that adapts to you.', 'Math, made simple — and fun.'],
        typeSpeed: 36, backSpeed: 20, backDelay: 1100, loop: true
    });
    AOS.init({ duration: 700, once: true, offset: 80 });
    document.getElementById('confettiBtn').addEventListener('click', () => { confetti({ particleCount: 120, spread: 70, origin: { y: .65 } }); });
</script>
<script>
    // Smooth animated stats counters
    document.addEventListener("DOMContentLoaded", () => {
        const counters = document.querySelectorAll('.stat');
        const speed = 40; 
        const animateCount = (el) => {
            const target = +el.dataset.count;
            let count = 0;
            const increment = Math.ceil(target / 80);
            const update = () => {
                count += increment;
                if (count > target) count = target;
                el.textContent = count.toLocaleString();
                if (count < target) requestAnimationFrame(update);
            };
            update();
        };

        const observer = new IntersectionObserver(entries => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    animateCount(entry.target);
                    observer.unobserve(entry.target); 
                }
            });
        }, { threshold: 0.4 });

        counters.forEach(c => observer.observe(c));
    });
</script>


</asp:Content>

