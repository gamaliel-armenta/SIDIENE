// src/features/expedientes/services/expedientesApi.ts
import apiClient from '../../../features/shared/services/apiClient';
import type { Expediente, CreateExpedienteDto, AddAcuerdoDto } from '../types';

export const expedientesApi = {
  getByStudent: async (curp: string): Promise<Expediente | null> => {
    const response = await apiClient.get(`/expedientes/student/${curp}`);
    return response.data.data;
  },

  getStudentsWithExpediente: async (grado: string, grupo: string) => {
    const response = await apiClient.get(`/expedientes/students-with-expediente?grado=${grado}&grupo=${grupo}`);
    return response.data; // { success: true, data: [...] }
  },

  create: async (data: CreateExpedienteDto) => {
    const response = await apiClient.post('/expedientes', data);
    return response.data.data;
  },

  addAcuerdo: async (idIncidencia: number, data: AddAcuerdoDto) => {
    const response = await apiClient.post(`/expedientes/incidencia/${idIncidencia}/acuerdos`, data);
    return response.data.data;
  },

  exportExpediente: async (curp: string): Promise<Blob> => {
  const response = await apiClient.get(`/expedientes/export/${curp}`, {
    responseType: 'blob',
  });
  return response.data;
},
};