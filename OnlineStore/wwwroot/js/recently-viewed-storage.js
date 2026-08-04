export const RECENTLY_VIEWED_STORAGE_KEY = 'urban-attire-recently-viewed';
export const RECENTLY_VIEWED_MAX = 8;

/** @returns {number[]} */
export const getRecentlyViewedIds = () => {
  try {
    const raw = window.localStorage.getItem(RECENTLY_VIEWED_STORAGE_KEY);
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
export const saveRecentlyViewedIds = (ids) => {
  window.localStorage.setItem(RECENTLY_VIEWED_STORAGE_KEY, JSON.stringify(ids));
};

/**
 * Records a product view (most recent first).
 * @param {number} productId
 * @returns {number[]}
 */
export const trackRecentlyViewed = (productId) => {
  if (!Number.isInteger(productId) || productId <= 0) {
    return getRecentlyViewedIds();
  }

  const ids = getRecentlyViewedIds().filter((id) => id !== productId);
  ids.unshift(productId);
  const trimmed = ids.slice(0, RECENTLY_VIEWED_MAX);
  saveRecentlyViewedIds(trimmed);
  return trimmed;
};
