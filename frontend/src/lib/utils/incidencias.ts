import type { NivelSeveridad, EstadoIncidencia } from '../../lib/types/api.ts';

export const SEVERIDAD_LABEL: Record<NivelSeveridad, string> = {
  Leve: 'Leve',
  Moderado: 'Moderado',
  Grave: 'Grave',
  MuyGrave: 'Muy Grave',
};

export const SEVERIDAD_BADGE: Record<NivelSeveridad, string> = {
  Leve: 'bg-[#43a047] hover:bg-[#43a047]/80 text-white',
  Moderado: 'bg-[#fbc02d] hover:bg-[#fbc02d]/80 text-black',
  Grave: 'bg-[#f4511e] hover:bg-[#f4511e]/80 text-white',
  MuyGrave: 'bg-[#d32f2f] hover:bg-[#d32f2f]/80 text-white',
};

export const ESTADO_BADGE: Record<EstadoIncidencia, string> = {
  VALIDADO: 'bg-emerald-100 text-emerald-700 border border-emerald-200',
  PENDIENTE: 'bg-amber-100 text-amber-700 border border-amber-200',
};

export const ESTADO_LABEL: Record<EstadoIncidencia, string> = {
  VALIDADO: 'Validada',
  PENDIENTE: 'Pendiente',
};