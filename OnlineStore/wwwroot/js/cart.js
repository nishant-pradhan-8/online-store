const formatCurrency = (value) => `$${Math.round(value)}`;

const getQuantity = (item) => {
  const qtyEl = item.querySelector('.cart-item__qty-value');
  return qtyEl ? parseInt(qtyEl.textContent ?? '1', 10) : 1;
};

const setQuantity = (item, quantity) => {
  const qtyEl = item.querySelector('.cart-item__qty-value');
  if (qtyEl) qtyEl.textContent = String(Math.max(1, quantity));
};

const updateSummary = () => {
  const items = document.querySelectorAll('.cart-item');
  const shippingEl = document.getElementById('cart-shipping');
  const subtotalEl = document.getElementById('cart-subtotal');
  const totalEl = document.getElementById('cart-total');

  let subtotal = 0;
  items.forEach((item) => {
    const unitPrice = parseFloat(item.dataset.unitPrice ?? '0');
    subtotal += unitPrice * getQuantity(item);
  });

  const shipping = shippingEl ? parseFloat(shippingEl.dataset.value ?? '0') : 0;
  const total = subtotal + shipping;

  if (subtotalEl) {
    subtotalEl.textContent = formatCurrency(subtotal);
    subtotalEl.dataset.value = String(subtotal);
  }

  if (totalEl) {
    totalEl.textContent = formatCurrency(total);
    totalEl.dataset.value = String(total);
  }
};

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
        const isFavourites = target === 'favourites' && panel.id === 'cart-panel-favourites';
        const isActive = isBag || isFavourites;
        panel.classList.toggle('is-active', isActive);
        panel.hidden = !isActive;
      });
    });
  });
};

const initQuantityControls = () => {
  document.querySelectorAll('.cart-item').forEach((item) => {
    item.querySelectorAll('.cart-item__qty-btn').forEach((btn) => {
      if (!(btn instanceof HTMLButtonElement)) return;

      btn.addEventListener('click', () => {
        const current = getQuantity(item);
        const action = btn.dataset.action;

        if (action === 'increase') {
          setQuantity(item, current + 1);
        } else if (action === 'decrease' && current > 1) {
          setQuantity(item, current - 1);
        }

        updateSummary();
      });
    });
  });
};

const initRemoveButtons = () => {
  document.querySelectorAll('.cart-item__remove').forEach((btn) => {
    if (!(btn instanceof HTMLButtonElement)) return;

    btn.addEventListener('click', () => {
      const item = btn.closest('.cart-item');
      item?.remove();
      updateSummary();

      const itemsContainer = document.getElementById('cart-items');
      if (itemsContainer && itemsContainer.children.length === 0) {
        itemsContainer.outerHTML = '<p class="cart-empty">Your shopping bag is empty.</p>';
      }
    });
  });
};

const initFavourites = () => {
  document.querySelectorAll('.cart-item__favourite').forEach((btn) => {
    if (!(btn instanceof HTMLButtonElement)) return;

    btn.addEventListener('click', () => {
      btn.classList.toggle('is-active');
    });
  });
};

const initRefreshButtons = () => {
  document.querySelectorAll('.cart-item__refresh').forEach((btn) => {
    if (!(btn instanceof HTMLButtonElement)) return;

    btn.addEventListener('click', () => {
      btn.classList.add('is-spinning');
      window.setTimeout(() => btn.classList.remove('is-spinning'), 600);
    });
  });
};

const initCheckout = () => {
  const terms = document.getElementById('cart-terms');
  const checkout = document.getElementById('cart-checkout');

  if (!(terms instanceof HTMLInputElement) || !(checkout instanceof HTMLButtonElement)) return;

  terms.addEventListener('change', () => {
    checkout.disabled = !terms.checked;
  });

  checkout.addEventListener('click', () => {
    if (!terms.checked) return;
    checkout.textContent = 'Processing…';
    window.setTimeout(() => {
      checkout.textContent = 'Continue';
    }, 800);
  });
};

const initCart = () => {
  initTabs();
  initQuantityControls();
  initRemoveButtons();
  initFavourites();
  initRefreshButtons();
  initCheckout();
  updateSummary();
};

initCart();
