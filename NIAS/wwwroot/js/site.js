// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

    // تفعيل القائمة المتنقلة
    document.querySelector('.mobile-menu-btn').addEventListener('click', function() {
        document.getElementById('main-nav').classList.toggle('active');
    });

    // تأثير التمرير السلس للروابط
    document.querySelectorAll('a[href^="#"]').forEach(anchor => {
        anchor.addEventListener('click', function (e) {
            e.preventDefault();
            const targetId = this.getAttribute('href');
            if (targetId !== '#') {
                document.querySelector(targetId).scrollIntoView({
                    behavior: 'smooth'
                });
            }
        });
    });

    // العدادات التفاعلية
    function startCounters() {
        const counters = document.querySelectorAll('.counter');
    const speed = 200;

        counters.forEach(counter => {
            const target = +counter.getAttribute('data-target');
    const count = +counter.innerText;
    const increment = target / speed;

    if (count < target) {
        counter.innerText = Math.ceil(count + increment);
                setTimeout(() => startCounters(), 1);
            } else {
        counter.innerText = target + (target >= 1000 ? '+' : '');
            }
        });
    }

    // تشغيل العدادات عند التمرير إليها
    const statsSection = document.querySelector('.stats');
    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                startCounters();
                observer.unobserve(entry.target);
            }
        });
    }, {threshold: 0.5 });

    observer.observe(statsSection);
