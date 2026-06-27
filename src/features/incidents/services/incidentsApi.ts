// src/features/incidents/services/incidentsApi.ts
import apiClient from '../../../features/shared/services/apiClient';
import type { IncidentCreateDto, IncidentUpdateDto, IncidentQueryParams, Incident } from '../types';

export const incidentsApi = {
  getAll: async (params?: IncidentQueryParams) => {
    const query = new URLSearchParams();
    if (params?.fecha) query.append('fecha', params.fecha);
    if (params?.nombre) query.append('nombre', params.nombre);
    if (params?.severidad) query.append('severidad', params.severidad);
    const response = await apiClient.get<{ success: boolean; data: Incident[]; count: number }>(
      `/incidencias?${query.toString()}`
    );
    return response;
  },

  getById: async (id: number) => {
    const response = await apiClient.get<{ success: boolean; data: Incident }>(`/incidencias/${id}`);
    return response;
  },

  create: async (data: IncidentCreateDto) => {
    const payload = {
      IdEstudiante: data.id_estudiante,
      IdPersonal: data.id_personal,
      NivelSeveridad: data.nivel_severidad,
      Motivo: data.motivo,
      Descripcion: data.descripcion,
      Fecha: data.fecha,
    };
    const response = await apiClient.post('/incidencias', payload);
    return response;
  },

  update: async (id: number, data: IncidentUpdateDto) => {
    const payload = {
      NivelSeveridad: data.nivel_severidad,
      Motivo: data.motivo,
      Descripcion: data.descripcion,
      Fecha: data.fecha,
    };
    const response = await apiClient.put(`/incidencias/${id}`, payload);
    return response;
  },

  delete: async (id: number) => {
    const response = await apiClient.delete(`/incidencias/${id}`);
    return response;
  },
};