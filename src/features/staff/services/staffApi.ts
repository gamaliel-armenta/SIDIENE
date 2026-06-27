// src/features/staff/services/staffApi.ts
import apiClient from '../../shared/services/apiClient';
import type { Staff, StaffCreateDto, StaffUpdateDto, StaffQueryParams } from '../types/index';

export const staffApi = {
  getAll: async (params: StaffQueryParams) => {
    const query = new URLSearchParams();
    if (params.searchQuery) query.append('searchQuery', params.searchQuery);
    if (params.rol && params.rol.length > 0) query.append('rol', params.rol.join(','));
    const response = await apiClient.get<{ success: boolean; data: Staff[]; count: number }>(
      `/staff?${query.toString()}`
    );
    return response;
  },

  getByCurp: async (curp: string) => {
    const response = await apiClient.get<{ success: boolean; data: Staff }>(`/staff/${curp}`);
    return response;
  },

  create: async (data: StaffCreateDto) => {
    // Convertir camelCase a PascalCase para el backend
    const payload = {
      Curp: data.curp,
      Nombres: data.nombres,
      ApellidoPaterno: data.apellidoPaterno,
      ApellidoMaterno: data.apellidoMaterno,
      Telefono: data.telefono,
      Rol: data.rol,
    };
    const response = await apiClient.post<{ success: boolean; message: string; data: { curp: string } }>(
      '/staff',
      payload
    );
    return response;
  },

  update: async (curp: string, data: StaffUpdateDto) => {
    const payload = {
      Nombres: data.nombres,
      ApellidoPaterno: data.apellidoPaterno,
      ApellidoMaterno: data.apellidoMaterno,
      Rol: data.rol,
      Estatus: data.estatus,
    };
    const response = await apiClient.put<{ success: boolean; message: string; data: Staff }>(
      `/staff/${curp}`,
      payload
    );
    return response;
  },

  delete: async (curp: string) => {
    const response = await apiClient.delete<{ success: boolean; message: string }>(`/staff/${curp}`);
    return response;
  },
};