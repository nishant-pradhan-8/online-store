const initTabs = () => {
  const tabs = document.querySelectorAll('.cart-tabs__tab');
  const panels = document.querySelectorAll('.cart-panel');

  tabs.forEach((tab) => {
    if (!(tab instanceof HTMLButtonElement)) return;

    tab.addEventListener('click', () => {
      const target = tab.dataset.tab;

      tabs.forEach((item) => {
        if (!(item instanceof HTMLButtonElement)) return;
        const isActive = item === tab;
        item.classList.toggle('is-active', isActive);
        item.setAttribute('aria-selected', String(isActive));
      });

      panels.forEach((panel) => {
        const isBag = target === 'bag' && panel.id === 'cart-panel-bag';
        panel.classList.toggle('is-active', isBag);
        panel.hidden = !isBag;
      });
    });
  });
};

const initQuantityControls = () => {
  document.querySelectorAll('.cart-item__update-form').forEach((form) => {
    if (!(form instanceof HTMLFormElement)) return;

    const input = form.querySelector('.cart-item__qty-input');
    if (!(input instanceof HTMLInputElement)) return;

    const submitQuantity = () => {
      const value = parseInt(input.value || '1', 10);
      input.value = String(Number.isNaN(value) ? 1 : Math.min(99, Math.max(1, value)));
      form.requestSubmit();
    };

    form.querySelectorAll('.cart-item__qty-btn').forEach((btn) => {
      if (!(btn instanceof HTMLButtonElement)) return;

      btn.addEventListener('click', () => {
        const current = parseInt(input.value || '1', 10);
        const action = btn.dataset.action;

        if (action === 'increase') {
          input.value = String(Math.min(99, current + 1));
        } else if (action === 'decrease') {
          input.value = String(Math.max(1, current - 1));
        }

        submitQuantity();
      });
    });

    input.addEventListener('change', submitQuantity);
  });
};

const initCheckout = () => {
  const terms = document.getElementById('cart-terms');
  const checkout = document.getElementById('cart-checkout');

  if (!(terms instanceof HTMLInputElement) || !(checkout instanceof HTMLAnchorElement)) return;

  const syncCheckoutState = () => {
    const enabled = terms.checked;
    checkout.classList.toggle('is-disabled', !enabled);
    checkout.setAttribute('aria-disabled', String(!enabled));
  };

  terms.addEventListener('change', syncCheckoutState);

  checkout.addEventListener('click', (event) => {
    if (!terms.checked) {
      event.preventDefault();
    }
  });

  syncCheckoutState();
};

const initCart = () => {
  initTabs();
  initQuantityControls();
  initCheckout();
};

initCart();
