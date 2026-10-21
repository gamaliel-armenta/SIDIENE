import type { Rol } from '../types/api.ts';

export const PERMISSIONS = {
  personal:              ['DIRECTIVO'],
  estudiantes:           ['DIRECTIVO', 'PREFECTO'],
  tutores:               ['DIRECTIVO', 'PREFECTO'],
  incidencias_crear:     ['DOCENTE', 'PREFECTO', 'DIRECTIVO'],
  incidencias_validar:   ['PREFECTO', 'DIRECTIVO'],
  expedientes:           ['DIRECTIVO', 'PREFECTO', 'TRABAJADOR_SOCIAL' ],
  canalizaciones_ver:    ['TRABAJADOR_SOCIAL', 'PREFECTO', 'DIRECTIVO'],
  canalizaciones_gestionar: ['TRABAJADOR_SOCIAL', 'DIRECTIVO'],
} as const;

export type Permiso = keyof typeof PERMISSIONS;

export function puede(rol: Rol | null | undefined, permiso: Permiso): boolean {
  if (!rol) return false;
  return (PERMISSIONS[permiso] as readonly string[]).includes(rol);
}