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

const syncHiddenInput = (id, value) => {
  const input = document.getElementById(id);
  if (input instanceof HTMLInputElement) {
    input.value = value;
  }
};

const initColorSelection = () => {
  const colors = document.querySelectorAll('.product-detail__color');

  colors.forEach((color, index) => {
    if (!(color instanceof HTMLButtonElement)) return;

    if (index === 0) {
      color.classList.add('is-active');
      syncHiddenInput('selected-color', color.dataset.color ?? '');
    }

    color.addEventListener('click', () => {
      colors.forEach((item) => item.classList.remove('is-active'));
      color.classList.add('is-active');
      syncHiddenInput('selected-color', color.dataset.color ?? '');
    });
  });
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
  initAddToCart();
  initWishlist();
};

initProductDetail();
