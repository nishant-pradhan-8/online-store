const initGallery = () => {
  const mainImage = document.getElementById('product-main-image');
  const thumbs = document.querySelectorAll('.product-detail__thumb');

  if (!(mainImage instanceof HTMLImageElement) || thumbs.length === 0) return;

  thumbs.forEach((thumb) => {
    if (!(thumb instanceof HTMLButtonElement)) return;

    thumb.addEventListener('click', () => {
      const imageUrl = thumb.dataset.imageUrl;
      const imageAlt = thumb.dataset.imageAlt;

      if (!imageUrl) return;

      mainImage.src = imageUrl;
      if (imageAlt) mainImage.alt = imageAlt;

      thumbs.forEach((item) => {
        if (!(item instanceof HTMLButtonElement)) return;
        const isActive = item === thumb;
        item.classList.toggle('is-active', isActive);
        item.setAttribute('aria-selected', String(isActive));
      });
    });
  });
};

const initColorSelection = () => {
  const colors = document.querySelectorAll('.product-detail__color');

  colors.forEach((color) => {
    if (!(color instanceof HTMLButtonElement)) return;

    color.addEventListener('click', () => {
      colors.forEach((item) => item.classList.remove('is-active'));
      color.classList.add('is-active');
    });
  });
};

const initSizeSelection = () => {
  const sizes = document.querySelectorAll('.product-detail__size');

  sizes.forEach((size) => {
    if (!(size instanceof HTMLButtonElement)) return;

    size.addEventListener('click', () => {
      sizes.forEach((item) => item.classList.remove('is-active'));
      size.classList.add('is-active');
    });
  });
};

const initWishlist = () => {
  const wishlist = document.querySelector('.product-detail__wishlist');
  if (!(wishlist instanceof HTMLButtonElement)) return;

  wishlist.addEventListener('click', () => {
    wishlist.classList.toggle('is-active');
    const isActive = wishlist.classList.contains('is-active');
    wishlist.setAttribute('aria-label', isActive ? 'Remove from wishlist' : 'Add to wishlist');
  });
};

const initProductDetail = () => {
  initGallery();
  initColorSelection();
  initSizeSelection();
  initWishlist();
};

initProductDetail();
