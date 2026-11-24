(() => {
  const select = document.getElementById('theme-select');
  if (!select) return;
  const saved = localStorage.getItem('iap-theme') || 'system';
  select.value = saved;
  const apply = value => {
    const dark = value === 'dark' || (value === 'system' && matchMedia('(prefers-color-scheme: dark)').matches);
    document.documentElement.dataset.theme = dark ? 'dark' : 'light';
  };
  apply(saved);
  select.addEventListener('change', () => {
    localStorage.setItem('iap-theme', select.value);
    apply(select.value);
  });
})();
