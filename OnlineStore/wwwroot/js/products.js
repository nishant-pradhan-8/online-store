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

const initCategoryGroupAccordions = () => {
  const groups = document.querySelectorAll('.filter-category-group');

  groups.forEach((group) => {
    const trigger = group.querySelector('.filter-category-group__trigger');
    const panel = group.querySelector('.filter-category-group__panel');

    if (!(trigger instanceof HTMLButtonElement) || !(panel instanceof HTMLElement)) return;

    trigger.addEventListener('click', () => {
      const isOpen = group.classList.toggle('is-open');
      trigger.setAttribute('aria-expanded', String(isOpen));
      panel.hidden = !isOpen;
    });
  });
};

const syncToggleVisualState = (input) => {
  if (!(input instanceof HTMLInputElement)) return;

  const sizeLabel = input.closest('.filter-size__btn');
  if (sizeLabel instanceof HTMLElement) {
    sizeLabel.classList.toggle('is-active', input.checked);
    return;
  }

  const colorLabel = input.closest('.filter-colors__label');
  if (colorLabel instanceof HTMLElement) {
    colorLabel.classList.toggle('is-active', input.checked);
  }
};

const initFilterForm = () => {
  const form = document.getElementById('products-filter-form');
  if (!(form instanceof HTMLFormElement)) return;

  let searchTimer = null;

  const submitFilters = () => {
    const params = new URLSearchParams();

    document.querySelectorAll('.filter-input').forEach((input) => {
      if (!(input instanceof HTMLInputElement) || !input.name) return;

      if (input.type === 'checkbox') {
        if (input.checked) params.append(input.name, input.value);
        return;
      }

      const value = input.value.trim();
      if (value) params.append(input.name, value);
    });

    const query = params.toString();
    window.location.assign(query ? `${form.action}?${query}` : form.action);
  };

  form.addEventListener('submit', (event) => {
    event.preventDefault();
    submitFilters();
  });

  document.querySelectorAll('.filter-input').forEach((input) => {
    if (!(input instanceof HTMLInputElement)) return;

    if (input.type === 'search') {
      input.addEventListener('input', () => {
        window.clearTimeout(searchTimer);
        searchTimer = window.setTimeout(submitFilters, 400);
      });

      input.addEventListener('keydown', (event) => {
        if (event.key === 'Enter') {
          event.preventDefault();
          window.clearTimeout(searchTimer);
          submitFilters();
        }
      });
      return;
    }

    input.addEventListener('change', () => {
      syncToggleVisualState(input);
      submitFilters();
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
  initCategoryGroupAccordions();
  initFilterForm();
  initMobileFilters();
};

initProductsPage();
