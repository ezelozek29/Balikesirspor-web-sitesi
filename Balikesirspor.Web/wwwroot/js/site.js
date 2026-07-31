// ---- Navbar: sayfa kaydırılınca zemin kazanır ----
const ustBar = document.querySelector('.ust-bar');
const menu = document.querySelector('.ana-menu');
const menuDugmesi = document.querySelector('.menu-dugmesi');

function barGuncelle() {
    if (!ustBar) return;
    ustBar.classList.toggle('kaydi', window.scrollY > 40);
}
window.addEventListener('scroll', barGuncelle, { passive: true });
barGuncelle();

// ---- Mobil menü ----
menuDugmesi?.addEventListener('click', () => menu.classList.toggle('acik'));
menu?.querySelectorAll('a').forEach(a =>
    a.addEventListener('click', () => menu.classList.remove('acik')));

// ---- Aktif bölümü menüde işaretle ----
const bolumler = [...document.querySelectorAll('section[id]')];
const baglantilar = new Map(
    [...document.querySelectorAll('.ana-menu a[href*="#"]')]
        .map(a => [a.getAttribute('href').split('#')[1], a])
);

if (bolumler.length && baglantilar.size) {
    const gozlemci = new IntersectionObserver(kayitlar => {
        kayitlar.forEach(k => {
            if (!k.isIntersecting) return;
            baglantilar.forEach(a => a.classList.remove('aktif'));
            baglantilar.get(k.target.id)?.classList.add('aktif');
        });
    }, { rootMargin: '-45% 0px -50% 0px' });
    bolumler.forEach(b => gozlemci.observe(b));
}

// ---- Kaydırınca beliren öğeler ----
const belirenler = document.querySelectorAll('.beliren');
if (belirenler.length) {
    const belirmeGozlemcisi = new IntersectionObserver((kayitlar, gozlemci) => {
        kayitlar.forEach((k, i) => {
            if (!k.isIntersecting) return;
            setTimeout(() => k.target.classList.add('gorunur'), i * 70);
            gozlemci.unobserve(k.target);
        });
    }, { threshold: 0.12 });
    belirenler.forEach(e => belirmeGozlemcisi.observe(e));
}

// ---- Silme onayı ----
document.querySelectorAll('form[data-onay]').forEach(f =>
    f.addEventListener('submit', e => {
        if (!confirm(f.dataset.onay)) e.preventDefault();
    }));
