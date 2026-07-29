import { getWishlistIds, toggleWishlistId } from './wishlist-storage.js';

/**
 * @typedef {{ url: string, alt: string, color: string }} GalleryImage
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

/**
 * @param {(color: string) => void} onColorChange
 */
const initColorSelection = (onColorChange) => {
  const colors = document.querySelectorAll('.product-detail__color');

  colors.forEach((color) => {
    if (!(color instanceof HTMLButtonElement)) return;

    color.setAttribute('aria-pressed', 'false');

    color.addEventListener('click', () => {
      const value = color.dataset.color ?? '';
      const wasActive = color.classList.contains('is-active');

      colors.forEach((item) => {
        item.classList.remove('is-active');
        item.setAttribute('aria-pressed', 'false');
      });

      if (wasActive) {
        syncHiddenInput('selected-color', '');
        onColorChange('');
        return;
      }

      color.classList.add('is-active');
      color.setAttribute('aria-pressed', 'true');
      syncHiddenInput('selected-color', value);
      onColorChange(value);
    });
  });

  syncHiddenInput('selected-color', '');
  onColorChange('');
};

const initGallery = () => {
  const images = readGalleryImages();
  if (images.length === 0) return (color) => {};

  return (color) => {
    const { images: galleryImages, activeIndex } = resolveGallerySelection(images, color);
    renderGallery(galleryImages, activeIndex);
  };
};

const syncHiddenInput = (id, value) => {
  const input = document.getElementById(id);
  if (input instanceof HTMLInputElement) {
    input.value = value;
  }
};

const initSizeSelection = () => {
  const sizes = document.querySelectorAll('.product-detail__size');

  sizes.forEach((size, index) => {
    if (!(size instanceof HTMLButtonElement)) return;

    if (index === 0) {
      size.classList.add('is-active');
      syncHiddenInput('selected-size', size.dataset.size ?? '');
    }

    size.addEventListener('click', () => {
      sizes.forEach((item) => item.classList.remove('is-active'));
      size.classList.add('is-active');
      syncHiddenInput('selected-size', size.dataset.size ?? '');
    });
  });
};

const initAddToCart = () => {
  const form = document.getElementById('product-add-form');
  if (!(form instanceof HTMLFormElement)) return;

  form.addEventListener('submit', (event) => {
    const color = document.getElementById('selected-color');
    const size = document.getElementById('selected-size');

    if (!(color instanceof HTMLInputElement) || !(size instanceof HTMLInputElement)
        || !color.value || !size.value) {
      event.preventDefault();
      window.alert('Please select a color and size.');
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

const initProductDetail = () => {
  const applyGalleryColor = initGallery();
  initColorSelection(applyGalleryColor);
  initSizeSelection();
  initAddToCart();
  initWishlist();
};

initProductDetail();
