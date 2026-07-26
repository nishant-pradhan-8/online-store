(function () {
  const sidebar = document.getElementById('admin-sidebar');
  const overlay = document.getElementById('admin-overlay');
  const menuBtn = document.getElementById('admin-menu-btn');

  if (sidebar && overlay && menuBtn) {
    function openSidebar() {
      sidebar.classList.add('is-open');
      overlay.classList.add('is-visible');
      menuBtn.setAttribute('aria-expanded', 'true');
    }

    function closeSidebar() {
      sidebar.classList.remove('is-open');
      overlay.classList.remove('is-visible');
      menuBtn.setAttribute('aria-expanded', 'false');
    }

    menuBtn.addEventListener('click', function () {
      if (sidebar.classList.contains('is-open')) {
        closeSidebar();
      } else {
        openSidebar();
      }
    });

    overlay.addEventListener('click', closeSidebar);

    window.addEventListener('resize', function () {
      if (window.innerWidth >= 992) {
        closeSidebar();
      }
    });
  }

  initImagePreviews();
})();

function initImagePreviews() {
  const input = document.getElementById('product-new-images');
  if (!(input instanceof HTMLInputElement)) return;

  const previewId = input.dataset.previewTarget;
  const grid = previewId ? document.getElementById(previewId) : null;
  if (!(grid instanceof HTMLElement)) return;

  /** @type {{ file: File, url: string }[]} */
  let selected = [];

  const syncInputFiles = () => {
    const transfer = new DataTransfer();
    selected.forEach(({ file }) => transfer.items.add(file));
    input.files = transfer.files;
  };

  const updateGridVisibility = () => {
    grid.hidden = grid.querySelector('.admin-image-card') === null;
  };

  const clearPreviews = () => {
    selected.forEach(({ url }) => URL.revokeObjectURL(url));
    selected = [];
    grid.querySelectorAll('.admin-image-card--preview').forEach((card) => card.remove());
    updateGridVisibility();
  };

  const removePreviewAt = (index) => {
    const item = selected[index];
    if (!item) return;

    URL.revokeObjectURL(item.url);
    selected.splice(index, 1);
    syncInputFiles();
    renderPreviews();
  };

  const renderPreviews = () => {
    grid.querySelectorAll('.admin-image-card--preview').forEach((card) => card.remove());

    selected.forEach(({ file, url }, index) => {
      const card = document.createElement('div');
      card.className = 'admin-image-card admin-image-card--preview';

      const media = document.createElement('div');
      media.className = 'admin-image-card__media';

      const img = document.createElement('img');
      img.src = url;
      img.alt = `Selected image ${index + 1}: ${file.name}`;
      img.width = 120;
      img.height = 150;

      const badge = document.createElement('span');
      badge.className = 'admin-image-card__badge';
      badge.textContent = 'New';

      const removeBtn = document.createElement('button');
      removeBtn.type = 'button';
      removeBtn.className = 'admin-image-card__dismiss';
      removeBtn.setAttribute('aria-label', `Remove ${file.name}`);
      removeBtn.textContent = '×';
      removeBtn.addEventListener('click', () => removePreviewAt(index));

      const name = document.createElement('span');
      name.className = 'admin-image-card__name';
      name.textContent = file.name;
      name.title = file.name;

      media.append(img, badge, removeBtn);
      card.append(media, name);
      grid.append(card);
    });

    updateGridVisibility();
  };

  input.addEventListener('change', () => {
    clearPreviews();

    const files = Array.from(input.files ?? []).filter((file) => file.type.startsWith('image/'));
    if (files.length === 0) {
      syncInputFiles();
      return;
    }

    selected = files.map((file) => ({
      file,
      url: URL.createObjectURL(file)
    }));

    syncInputFiles();
    renderPreviews();
  });
}
