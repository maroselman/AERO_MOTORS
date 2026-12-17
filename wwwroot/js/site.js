document.addEventListener("DOMContentLoaded", () => {
  const menu = document.getElementById("menuBtn");
  const nav = document.getElementById("nav");
  menu?.addEventListener("click", () => nav.classList.toggle("open"));

  // Lightweight reveal motion without requiring a JavaScript framework.
  const revealItems = document.querySelectorAll(".car-card, .manifesto-main, .manifesto-image, .experience-text, .experience-photo, .service-card");
  if ("IntersectionObserver" in window) {
    const observer = new IntersectionObserver(entries => {
      entries.forEach(entry => {
        if (entry.isIntersecting) {
          entry.target.classList.add("revealed");
          observer.unobserve(entry.target);
        }
      });
    }, { threshold: 0.12 });
    revealItems.forEach(item => { item.classList.add("will-reveal"); observer.observe(item); });
  }

  const toast = document.getElementById("toast");
  if (toast && toast.textContent.trim()) {
    toast.classList.add("show");
    setTimeout(() => toast.classList.remove("show"), 2800);
  }
});
