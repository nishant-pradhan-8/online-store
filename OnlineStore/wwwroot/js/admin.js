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
  initVariantEditor();
})();

function initVariantEditor() {
  const body = document.getElementById('product-variant-body');
  const addBtn = document.getElementById('product-variant-add');
  if (!(body instanceof HTMLElement) || !(addBtn instanceof HTMLButtonElement)) return;

  const sizes = (body.dataset.sizes || '').split(',').filter(Boolean);
  const colors = (body.dataset.colors || '').split(',').filter(Boolean);
  let nextIndex = Number(body.dataset.nextIndex || body.querySelectorAll('tr').length);
  if (!Number.isFinite(nextIndex) || nextIndex < 0) nextIndex = 0;

  const buildOptions = (values, selected) =>
    values
      .map((value) => {
        const isSelected = value === selected ? ' selected' : '';
        return `<option value="${value}"${isSelected}>${value}</option>`;
      })
      .join('');

  addBtn.addEventListener('click', () => {
    const index = nextIndex++;
    const row = document.createElement('tr');
    row.className = 'admin-variant-row';
    row.innerHTML = `
      <td>
        <input type="hidden" name="Variants[${index}].VariantId" value="0" />
        <select name="Variants[${index}].Size" class="form-select form-select-sm">
          ${buildOptions(sizes, sizes[0] || '')}
        </select>
      </td>
      <td>
        <select name="Variants[${index}].Color" class="form-select form-select-sm">
          ${buildOptions(colors, colors[0] || '')}
        </select>
      </td>
      <td>
        <input name="Variants[${index}].StockQuantity" class="form-control form-control-sm" type="number" min="0" value="25" />
      </td>
      <td>
        <input name="Variants[${index}].SKU" class="form-control form-control-sm" placeholder="Auto" />
      </td>
      <td class="admin-variant-table__remove">
        <input type="checkbox" name="Variants[${index}].Remove" value="true" />
      </td>
    `;
    body.append(row);
    body.dataset.nextIndex = String(nextIndex);
  });
}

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
