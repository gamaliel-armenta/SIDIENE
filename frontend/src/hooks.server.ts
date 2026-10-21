// src/hooks.server.ts
import { redirect, type Handle } from '@sveltejs/kit';

export const handle: Handle = async ({ event, resolve }) => {
  const response = await resolve(event);
  // Si es 404 y no es un archivo estático, mostrá /not-found
  if (response.status === 404 && !event.url.pathname.startsWith('/api')) {
    // Opcional: no redirigir, dejar que +error.svelte maneje
  }
  return response;
};