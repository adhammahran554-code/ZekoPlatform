/* =====================================================
   طلاب الزيكو — site.js
   بدون مكتبات. الفهرس:
   1 القائمة الجانبية · 2 ظل الشريط عند التمرير · 3 نقرة الأزرار
   4 شرارات الشعار · 5 الظهور التدريجي · 6 رسائل Toast
   ===================================================== */
(function () {
    "use strict";

    var doc = document;
    var body = doc.body;
    var reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
    var DESKTOP = window.matchMedia("(min-width: 900px)");

    /* ---------- 1) القائمة الجانبية على الموبايل ---------- */
    var toggle = doc.getElementById("navToggle");
    var closeBtn = doc.getElementById("navClose");
    var nav = doc.getElementById("mainNav");
    var overlay = doc.getElementById("navOverlay");

    function isOpen() { return nav && nav.classList.contains("is-open"); }

    function openNav() {
        if (!nav || DESKTOP.matches) return;
        nav.classList.add("is-open");
        overlay.hidden = false;
        requestAnimationFrame(function () { overlay.classList.add("is-visible"); });
        body.classList.add("nav-open");
        toggle.setAttribute("aria-expanded", "true");
        toggle.setAttribute("aria-label", "إغلاق القائمة");
        var first = nav.querySelector(".nav-link, .btn");
        if (first) first.focus({ preventScroll: true });
    }

    function closeNav(returnFocus) {
        if (!nav) return;
        nav.classList.remove("is-open");
        overlay.classList.remove("is-visible");
        body.classList.remove("nav-open");
        toggle.setAttribute("aria-expanded", "false");
        toggle.setAttribute("aria-label", "فتح القائمة");
        setTimeout(function () { if (!isOpen()) overlay.hidden = true; }, 260);
        if (returnFocus) toggle.focus({ preventScroll: true });
    }

    if (toggle && nav && overlay) {
        toggle.addEventListener("click", function () { isOpen() ? closeNav(true) : openNav(); });
        if (closeBtn) closeBtn.addEventListener("click", function () { closeNav(true); });
        overlay.addEventListener("click", function () { closeNav(true); });

        // إغلاق عند الضغط على أي رابط داخل القائمة
        nav.addEventListener("click", function (e) {
            if (e.target.closest("a")) closeNav(false);
        });

        // Escape + حصر التنقل بالـ Tab داخل القائمة وهي مفتوحة
        doc.addEventListener("keydown", function (e) {
            if (!isOpen()) return;
            if (e.key === "Escape") { closeNav(true); return; }
            if (e.key !== "Tab") return;
            var items = nav.querySelectorAll("a[href], button:not([disabled])");
            if (!items.length) return;
            var first = items[0], last = items[items.length - 1];
            if (e.shiftKey && doc.activeElement === first) { e.preventDefault(); last.focus(); }
            else if (!e.shiftKey && doc.activeElement === last) { e.preventDefault(); first.focus(); }
        });

        // عند تكبير الشاشة تُغلق القائمة الجانبية تلقائياً
        var onChange = function () { if (DESKTOP.matches && isOpen()) closeNav(false); };
        if (DESKTOP.addEventListener) DESKTOP.addEventListener("change", onChange);
        else DESKTOP.addListener(onChange);
    }

    /* ---------- 2) ظل الشريط عند التمرير ---------- */
    var header = doc.getElementById("siteHeader");
    if (header) {
        var ticking = false;
        var update = function () {
            header.classList.toggle("is-scrolled", window.scrollY > 8);
            ticking = false;
        };
        window.addEventListener("scroll", function () {
            if (!ticking) { ticking = true; requestAnimationFrame(update); }
        }, { passive: true });
        update();
    }

    /* ---------- 3) نقرة الأزرار (حركة "بوب") ---------- */
    doc.addEventListener("pointerdown", function (e) {
        var btn = e.target.closest(".btn");
        if (!btn || reduceMotion) return;
        btn.classList.remove("is-popping");
        void btn.offsetWidth;                       // إعادة تشغيل الحركة
        btn.classList.add("is-popping");
    });
    doc.addEventListener("animationend", function (e) {
        if (e.target.classList && e.target.classList.contains("is-popping")) e.target.classList.remove("is-popping");
    });

    /* ---------- 4) شرارات عند الضغط على الشعار ---------- */
    var brand = doc.getElementById("brand");
    if (brand && !reduceMotion) {
        brand.addEventListener("click", function (e) {
            var rect = brand.querySelector(".brand-mascot").getBoundingClientRect();
            var cx = rect.left + rect.width / 2, cy = rect.top + rect.height / 2;
            var icons = ["⭐", "✨", "🎈", "📚", "✏️", "💡"];
            for (var i = 0; i < 6; i++) {
                var s = doc.createElement("span");
                var angle = (Math.PI * 2 * i) / 6;
                s.className = "spark";
                s.textContent = icons[i];
                s.style.left = cx + "px";
                s.style.top = cy + "px";
                s.style.setProperty("--dx", Math.cos(angle) * 60 + "px");
                s.style.setProperty("--dy", Math.sin(angle) * 60 + "px");
                s.setAttribute("aria-hidden", "true");
                body.appendChild(s);
                setTimeout(s.remove.bind(s), 850);
            }
        });
    }

    /* ---------- 5) ظهور تدريجي (اختياري: data-reveal) ---------- */
    var revealEls = doc.querySelectorAll("[data-reveal]");
    if (revealEls.length) {
        if ("IntersectionObserver" in window && !reduceMotion) {
            var io = new IntersectionObserver(function (entries) {
                entries.forEach(function (en) {
                    if (en.isIntersecting) { en.target.classList.add("is-visible"); io.unobserve(en.target); }
                });
            }, { threshold: 0.12 });
            revealEls.forEach(function (el) { io.observe(el); });
        } else {
            revealEls.forEach(function (el) { el.classList.add("is-visible"); });
        }
    }

    /* ---------- 6) رسائل Toast: Zeko.toast("تم الحفظ ✅") ---------- */
    function toast(message, ms) {
        var region = doc.getElementById("toastRegion");
        if (!region) return;
        var t = doc.createElement("div");
        t.className = "toast";
        t.textContent = message;
        region.appendChild(t);
        setTimeout(function () {
            t.classList.add("is-leaving");
            setTimeout(function () { t.remove(); }, 260);
        }, ms || 3000);
    }

    window.Zeko = window.Zeko || {};
    window.Zeko.toast = toast;
    window.Zeko.openNav = openNav;
    window.Zeko.closeNav = closeNav;
})();
