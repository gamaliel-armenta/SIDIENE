import type { EstadoCanalizacion } from '../../lib/types/api.ts';

export const ESTADO_CANALIZACION: Record<EstadoCanalizacion, { label: string; bg: string; text: string }> = {
  REGISTRADA:            { label: 'Registrada',            bg: 'bg-blue-100',    text: 'text-blue-700' },
  ASIGNADA:              { label: 'Asignada',              bg: 'bg-indigo-100',  text: 'text-indigo-700' },
  EN_PROCESO:            { label: 'En proceso',            bg: 'bg-amber-100',   text: 'text-amber-700' },
  ACUERDOS_ESTABLECIDOS: { label: 'Acuerdos establecidos', bg: 'bg-orange-100',  text: 'text-orange-700' },
  ACUERDOS_CUMPLIDOS:    { label: 'Acuerdos cumplidos',    bg: 'bg-emerald-100', text: 'text-emerald-700' },
  COMPLETADA:            { label: 'Completada',            bg: 'bg-green-100',   text: 'text-green-700' },
  CANCELADA:             { label: 'Cancelada',             bg: 'bg-red-100',     text: 'text-red-700' },
};

export const ESTADOS_ORDEN: EstadoCanalizacion[] = [
  'REGISTRADA',
  'ASIGNADA',
  'EN_PROCESO',
  'ACUERDOS_ESTABLECIDOS',
  'ACUERDOS_CUMPLIDOS',
  'COMPLETADA',
];

export function colorEstado(estado: string) {
  return ESTADO_CANALIZACION[estado as EstadoCanalizacion]
    ?? { label: estado, bg: 'bg-gray-100', text: 'text-gray-700' };
}