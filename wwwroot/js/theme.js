(() => {
  const root = document.documentElement;
  const select = document.getElementById('theme-select');
  const media = matchMedia('(prefers-color-scheme: dark)');
  const saved = localStorage.getItem('iap-theme') || 'system';

  const apply = value => {
    const dark = value === 'dark' || (value === 'system' && media.matches);
    root.dataset.theme = dark ? 'dark' : 'light';
    document.querySelector('meta[name="theme-color"]')?.setAttribute('content', dark ? '#101827' : '#f5f7fb');
  };

  if (select) {
    select.value = saved;
    select.addEventListener('change', () => {
      localStorage.setItem('iap-theme', select.value);
      apply(select.value);
    });
  }

  media.addEventListener?.('change', () => {
    if ((localStorage.getItem('iap-theme') || 'system') === 'system') apply('system');
  });
  apply(saved);
})();
