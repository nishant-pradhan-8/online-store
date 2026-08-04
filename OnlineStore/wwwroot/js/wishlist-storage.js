export const WISHLIST_STORAGE_KEY = 'urban-attire-wishlist';

/** @returns {number[]} */
export const getWishlistIds = () => {
  try {
    const raw = window.localStorage.getItem(WISHLIST_STORAGE_KEY);
    if (!raw) return [];

    const parsed = JSON.parse(raw);
    if (!Array.isArray(parsed)) return [];

    return parsed
      .map((id) => Number(id))
      .filter((id) => Number.isInteger(id) && id > 0);
  } catch {
    return [];
  }
};

/** @param {number[]} ids */
export const saveWishlistIds = (ids) => {
  window.localStorage.setItem(WISHLIST_STORAGE_KEY, JSON.stringify(ids));
  window.dispatchEvent(new CustomEvent('wishlist:changed', { detail: { ids } }));
};

/** @param {number} productId */
export const removeWishlistId = (productId) => {
  saveWishlistIds(getWishlistIds().filter((id) => id !== productId));
};

/** @param {number} productId @returns {boolean} true when added */
export const toggleWishlistId = (productId) => {
  const ids = getWishlistIds();
  const index = ids.indexOf(productId);

  if (index === -1) {
    ids.push(productId);
    saveWishlistIds(ids);
    return true;
  }

  ids.splice(index, 1);
  saveWishlistIds(ids);
  return false;
};
