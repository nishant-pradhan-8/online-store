import { getWishlistIds, removeWishlistId, saveWishlistIds } from './wishlist-storage.js';

const EMPTY_STATE_HTML = `
  <div class="wishlist-page__empty">
    <p>No favourites yet.</p>
    <a href="/Products" class="wishlist-page__cta">Browse products</a>
  </div>
`;

const bindRemoveButtons = (container) => {
  container.querySelectorAll('.wishlist-item__remove').forEach((button) => {
    if (!(button instanceof HTMLButtonElement)) return;

    button.addEventListener('click', () => {
      const productId = Number(button.dataset.productId);
      if (!Number.isInteger(productId) || productId <= 0) return;

      removeWishlistId(productId);
      button.closest('.wishlist-item')?.remove();

      if (!container.querySelector('.wishlist-item')) {
        container.innerHTML = EMPTY_STATE_HTML;
      }
    });
  });
};

const loadWishlistItems = async () => {
  const container = document.getElementById('wishlist-content');
  if (!(container instanceof HTMLElement)) return;

  const itemsUrl = container.dataset.itemsUrl;
  if (!itemsUrl) return;

  const ids = getWishlistIds();
  container.innerHTML = '<p class="wishlist-page__loading">Loading your favourites…</p>';

  try {
    const url = ids.length > 0 ? `${itemsUrl}?ids=${ids.join(',')}` : itemsUrl;
    const response = await fetch(url, {
      headers: { Accept: 'text/html' }
    });

    if (!response.ok) throw new Error('Failed to load favourites');

    container.innerHTML = await response.text();

    const returnedIds = [...container.querySelectorAll('.wishlist-item')]
      .map((item) => Number(item.dataset.productId))
      .filter((id) => Number.isInteger(id) && id > 0);

    if (ids.length > 0 && returnedIds.length !== ids.length) {
      saveWishlistIds(ids.filter((id) => returnedIds.includes(id)));
    }

    bindRemoveButtons(container);
  } catch {
    container.innerHTML = '<p class="wishlist-page__empty">Could not load favourites. Please try again.</p>';
  }
};

loadWishlistItems();
