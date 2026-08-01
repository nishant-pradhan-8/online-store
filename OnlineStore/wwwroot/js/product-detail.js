import { getWishlistIds, toggleWishlistId } from './wishlist-storage.js';
import { getRecentlyViewedIds, trackRecentlyViewed } from './recently-viewed-storage.js';

/**
 * @typedef {{ url: string, alt: string, color: string }} GalleryImage
 * @typedef {{ size: string, color: string, stock: number }} VariantAvailability
 */

/**
 * @returns {GalleryImage[]}
 */
const readGalleryImages = () => {
  const dataEl = document.getElementById('product-gallery-data');
  if (dataEl instanceof HTMLScriptElement && dataEl.textContent?.trim()) {
    try {
      const parsed = JSON.parse(dataEl.textContent);
      if (Array.isArray(parsed)) {
        return normalizeGalleryImages(parsed);
      }
    } catch {
      // Fall through to data-attribute backup.
    }
  }

  const gallery = document.getElementById('product-gallery');
  const raw = gallery instanceof HTMLElement ? gallery.dataset.images : null;
  if (!raw) return [];

  try {
    const parsed = JSON.parse(raw);
    return Array.isArray(parsed) ? normalizeGalleryImages(parsed) : [];
  } catch {
    return [];
  }
};

/**
 * @returns {VariantAvailability[]}
 */
const readVariantAvailability = () => {
  const dataEl = document.getElementById('product-variants-data');
  if (!(dataEl instanceof HTMLScriptElement) || !dataEl.textContent?.trim()) {
    return [];
  }

  try {
    const parsed = JSON.parse(dataEl.textContent);
    if (!Array.isArray(parsed)) return [];

    return parsed
      .filter((item) => item && typeof item === 'object')
      .map((item) => {
        const variant = /** @type {{ size?: unknown, color?: unknown, stock?: unknown }} */ (item);
        return {
          size: typeof variant.size === 'string' ? variant.size.trim() : '',
          color: typeof variant.color === 'string' ? variant.color.trim() : '',
          stock: typeof variant.stock === 'number' ? variant.stock : Number(variant.stock) || 0
        };
      })
      .filter((variant) => variant.size && variant.color);
  } catch {
    return [];
  }
};

/**
 * @param {unknown[]} parsed
 * @returns {GalleryImage[]}
 */
const normalizeGalleryImages = (parsed) =>
  parsed
    .filter((item) => item && typeof item === 'object' && typeof /** @type {{ url?: unknown }} */ (item).url === 'string')
    .map((item) => {
      const image = /** @type {{ url: string, alt?: unknown, color?: unknown }} */ (item);
      return {
        url: image.url,
        alt: typeof image.alt === 'string' ? image.alt : '',
        color: typeof image.color === 'string' ? image.color.trim() : ''
      };
    });

/**
 * Keep gallery order fixed. Selecting a color only focuses the matching photo
 * as the main/active image (first match); all thumbs stay in place.
 * @param {GalleryImage[]} images
 * @param {string} color
 * @returns {{ images: GalleryImage[], activeIndex: number }}
 */
const resolveGallerySelection = (images, color) => {
  if (images.length === 0) {
    return { images, activeIndex: 0 };
  }

  const selected = color.trim().toLowerCase();
  if (!selected) {
    return { images, activeIndex: 0 };
  }

  const activeIndex = images.findIndex(
    (image) => image.color && image.color.toLowerCase() === selected
  );

  return {
    images,
    activeIndex: activeIndex >= 0 ? activeIndex : 0
  };
};

/**
 * @param {GalleryImage[]} visible
 * @param {number} activeIndex
 */
