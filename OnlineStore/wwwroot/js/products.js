const initFilterAccordions = () => {
  const groups = document.querySelectorAll('.filter-group--accordion');

  groups.forEach((group) => {
    const trigger = group.querySelector('.filter-accordion__trigger');
    const panel = group.querySelector('.filter-accordion__panel');

    if (!(trigger instanceof HTMLButtonElement) || !(panel instanceof HTMLElement)) return;

    trigger.addEventListener('click', () => {
      const isOpen = group.classList.toggle('is-open');
      trigger.setAttribute('aria-expanded', String(isOpen));
      panel.hidden = !isOpen;
    });
  });
};

const initSizeFilters = () => {
  const buttons = document.querySelectorAll('.filter-size__btn');

  buttons.forEach((button) => {
    if (!(button instanceof HTMLButtonElement)) return;

    button.addEventListener('click', () => {
      button.classList.toggle('is-active');
    });
  });
};

const initColorFilters = () => {
  const buttons = document.querySelectorAll('.filter-colors__btn');

  buttons.forEach((button) => {
    if (!(button instanceof HTMLButtonElement)) return;

    button.addEventListener('click', () => {
      button.classList.toggle('is-active');
    });
  });
};

const initMobileFilters = () => {
  const layout = document.querySelector('.products-page__layout');
  const filters = document.querySelector('.products-filters');

  if (!(layout instanceof HTMLElement) || !(filters instanceof HTMLElement)) return;

  const toggle = document.createElement('button');
  toggle.type = 'button';
  toggle.className = 'products-filters-toggle';
  toggle.setAttribute('aria-expanded', 'false');
  toggle.setAttribute('aria-controls', 'products-filters');
  toggle.innerHTML = `
    <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true">
      <path d="M4 6h16M4 12h16M4 18h16" />
    </svg>
    Filters
  `;

  filters.id = 'products-filters';
  filters.classList.add('is-collapsed');
  layout.insertBefore(toggle, filters);

  toggle.addEventListener('click', () => {
    const isOpen = filters.classList.toggle('is-collapsed') === false;
    toggle.setAttribute('aria-expanded', String(isOpen));
  });
};

const initProductsPage = () => {
  initFilterAccordions();
  initSizeFilters();
  initColorFilters();
  initMobileFilters();
};

initProductsPage();
