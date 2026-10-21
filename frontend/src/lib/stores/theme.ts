import { browser } from '$app/environment';
import { writable } from 'svelte/store';

export type Theme = 'light' | 'dark' | 'system';

function createThemeStore() {
  const initial: Theme = browser
    ? (localStorage.getItem('theme') as Theme) ?? 'system'
    : 'system';

  const { subscribe, set } = writable<Theme>(initial);

  function aplicar(theme: Theme) {
    if (!browser) return;

    const isDark =
      theme === 'dark' ||
      (theme === 'system' && window.matchMedia('(prefers-color-scheme: dark)').matches);

    document.documentElement.classList.toggle('dark', isDark);
    localStorage.setItem('theme', theme);
  }

  // Listener del sistema para actualizar en vivo si está en "system"
  if (browser) {
    window.matchMedia('(prefers-color-scheme: dark)').addEventListener('change', () => {
      const stored = (localStorage.getItem('theme') as Theme) ?? 'system';
      if (stored === 'system') aplicar('system');
    });
  }

  return {
    subscribe,

    init() {
      const stored = browser
        ? (localStorage.getItem('theme') as Theme) ?? 'system'
        : 'system';
      set(stored);
      aplicar(stored);
    },

    set(theme: Theme) {
      set(theme);
      aplicar(theme);
    },

    toggle() {
      const current = browser
        ? (localStorage.getItem('theme') as Theme) ?? 'system'
        : 'system';

      const next: Theme = current === 'dark' ? 'light' : 'dark';
      set(next);
      aplicar(next);
    },
  };
}

export const theme = createThemeStore();