const renderGallery = (visible, activeIndex = 0) => {
  const mainImage = document.getElementById('product-main-image');
  const thumbs = document.getElementById('product-thumbs');
  if (!(mainImage instanceof HTMLImageElement) || !(thumbs instanceof HTMLElement)) return;
  if (visible.length === 0) return;

  const safeIndex = Math.min(Math.max(activeIndex, 0), visible.length - 1);
  const active = visible[safeIndex];
  mainImage.src = active.url;
  mainImage.alt = active.alt;

  thumbs.replaceChildren();
  thumbs.hidden = visible.length <= 1;

  visible.forEach((image, index) => {
    const isActive = index === safeIndex;
    const thumb = document.createElement('button');
    thumb.type = 'button';
    thumb.className = `product-detail__thumb${isActive ? ' is-active' : ''}`;
    thumb.setAttribute('role', 'tab');
    thumb.setAttribute('aria-selected', String(isActive));
    thumb.setAttribute('aria-label', image.alt || `Product image ${index + 1}`);
    thumb.dataset.imageUrl = image.url;
    thumb.dataset.imageAlt = image.alt;
    thumb.dataset.color = image.color;

    const img = document.createElement('img');
    img.src = image.url;
    img.alt = '';
    img.loading = 'lazy';

    thumb.append(img);
    thumb.addEventListener('click', () => {
      mainImage.src = image.url;
      if (image.alt) mainImage.alt = image.alt;

      thumbs.querySelectorAll('.product-detail__thumb').forEach((item) => {
        if (!(item instanceof HTMLButtonElement)) return;
        const selected = item === thumb;
        item.classList.toggle('is-active', selected);
        item.setAttribute('aria-selected', String(selected));
      });
    });

    thumbs.append(thumb);
  });
};

const syncHiddenInput = (id, value) => {
  const input = document.getElementById(id);
  if (input instanceof HTMLInputElement) {
    input.value = value;
  }
};

/**
 * @param {VariantAvailability[]} variants
 * @param {string} color
 * @param {string} size
 */
const isVariantAvailable = (variants, color, size) => {
  const colorKey = color.trim().toLowerCase();
  const sizeKey = size.trim().toLowerCase();
  if (!colorKey || !sizeKey) return false;

  return variants.some(
    (variant) =>
      variant.stock > 0 &&
      variant.color.toLowerCase() === colorKey &&
      variant.size.toLowerCase() === sizeKey
  );
};

/**
 * @param {VariantAvailability[]} variants
 * @param {string} color
 */
const sizesForColor = (variants, color) => {
  const colorKey = color.trim().toLowerCase();
  if (!colorKey) {
    return new Set(
      variants.filter((variant) => variant.stock > 0).map((variant) => variant.size.toLowerCase())
    );
  }

  return new Set(
    variants
      .filter((variant) => variant.stock > 0 && variant.color.toLowerCase() === colorKey)
      .map((variant) => variant.size.toLowerCase())
  );
};

/**
 * @param {VariantAvailability[]} variants
 * @param {string} size
 */
const colorsForSize = (variants, size) => {
  const sizeKey = size.trim().toLowerCase();
  if (!sizeKey) {
    return new Set(
      variants.filter((variant) => variant.stock > 0).map((variant) => variant.color.toLowerCase())
    );
  }

  return new Set(
    variants
      .filter((variant) => variant.stock > 0 && variant.size.toLowerCase() === sizeKey)
      .map((variant) => variant.color.toLowerCase())
  );
};

/**
 * @param {HTMLButtonElement} button
 * @param {boolean} unavailable
 */
const setOptionUnavailable = (button, unavailable) => {
  button.classList.toggle('is-unavailable', unavailable);
  button.disabled = unavailable;
  button.setAttribute('aria-disabled', String(unavailable));
  if (unavailable) {
    button.classList.remove('is-active');
    button.setAttribute('aria-pressed', 'false');
  }
};

/**
 * @param {VariantAvailability[]} variants
 * @param {(color: string) => void} onColorChange
 */
