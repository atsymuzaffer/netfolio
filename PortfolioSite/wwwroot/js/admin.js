(function () {
  'use strict';

  // 1. Mobile sidebar toggle
  const menuBtn = document.getElementById('adminMenuBtn');
  const sidebar = document.getElementById('adminSidebar');
  const backdrop = document.getElementById('sidebarBackdrop');

  function setSidebar(open) {
    if (!sidebar) return;
    sidebar.classList.toggle('open', open);
    if (backdrop) backdrop.classList.toggle('open', open);
  }
  if (menuBtn) menuBtn.addEventListener('click', () => setSidebar(true));
  if (backdrop) backdrop.addEventListener('click', () => setSidebar(false));

  // 2. Bilingual TR / EN form tabs
  document.querySelectorAll('[data-tab-group]').forEach(group => {
    const name = group.getAttribute('data-tab-group');
    const buttons = group.querySelectorAll('[data-tab-target]');
    buttons.forEach(btn => {
      btn.addEventListener('click', () => {
        const target = btn.getAttribute('data-tab-target');
        buttons.forEach(b => b.classList.remove('active'));
        btn.classList.add('active');
        document.querySelectorAll(`[data-pane-group="${name}"]`).forEach(pane => {
          pane.classList.toggle('active', pane.getAttribute('data-pane') === target);
        });
      });
    });
  });

  // 3. Drag-and-drop table row reordering
  document.querySelectorAll('tbody[data-reorder-url]').forEach(tbody => {
    const url = tbody.getAttribute('data-reorder-url');
    const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
    let dragged = null;

    tbody.querySelectorAll('tr[data-id]').forEach(row => {
      row.draggable = true;

      row.addEventListener('dragstart', e => {
        dragged = row;
        row.classList.add('dragging');
        e.dataTransfer.effectAllowed = 'move';
      });

      row.addEventListener('dragend', () => {
        row.classList.remove('dragging');
        tbody.querySelectorAll('tr').forEach(r => r.classList.remove('drag-over'));
        dragged = null;
      });

      row.addEventListener('dragover', e => {
        e.preventDefault();
        if (row === dragged) return;
        row.classList.add('drag-over');
      });

      row.addEventListener('dragleave', () => {
        row.classList.remove('drag-over');
      });

      row.addEventListener('drop', async e => {
        e.preventDefault();
        row.classList.remove('drag-over');
        if (!dragged || dragged === row) return;

        const rows = Array.from(tbody.querySelectorAll('tr[data-id]'));
        const dragIdx = rows.indexOf(dragged);
        const dropIdx = rows.indexOf(row);
        if (dragIdx < dropIdx) {
          row.after(dragged);
        } else {
          row.before(dragged);
        }

        const orderedIds = Array.from(tbody.querySelectorAll('tr[data-id]'))
          .map(r => parseInt(r.getAttribute('data-id'), 10))
          .filter(n => !isNaN(n));

        const headers = { 'Content-Type': 'application/json' };
        if (tokenInput) headers['RequestVerificationToken'] = tokenInput.value;

        try {
          const res = await fetch(url, {
            method: 'POST',
            headers,
            body: JSON.stringify(orderedIds)
          });
          if (!res.ok) console.warn('Reorder save failed:', res.status);
        } catch (err) {
          console.warn('Reorder error:', err);
        }
      });
    });
  });

  // 4. Copy URL helper buttons (Media library)
  document.querySelectorAll('[data-copy]').forEach(btn => {
    btn.addEventListener('click', async () => {
      const val = btn.getAttribute('data-copy') || '';
      try {
        await navigator.clipboard.writeText(val);
        const orig = btn.textContent;
        btn.textContent = 'Kopyalandı';
        setTimeout(() => { btn.textContent = orig; }, 1400);
      } catch {
        prompt('URL:', val);
      }
    });
  });

  // 5. Confirm delete forms
  document.querySelectorAll('form[data-confirm]').forEach(form => {
    form.addEventListener('submit', e => {
      const msg = form.getAttribute('data-confirm') || 'Bu kaydı silmek istediğinizden emin misiniz?';
      if (!window.confirm(msg)) e.preventDefault();
    });
  });
})();
