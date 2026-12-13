// Fade-in elements as they scroll into view
document.addEventListener("DOMContentLoaded", () => {
    const observer = new IntersectionObserver(entries => {
        entries.forEach(e => {
            if (e.isIntersecting) {
                e.target.classList.add("show");
                observer.unobserve(e.target);
            }
        });
    }, { threshold: 0.1 });
    document.querySelectorAll(".reveal").forEach(el => observer.observe(el));

    // Auto-hide alerts after 4 seconds
    setTimeout(() => {
        document.querySelectorAll(".toast-wrap .alert").forEach(a => bootstrap.Alert.getOrCreateInstance(a).close());
    }, 4000);

    // Show chosen file name on resume upload
    const resume = document.getElementById("Resume");
    if (resume) {
        resume.addEventListener("change", () => {
            const label = document.getElementById("resumeName");
            if (label) label.textContent = resume.files.length ? resume.files[0].name : "No file chosen";
        });
    }
});