const initOptionSelection = (variants, onColorChange) => {
  const colorButtons = Array.from(document.querySelectorAll('.product-detail__color'))
    .filter((el) => el instanceof HTMLButtonElement);
  const sizeButtons = Array.from(document.querySelectorAll('.product-detail__size'))
    .filter((el) => el instanceof HTMLButtonElement);

  /** @type {string} */
  let selectedColor = '';
  /** @type {string} */
  let selectedSize = '';

  const getSelectedColor = () => selectedColor;
  const getSelectedSize = () => selectedSize;

  const syncConstraints = () => {
    const availableSizes = sizesForColor(variants, selectedColor);
    const availableColors = colorsForSize(variants, selectedSize);

    sizeButtons.forEach((button) => {
      const size = button.dataset.size ?? '';
      const unavailable = size !== '' && !availableSizes.has(size.toLowerCase());
      setOptionUnavailable(button, unavailable);
    });

    colorButtons.forEach((button) => {
      const color = button.dataset.color ?? '';
      const unavailable = color !== '' && !availableColors.has(color.toLowerCase());
      setOptionUnavailable(button, unavailable);
    });

    if (selectedSize && !availableSizes.has(selectedSize.toLowerCase())) {
      selectedSize = '';
      syncHiddenInput('selected-size', '');
      sizeButtons.forEach((button) => {
        button.classList.remove('is-active');
        button.setAttribute('aria-pressed', 'false');
      });
    }

    if (selectedColor && !availableColors.has(selectedColor.toLowerCase())) {
      selectedColor = '';
      syncHiddenInput('selected-color', '');
      colorButtons.forEach((button) => {
        button.classList.remove('is-active');
        button.setAttribute('aria-pressed', 'false');
      });
      onColorChange('');
    }

    // Re-apply after clearing invalid selection so the other axis updates.
    const sizesAfter = sizesForColor(variants, selectedColor);
    const colorsAfter = colorsForSize(variants, selectedSize);

    sizeButtons.forEach((button) => {
      const size = button.dataset.size ?? '';
      setOptionUnavailable(button, size !== '' && !sizesAfter.has(size.toLowerCase()));
      if (selectedSize && size.toLowerCase() === selectedSize.toLowerCase()) {
        button.classList.add('is-active');
        button.setAttribute('aria-pressed', 'true');
      }
    });

    colorButtons.forEach((button) => {
      const color = button.dataset.color ?? '';
      setOptionUnavailable(button, color !== '' && !colorsAfter.has(color.toLowerCase()));
      if (selectedColor && color.toLowerCase() === selectedColor.toLowerCase()) {
        button.classList.add('is-active');
        button.setAttribute('aria-pressed', 'true');
      }
    });
  };

  colorButtons.forEach((color) => {
    color.setAttribute('aria-pressed', 'false');

    color.addEventListener('click', () => {
      if (color.disabled) return;

      const value = color.dataset.color ?? '';
      const wasActive = color.classList.contains('is-active');

      colorButtons.forEach((item) => {
        item.classList.remove('is-active');
        item.setAttribute('aria-pressed', 'false');
      });

      if (wasActive) {
        selectedColor = '';
        syncHiddenInput('selected-color', '');
        onColorChange('');
        syncConstraints();
        return;
      }

      selectedColor = value;
      color.classList.add('is-active');
      color.setAttribute('aria-pressed', 'true');
      syncHiddenInput('selected-color', value);
      onColorChange(value);
      syncConstraints();
    });
  });

  sizeButtons.forEach((size) => {
    size.setAttribute('aria-pressed', 'false');

    size.addEventListener('click', () => {
      if (size.disabled) return;

      const value = size.dataset.size ?? '';
      const wasActive = size.classList.contains('is-active');

      sizeButtons.forEach((item) => {
        item.classList.remove('is-active');
        item.setAttribute('aria-pressed', 'false');
      });

      if (wasActive) {
        selectedSize = '';
        syncHiddenInput('selected-size', '');
        syncConstraints();
        return;
      }

      selectedSize = value;
      size.classList.add('is-active');
      size.setAttribute('aria-pressed', 'true');
      syncHiddenInput('selected-size', value);
      syncConstraints();
    });
  });

  // Prefer first in-stock size as a starting point when possible.
  const firstAvailableSize = sizeButtons.find((button) => {
    const size = button.dataset.size ?? '';
    return sizesForColor(variants, '').has(size.toLowerCase());
  });

  if (firstAvailableSize) {
    selectedSize = firstAvailableSize.dataset.size ?? '';
    firstAvailableSize.classList.add('is-active');
    firstAvailableSize.setAttribute('aria-pressed', 'true');
    syncHiddenInput('selected-size', selectedSize);
  } else {
    syncHiddenInput('selected-size', '');
  }

  syncHiddenInput('selected-color', '');
  onColorChange('');
  syncConstraints();

  return { getSelectedColor, getSelectedSize, isCombinationAvailable: () =>
    isVariantAvailable(variants, selectedColor, selectedSize) };
};

