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
  initCategoryImagePreview();
  initVariantEditor();
  initCategoryCascade();
  initAutoSubmitToolbars();
})();

function initCategoryImagePreview() {
  const input = document.getElementById('category-image-file');
  if (!(input instanceof HTMLInputElement)) return;

  const previewId = input.dataset.previewTarget;
  const grid = previewId ? document.getElementById(previewId) : null;
  const dropzone = document.getElementById('category-image-dropzone');
  const existingCard = document.getElementById('category-existing-image');
  const removeCheckbox = document.querySelector('#category-existing-image input[type="checkbox"]');
  if (!(grid instanceof HTMLElement)) return;

  /** @type {{ file: File, url: string } | null} */
  let selected = null;

  const updateGridVisibility = () => {
    const hasCards = grid.querySelector('.admin-media-card') !== null;
    grid.hidden = !hasCards;
  };

  const clearPreview = () => {
    if (selected) {
      URL.revokeObjectURL(selected.url);
      selected = null;
    }
    grid.querySelectorAll('.admin-media-card--preview').forEach((card) => card.remove());
    if (existingCard instanceof HTMLElement) {
      existingCard.hidden = false;
    }
    updateGridVisibility();
  };

  const renderPreview = () => {
    grid.querySelectorAll('.admin-media-card--preview').forEach((card) => card.remove());
    if (!selected) {
      updateGridVisibility();
      return;
    }

    if (existingCard instanceof HTMLElement) {
      existingCard.hidden = true;
    }
    if (removeCheckbox instanceof HTMLInputElement) {
      removeCheckbox.checked = false;
    }

    const card = document.createElement('article');
    card.className = 'admin-media-card admin-media-card--preview';

    const preview = document.createElement('div');
    preview.className = 'admin-media-card__preview';

    const img = document.createElement('img');
    img.src = selected.url;
    img.alt = `Selected image: ${selected.file.name}`;
    img.width = 160;
    img.height = 200;

    const badge = document.createElement('span');
    badge.className = 'admin-media-card__badge';
    badge.textContent = 'New';

    const removeBtn = document.createElement('button');
    removeBtn.type = 'button';
    removeBtn.className = 'admin-media-card__dismiss';
    removeBtn.setAttribute('aria-label', `Remove ${selected.file.name}`);
    removeBtn.textContent = '×';
    removeBtn.addEventListener('click', () => {
      const transfer = new DataTransfer();
      input.files = transfer.files;
      clearPreview();
    });

    const name = document.createElement('span');
    name.className = 'admin-media-card__name';
    name.textContent = selected.file.name;
    name.title = selected.file.name;

    preview.append(img, badge, removeBtn);
    card.append(preview, name);
    grid.append(card);
    updateGridVisibility();
  };

  const applyFile = (file) => {
    clearPreview();
    if (!file || !file.type.startsWith('image/')) {
      return;
    }

    const transfer = new DataTransfer();
    transfer.items.add(file);
    input.files = transfer.files;

    selected = {
      file,
      url: URL.createObjectURL(file)
    };
    renderPreview();
  };

  input.addEventListener('change', () => {
    const file = input.files?.[0] ?? null;
    applyFile(file);
  });

  if (dropzone instanceof HTMLElement) {
    let dragDepth = 0;

    const setDragOver = (active) => {
      dropzone.classList.toggle('is-dragover', active);
    };

    dropzone.addEventListener('dragenter', (event) => {
      event.preventDefault();
      dragDepth += 1;
      setDragOver(true);
    });

    dropzone.addEventListener('dragover', (event) => {
      event.preventDefault();
    });

    dropzone.addEventListener('dragleave', (event) => {
      event.preventDefault();
      dragDepth = Math.max(0, dragDepth - 1);
      if (dragDepth === 0) {
        setDragOver(false);
      }
    });

    dropzone.addEventListener('drop', (event) => {
      event.preventDefault();
      dragDepth = 0;
      setDragOver(false);

      const file = event.dataTransfer?.files?.[0] ?? null;
      if (file) {
        applyFile(file);
      }
    });
  }
}

function initAutoSubmitToolbars() {
  document.querySelectorAll('form.admin-toolbar[data-auto-submit]').forEach((form) => {
    if (!(form instanceof HTMLFormElement)) return;

    const submitForm = () => {
      const params = new URLSearchParams(new FormData(form));
      [...params.keys()].forEach((key) => {
        if (!params.get(key)?.trim()) {
          params.delete(key);
        }
      });

      const query = params.toString();
      window.location.assign(query ? `${form.action}?${query}` : form.action);
    };

    form.querySelectorAll('select').forEach((select) => {
      select.addEventListener('change', submitForm);
    });

    form.querySelectorAll('input[type="search"]').forEach((input) => {
      let timer = 0;
      input.addEventListener('input', () => {
        window.clearTimeout(timer);
        timer = window.setTimeout(submitForm, 350);
      });
    });
  });
}

