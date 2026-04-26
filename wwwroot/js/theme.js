// theme.js - handles theme (dark/light) and dir (rtl/ltr) toggles and persistence
(function(){
  const root = document.documentElement;
  const themeToggle = document.getElementById('themeToggle');
  

  const setTheme = (t) => {
    root.setAttribute('data-theme', t);
      localStorage.setItem('theme', t);
      if (t === 'dark')
          themeToggle.innerHTML = '<i class="bi bi-brightness-low fs-5"></i>';
      else
          themeToggle.innerHTML = '<i class="bi bi-moon-stars fs-5"></i>';
  };

 
  // initialize theme from localStorage or prefers-color-scheme
  const savedTheme = localStorage.getItem('theme');
  if (savedTheme) setTheme(savedTheme);
  else if (window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches) setTheme('dark');
  else setTheme('light');

  

  // attach events
  themeToggle.addEventListener('click', () => {
    const next = root.getAttribute('data-theme') === 'dark' ? 'light' : 'dark';
    setTheme(next);
  });
  
})();