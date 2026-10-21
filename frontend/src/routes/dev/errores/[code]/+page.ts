// src/routes/dev/errores/[code]/+page.ts
import { error } from '@sveltejs/kit';

const MENSAJES: Record<number, string> = {
  400: 'La solicitud contiene datos inválidos.',
  401: 'Necesitas iniciar sesión para continuar.',
  403: 'No tienes permisos para ver esta sección.',
  404: 'La página o recurso no existe.',
  405: 'El método solicitado no está permitido.',
  408: 'La solicitud tardó demasiado en responder.',
  409: 'Hay un conflicto con el estado actual del recurso.',
  410: 'Este recurso fue eliminado permanentemente.',
  413: 'El archivo que intentas subir es demasiado grande.',
  422: 'Los datos enviados no son válidos.',
  429: 'Demasiadas solicitudes. Intenta más tarde.',
  500: 'Ocurrió un error interno del servidor.',
  501: 'Esta funcionalidad no está implementada.',
  502: 'El servidor recibió una respuesta inválida.',
  503: 'El sistema está en mantenimiento.',
  504: 'El servidor no respondió a tiempo.',
};

export const ssr = false; // asegura que siempre corra en cliente

export function load({ params }) {
  const code = Number(params.code);

  if (isNaN(code) || code < 400 || code > 599) {
    throw error(404, 'Código de error inválido');
  }

  throw error(code, MENSAJES[code] ?? `Error ${code}`);
}