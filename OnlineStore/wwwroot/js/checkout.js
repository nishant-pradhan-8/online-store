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

  const isCod = method === 'Cash on Delivery';
  const codNote = document.getElementById('checkout-cod-note');
  const walletNote = document.getElementById('checkout-wallet-note');

  if (codNote instanceof HTMLElement) codNote.hidden = !isCod;
  if (walletNote instanceof HTMLElement) walletNote.hidden = isCod;

  syncPaymentSelection();
};

const initCheckout = () => {
  const form = document.getElementById('checkout-form');
  if (!(form instanceof HTMLFormElement)) return;

  form.querySelectorAll('input[name="PaymentMethod"]').forEach((input) => {
    input.addEventListener('change', syncPaymentPanels);
  });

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
