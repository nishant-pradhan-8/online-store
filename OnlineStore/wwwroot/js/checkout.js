const CARD_METHODS = new Set(['Credit Card', 'Debit Card']);

const setHidden = (el, hidden) => {
  if (!(el instanceof HTMLElement)) return;
  el.hidden = hidden;
};

const syncPaymentSelection = () => {
  document.querySelectorAll('.checkout-payment-logo').forEach((label) => {
    if (!(label instanceof HTMLLabelElement)) return;
    const input = label.querySelector('input[type="radio"]');
    label.classList.toggle(
      'is-selected',
      input instanceof HTMLInputElement && input.checked
    );
  });
};

const syncPaymentPanels = () => {
  const selected = document.querySelector(
    'input[name="PaymentMethod"]:checked'
  );
  const method =
    selected instanceof HTMLInputElement ? selected.value : '';

  const isCard = CARD_METHODS.has(method);
  setHidden(document.getElementById('checkout-card-fields'), !isCard);
  setHidden(
    document.getElementById('checkout-paypal-note'),
    method !== 'PayPal'
  );
  setHidden(
    document.getElementById('checkout-cod-note'),
    method !== 'Cash on Delivery'
  );

  syncPaymentSelection();
};

const formatCardNumber = (value) => {
  const digits = value.replace(/\D/g, '').slice(0, 19);
  return digits.replace(/(\d{4})(?=\d)/g, '$1 ').trim();
};

const formatExpiry = (value) => {
  const digits = value.replace(/\D/g, '').slice(0, 4);
  if (digits.length <= 2) return digits;
  return `${digits.slice(0, 2)}/${digits.slice(2)}`;
};

const initCardFormatting = () => {
  const number = document.querySelector('[data-card-number]');
  if (number instanceof HTMLInputElement) {
    number.addEventListener('input', () => {
      const start = number.selectionStart;
      const before = number.value;
      number.value = formatCardNumber(number.value);
      if (typeof start === 'number') {
        const delta = number.value.length - before.length;
        number.setSelectionRange(start + delta, start + delta);
      }
    });
  }

  const expiry = document.querySelector('[data-card-expiry]');
  if (expiry instanceof HTMLInputElement) {
    expiry.addEventListener('input', () => {
      expiry.value = formatExpiry(expiry.value);
    });
  }

  const cvc = document.querySelector('[data-card-cvc]');
  if (cvc instanceof HTMLInputElement) {
    cvc.addEventListener('input', () => {
      cvc.value = cvc.value.replace(/\D/g, '').slice(0, 4);
    });
  }
};

const initCheckout = () => {
  const form = document.getElementById('checkout-form');
  if (!(form instanceof HTMLFormElement)) return;

  form.querySelectorAll('input[name="PaymentMethod"]').forEach((input) => {
    input.addEventListener('change', syncPaymentPanels);
  });

  initCardFormatting();
  syncPaymentPanels();
  scrollToFirstError();
};

const scrollToFirstError = () => {
  const firstError = document.querySelector(
    '.field-validation-error:not(:empty), .checkout-input.input-validation-error, .checkout-validation-summary.validation-summary-errors'
  );
  if (!(firstError instanceof HTMLElement)) return;
  if (firstError.classList.contains('validation-summary-valid')) return;

  firstError.scrollIntoView({ behavior: 'smooth', block: 'center' });
};

initCheckout();
