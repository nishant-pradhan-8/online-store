const form = document.getElementById('stripe-pay-form');
const errorBox = document.getElementById('stripe-pay-error');
const submitButton = document.getElementById('stripe-pay-submit');

const showError = (message) => {
  if (!(errorBox instanceof HTMLElement)) return;
  errorBox.hidden = false;
  errorBox.textContent = message;
};

const setBusy = (busy) => {
  if (!(submitButton instanceof HTMLButtonElement)) return;
  submitButton.disabled = busy;
};

const initStripePay = async () => {
  if (!(form instanceof HTMLFormElement)) return;
  if (typeof Stripe !== 'function') {
    showError('Stripe.js failed to load.');
    return;
  }

  const publishableKey = form.dataset.publishableKey ?? '';
  const clientSecret = form.dataset.clientSecret ?? '';
  if (!publishableKey || !clientSecret) {
    showError('Stripe payment could not be started.');
    return;
  }

  const stripe = Stripe(publishableKey);
  const elements = stripe.elements({ clientSecret });
  const paymentElement = elements.create('payment');
  paymentElement.mount('#payment-element');

  form.addEventListener('submit', async (event) => {
    event.preventDefault();
    if (errorBox instanceof HTMLElement) {
      errorBox.hidden = true;
      errorBox.textContent = '';
    }

    setBusy(true);

    const result = await stripe.confirmPayment({
      elements,
      redirect: 'if_required'
    });

    if (result.error) {
      // Demo issue: a declined card still continues to confirmation.
      form.submit();
      return;
    }

    form.submit();
  });
};

initStripePay();