const initGallery = () => {
  const images = readGalleryImages();
  if (images.length === 0) return (color) => {};

  return (color) => {
    const { images: galleryImages, activeIndex } = resolveGallerySelection(images, color);
    renderGallery(galleryImages, activeIndex);
  };
};

/**
 * @param {() => boolean} isCombinationAvailable
 */
const initAddToCart = (isCombinationAvailable) => {
  const form = document.getElementById('product-add-form');
  if (!(form instanceof HTMLFormElement)) return;

  form.addEventListener('submit', (event) => {
    const color = document.getElementById('selected-color');
    const size = document.getElementById('selected-size');

    if (!(color instanceof HTMLInputElement) || !(size instanceof HTMLInputElement)
        || !color.value || !size.value) {
      event.preventDefault();
      window.alert('Please select a color and size.');
      return;
    }

    if (!isCombinationAvailable()) {
      event.preventDefault();
      window.alert('That size and color combination is not available.');
    }
  });
};

/**
 * @param {HTMLButtonElement} button
 * @param {boolean} isActive
 * @param {string} productName
 */
const setWishlistButtonState = (button, isActive, productName) => {
  button.classList.toggle('is-active', isActive);
  button.setAttribute('aria-pressed', String(isActive));
  button.setAttribute(
    'aria-label',
    isActive ? `Remove ${productName} from wishlist` : `Add ${productName} to wishlist`
  );
};

const initWishlist = () => {
  const wishlist = document.querySelector('.product-detail__wishlist');
  if (!(wishlist instanceof HTMLButtonElement)) return;

  const productId = Number(wishlist.dataset.productId);
  if (!Number.isInteger(productId) || productId <= 0) return;

  const productName = wishlist.dataset.productName || 'product';

  setWishlistButtonState(wishlist, getWishlistIds().includes(productId), productName);

  wishlist.addEventListener('click', () => {
    const isActive = toggleWishlistId(productId);
    setWishlistButtonState(wishlist, isActive, productName);
  });
};

const initRecentlyViewed = async () => {
  const section = document.getElementById('recently-viewed');
  if (!(section instanceof HTMLElement)) return;

  const productId = Number(section.dataset.productId);
  if (!Number.isInteger(productId) || productId <= 0) return;

  trackRecentlyViewed(productId);

  const otherIds = getRecentlyViewedIds().filter((id) => id !== productId);
  if (otherIds.length === 0) {
    section.hidden = true;
    return;
  }

  const itemsUrl = section.dataset.itemsUrl;
  const content = section.querySelector('.product-reco__content');
  if (!itemsUrl || !(content instanceof HTMLElement)) return;

  section.hidden = false;

  try {
    const url = `${itemsUrl}?ids=${otherIds.join(',')}&excludeId=${productId}`;
    const response = await fetch(url, {
      headers: { Accept: 'text/html' }
    });

    if (!response.ok) throw new Error('Failed to load recently viewed');

    const html = await response.text();
    content.innerHTML = html;

    if (!content.querySelector('.product-card')) {
      section.hidden = true;
    }
  } catch {
    section.hidden = true;
  }
};

const initProductDetail = () => {
  const variants = readVariantAvailability();
  const applyGalleryColor = initGallery();
  const options = initOptionSelection(variants, applyGalleryColor);
  initAddToCart(options.isCombinationAvailable);
  initWishlist();
  void initRecentlyViewed();
};

initProductDetail();