function initCategoryCascade() {
  const parentSelect = document.getElementById('product-parent-category');
  const childSelect = document.getElementById('product-category');
  if (!(parentSelect instanceof HTMLSelectElement) || !(childSelect instanceof HTMLSelectElement)) return;

  const allOptions = Array.from(childSelect.querySelectorAll('option[data-parent]'));

  const syncChildren = () => {
    const parentId = parentSelect.value;
    const previousValue = childSelect.value;

    allOptions.forEach((option) => {
      const matches = parentId !== '' && option.dataset.parent === parentId;
      option.hidden = !matches;
      option.disabled = !matches;
    });

    const stillValid = allOptions.some(
      (option) => option.value === previousValue && !option.disabled
    );

    if (!stillValid) {
      childSelect.value = '';
    }

    childSelect.disabled = parentId === '';
  };

  parentSelect.addEventListener('change', syncChildren);
  syncChildren();
}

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
  const dropzone = document.getElementById('product-image-dropzone');
  const defaultColorSelect = document.getElementById('product-new-image-default-color');
  if (!(grid instanceof HTMLElement)) return;

  const maxImages = Number.parseInt(input.dataset.maxImages ?? '8', 10) || 8;

  /** @type {{ file: File, url: string, color: string }[]} */
  let selected = [];

  const getExistingCount = () =>
    grid.querySelectorAll('.admin-media-card:not(.admin-media-card--preview)').length;

  const getDefaultColor = () =>
    defaultColorSelect instanceof HTMLSelectElement ? defaultColorSelect.value : '';

  const syncInputFiles = () => {
    const transfer = new DataTransfer();
    selected.forEach(({ file }) => transfer.items.add(file));
    input.files = transfer.files;
  };

  const updateGridVisibility = () => {
    grid.hidden = grid.querySelector('.admin-media-card') === null;
  };

  const isSameFile = (a, b) =>
    a.name === b.name && a.size === b.size && a.lastModified === b.lastModified;

  const createColorSelect = (index, selectedColor) => {
    const select = document.createElement('select');
    select.name = `NewImageColors[${index}]`;
    select.className = 'form-select form-select-sm';
    select.setAttribute('aria-label', `Color tag for new image ${index + 1}`);

    const shared = document.createElement('option');
    shared.value = '';
    shared.textContent = 'Shared';
    select.append(shared);

    if (defaultColorSelect instanceof HTMLSelectElement) {
      Array.from(defaultColorSelect.options).forEach((option) => {
        if (!option.value) return;
        const copy = document.createElement('option');
        copy.value = option.value;
        copy.textContent = option.textContent;
        select.append(copy);
      });
    }

    select.value = selectedColor;
    select.addEventListener('change', () => {
      if (selected[index]) {
        selected[index].color = select.value;
      }
    });

    return select;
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
    grid.querySelectorAll('.admin-media-card--preview').forEach((card) => card.remove());

    selected.forEach(({ file, url, color }, index) => {
      const card = document.createElement('article');
      card.className = 'admin-media-card admin-media-card--preview';

      const preview = document.createElement('div');
      preview.className = 'admin-media-card__preview';

      const img = document.createElement('img');
      img.src = url;
      img.alt = `Selected image ${index + 1}: ${file.name}`;
      img.width = 160;
      img.height = 200;

      const badge = document.createElement('span');
      badge.className = 'admin-media-card__badge';
      badge.textContent = 'New';

      const removeBtn = document.createElement('button');
      removeBtn.type = 'button';
      removeBtn.className = 'admin-media-card__dismiss';
      removeBtn.setAttribute('aria-label', `Remove ${file.name}`);
      removeBtn.textContent = '×';
      removeBtn.addEventListener('click', () => removePreviewAt(index));

      const body = document.createElement('div');
      body.className = 'admin-media-card__body';

      const label = document.createElement('label');
      label.className = 'admin-media-card__label';
      label.textContent = 'Color tag';

      const select = createColorSelect(index, color);
      label.setAttribute('for', `new-image-color-${index}`);
      select.id = `new-image-color-${index}`;

      const name = document.createElement('span');
      name.className = 'admin-media-card__name';
      name.textContent = file.name;
      name.title = file.name;

      preview.append(img, badge, removeBtn);
      body.append(label, select, name);
      card.append(preview, body);
      grid.append(card);
    });

    updateGridVisibility();
  };

  const appendFiles = (fileList) => {
    const incoming = Array.from(fileList ?? []).filter((file) => file.type.startsWith('image/'));
    if (incoming.length === 0) {
      syncInputFiles();
      return;
    }

    const slotsLeft = Math.max(0, maxImages - getExistingCount() - selected.length);
    if (slotsLeft === 0) {
      window.alert(`You can keep up to ${maxImages} images per product.`);
      syncInputFiles();
      return;
    }

    const defaultColor = getDefaultColor();
    let added = 0;

    for (const file of incoming) {
      if (added >= slotsLeft) break;
      if (selected.some((item) => isSameFile(item.file, file))) continue;

      selected.push({
        file,
        url: URL.createObjectURL(file),
        color: defaultColor
      });
      added += 1;
    }

    if (incoming.length > added && added === slotsLeft) {
      window.alert(`Only ${slotsLeft} more image(s) can be added (max ${maxImages}).`);
    }

    syncInputFiles();
    renderPreviews();
  };

  input.addEventListener('change', () => {
    const picked = Array.from(input.files ?? []);
    appendFiles(picked);
  });

  if (dropzone instanceof HTMLElement) {
    let dragDepth = 0;

    const setDragOver = (active) => {
      dropzone.classList.toggle('is-dragover', active);
    };

    dropzone.addEventListener('dragenter', (event) => {
      event.preventDefault();
      dragDepth += 1;
      setDragOver(true);
    });

    dropzone.addEventListener('dragover', (event) => {
      event.preventDefault();
    });

    dropzone.addEventListener('dragleave', (event) => {
      event.preventDefault();
      dragDepth = Math.max(0, dragDepth - 1);
      if (dragDepth === 0) {
        setDragOver(false);
      }
    });

    dropzone.addEventListener('drop', (event) => {
      event.preventDefault();
      dragDepth = 0;
      setDragOver(false);

      const files = event.dataTransfer?.files;
      if (files?.length) {
        appendFiles(files);
      }
    });
  }
}
