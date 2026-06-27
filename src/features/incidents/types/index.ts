// src/features/incidents/types/index.ts
export interface Incident {
  id_incidencia: number;
  fecha: string;
  nivel_severidad: 'LEVE' | 'SEVERO' | 'GRAVE';
  motivo: string;
  descripcion: string;
  id_estudiante: string;
  nombre_estudiante: string;
  grado: string;
  grupo: string;
  id_personal: string;
  nombre_personal: string;
  estado: 'PENDIENTE' | 'ACTUALIZADO';
}

export interface IncidentCreateDto {
  id_estudiante: string;
  id_personal: string;
  fecha: string;
  nivel_severidad: string;
  motivo: string;
  descripcion: string;
}

export interface IncidentUpdateDto {
  nivel_severidad: string;
  motivo: string;
  descripcion: string;
  fecha: string;
}

export interface IncidentQueryParams {
  fecha?: string;
  nombre?: string;
  severidad?: string;
}