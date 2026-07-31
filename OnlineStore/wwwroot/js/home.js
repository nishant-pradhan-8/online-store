import { getWishlistIds } from './wishlist-storage.js';

const DEFAULT_SCROLL_STEP = 300;
const GAP_FALLBACK_PX = 16;

/** @param {HTMLElement} row */
const getScrollStep = (row) => {
  const card = row.querySelector('.product-card');
  if (!card) return DEFAULT_SCROLL_STEP;

  const gap = Number.parseInt(getComputedStyle(row).gap, 10) || GAP_FALLBACK_PX;
  return card.offsetWidth + gap;
};

/** @param {HTMLElement} row @param {'prev' | 'next'} direction */
const scrollRow = (row, direction) => {
  const step = getScrollStep(row);
  row.scrollBy({ left: direction === 'prev' ? -step : step, behavior: 'smooth' });
};

/** @param {string} rowSelector @param {string} prevSelector @param {string} nextSelector */
const initCarousel = (rowSelector, prevSelector, nextSelector) => {
  const row = document.querySelector(rowSelector);
  if (!(row instanceof HTMLElement)) return;

  const prev = document.querySelector(prevSelector);
  const next = document.querySelector(nextSelector);

  prev?.addEventListener('click', () => scrollRow(row, 'prev'));
  next?.addEventListener('click', () => scrollRow(row, 'next'));
};

const initHeroBanner = () => {
  const banner = document.querySelector('.hero-banner');
  if (!(banner instanceof HTMLElement)) return;

  const slides = [...banner.querySelectorAll('.hero-banner__slide')];
  const prev = banner.querySelector('.hero-banner__nav--prev');
  const next = banner.querySelector('.hero-banner__nav--next');

  if (slides.length === 0) return;

  let currentIndex = slides.findIndex((slide) => slide.classList.contains('hero-banner__slide--active'));
  if (currentIndex < 0) currentIndex = 0;

  const AUTO_SLIDE_MS = 5000;
  let autoSlideTimer = null;

  const showSlide = (index) => {
    currentIndex = (index + slides.length) % slides.length;

    slides.forEach((slide, i) => {
      slide.classList.toggle('hero-banner__slide--active', i === currentIndex);
    });
  };

  const startAutoSlide = () => {
    if (slides.length <= 1) return;

    stopAutoSlide();
    autoSlideTimer = window.setInterval(() => {
      showSlide(currentIndex + 1);
    }, AUTO_SLIDE_MS);
  };

  const stopAutoSlide = () => {
    if (autoSlideTimer !== null) {
      window.clearInterval(autoSlideTimer);
      autoSlideTimer = null;
    }
  };

  const goToPrev = () => {
    showSlide(currentIndex - 1);
    startAutoSlide();
  };

  const goToNext = () => {
    showSlide(currentIndex + 1);
    startAutoSlide();
  };

  prev?.addEventListener('click', goToPrev);
  next?.addEventListener('click', goToNext);

  startAutoSlide();
};

const initMobileNav = () => {
  const menuBtn = document.querySelector('.menu-btn');
  const nav = document.querySelector('.main-nav');

  if (!(menuBtn instanceof HTMLButtonElement) || !(nav instanceof HTMLElement)) return;

  menuBtn.addEventListener('click', () => {
    const isOpen = nav.classList.toggle('is-open');
    menuBtn.setAttribute('aria-expanded', String(isOpen));
  });
};

const updateWishlistBadge = () => {
  const badge = document.getElementById('wishlist-badge');
  if (!(badge instanceof HTMLElement)) return;

  const count = getWishlistIds().length;
  badge.textContent = String(count);
  badge.hidden = count === 0;
};

const initWishlistBadge = () => {
  updateWishlistBadge();
  window.addEventListener('wishlist:changed', updateWishlistBadge);
  window.addEventListener('storage', (event) => {
    if (event.key === 'xivqr-wishlist') updateWishlistBadge();
  });
};

const initAccountMenu = () => {
  const menu = document.querySelector('.account-menu');
  if (!(menu instanceof HTMLElement)) return;

  const toggle = menu.querySelector('.account-menu__toggle');
  const dropdown = menu.querySelector('.account-menu__dropdown');
  if (!(toggle instanceof HTMLButtonElement) || !(dropdown instanceof HTMLElement)) return;

  const setOpen = (isOpen) => {
    dropdown.hidden = !isOpen;
    toggle.setAttribute('aria-expanded', String(isOpen));
  };

  toggle.addEventListener('click', (event) => {
    event.stopPropagation();
    setOpen(dropdown.hidden);
  });

  document.addEventListener('click', (event) => {
    if (!(event.target instanceof Node) || menu.contains(event.target)) return;
    setOpen(false);
  });

  document.addEventListener('keydown', (event) => {
    if (event.key === 'Escape') setOpen(false);
  });
};

const initHomePage = () => {
  initCarousel('.product-row--new', '.carousel-btn--new-prev', '.carousel-btn--new-next');
  initHeroBanner();
  initMobileNav();
  initAccountMenu();
  initWishlistBadge();
};

initHomePage();
