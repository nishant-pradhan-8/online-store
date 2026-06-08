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

const initFilterTabs = () => {
  const tabList = document.querySelector('.filter-tabs');
  if (!(tabList instanceof HTMLElement)) return;

  tabList.addEventListener('click', (event) => {
    const tab = event.target instanceof Element ? event.target.closest('a') : null;
    if (!tab || !tabList.contains(tab)) return;

    event.preventDefault();
    tabList.querySelectorAll('a.active').forEach((activeTab) => activeTab.classList.remove('active'));
    tab.classList.add('active');
  });
};

const initHomePage = () => {
  initCarousel('.product-row--new', '.carousel-btn--new-prev', '.carousel-btn--new-next');
  initFilterTabs();
};

initHomePage();
