(() => {
  const container = document.getElementById('flash-toast-container');
  if (!container || typeof bootstrap === 'undefined' || !bootstrap.Toast) return;

  container.querySelectorAll('.toast').forEach((element) => {
    bootstrap.Toast.getOrCreateInstance(element).show();
  });
})();
