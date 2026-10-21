import { writable, get } from 'svelte/store';
import { browser } from '$app/environment';
import type { Rol } from '../types/api.ts';

interface AuthState {
  curp: string | null;
  nombre: string | null;
  rol: Rol | null;
}

function leer(key: string): string | null {
  return browser ? localStorage.getItem(key) : null;
}

function createAuth() {
  const inicial: AuthState = {
    curp: leer('curp'),
    nombre: leer('nombre'),
    rol: leer('rol') as Rol | null,
  };

  const { subscribe, set } = writable<AuthState>(inicial);

  return {
    subscribe,

    guardar(data: { token: string; curp: string; nombre: string; rol: Rol }) {
      if (!browser) return;
      localStorage.setItem('token', data.token);
      localStorage.setItem('curp', data.curp);
      localStorage.setItem('nombre', data.nombre);
      localStorage.setItem('rol', data.rol);
      set({ curp: data.curp, nombre: data.nombre, rol: data.rol });
    },

    logout() {
      if (!browser) return;
      localStorage.removeItem('token');
      localStorage.removeItem('curp');
      localStorage.removeItem('nombre');
      localStorage.removeItem('rol');
      set({ curp: null, nombre: null, rol: null });
    },

    estaAutenticado(): boolean {
      if (!browser) return false;
      return !!localStorage.getItem('token') && !!localStorage.getItem('curp');
    },

    obtener(): AuthState {
      return get({ subscribe });
    },
  };
}

export const auth = createAuth();