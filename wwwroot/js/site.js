function mostrarMensajeEasterEgg() {
    alert("\u00a1Felicidades! Encontraste un Easter Egg en el Landing Page de Respawn Shop. \ud83d\ude80");
}

document.addEventListener('DOMContentLoaded', function () {

    activarNavActivo();
    activarScrollReveal();
    activarHoverSonido();

});

function activarNavActivo() {
    const links = document.querySelectorAll('.nav-link, .nav-link-cart, .nav-link-admin');
    const currentPath = window.location.pathname.toLowerCase();

    links.forEach(function (link) {
        const href = link.getAttribute('href');
        if (href && currentPath === href.toLowerCase()) {
            link.classList.add('nav-active');
        }
    });
}

function activarScrollReveal() {
    const style = document.createElement('style');
    style.textContent = `
        .reveal { opacity: 0; transform: translateY(24px); transition: opacity 0.55s ease, transform 0.55s ease; }
        .reveal.visible { opacity: 1; transform: translateY(0); }
    `;
    document.head.appendChild(style);

    const targets = document.querySelectorAll(
        '.why-card, .cat-card, .feat-card, .prod-card, .trust-item'
    );

    targets.forEach(function (el) {
        el.classList.add('reveal');
    });

    const observer = new IntersectionObserver(function (entries) {
        entries.forEach(function (entry) {
            if (entry.isIntersecting) {
                entry.target.classList.add('visible');
                observer.unobserve(entry.target);
            }
        });
    }, { threshold: 0.12 });

    targets.forEach(function (el) {
        observer.observe(el);
    });
}

function activarHoverSonido() {
    const AudioCtx = window.AudioContext || window.webkitAudioContext;
    if (!AudioCtx) return;

    let ctx = null;

    function playBlip(freq, duration) {
        if (!ctx) ctx = new AudioCtx();
        const osc = ctx.createOscillator();
        const gain = ctx.createGain();
        osc.connect(gain);
        gain.connect(ctx.destination);
        osc.type = 'square';
        osc.frequency.setValueAtTime(freq, ctx.currentTime);
        gain.gain.setValueAtTime(0.04, ctx.currentTime);
        gain.gain.exponentialRampToValueAtTime(0.001, ctx.currentTime + duration);
        osc.start(ctx.currentTime);
        osc.stop(ctx.currentTime + duration);
    }

    document.querySelectorAll('.nav-link, .btn-hero-primary, .btn-add-cart, .filter-btn').forEach(function (el) {
        el.addEventListener('mouseenter', function () {
            playBlip(440, 0.07);
        });
        el.addEventListener('click', function () {
            playBlip(880, 0.1);
        });
    });
}
