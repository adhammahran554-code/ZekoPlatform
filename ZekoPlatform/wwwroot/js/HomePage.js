
document.addEventListener("DOMContentLoaded", function () {

    // Add animation when cards appear
    const cards = document.querySelectorAll(".service-card");

    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add("show-card");
                observer.unobserve(entry.target);
            }
        });
    }, {
        threshold: 0.15
    });

    cards.forEach(card => observer.observe(card));

    // Welcome animation
    const teacher = document.querySelector(".teacher-image-wrapper");

    teacher.style.opacity = "0";
    teacher.style.transform = "translateY(20px)";

    setTimeout(() => {
        teacher.style.transition = "all 0.7s ease";
        teacher.style.opacity = "1";
        teacher.style.transform = "translateY(0)";
    }, 150);

});
