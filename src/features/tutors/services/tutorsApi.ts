import apiClient from '../../../features/shared/services/apiClient';
import type { Tutor, TutorCreateDto, TutorUpdateDto, TutorQueryParams } from '../types';

export const tutorsApi = {
  getAll: async (params?: TutorQueryParams) => {
    const query = new URLSearchParams();
    if (params?.searchQuery) query.append('searchQuery', params.searchQuery);
    const response = await apiClient.get<{ success: boolean; data: Tutor[]; count: number }>(
      `/tutors?${query.toString()}`
    );
    return response;
  },

  getByCurp: async (curp: string) => {
    const response = await apiClient.get<{ success: boolean; data: Tutor }>(`/tutors/${curp}`);
    return response;
  },

  getByStudentCurp: async (curpEstudiante: string) => {
    const response = await apiClient.get<{ success: boolean; data: Tutor[] }>(`/tutors/student/${curpEstudiante}`);
    return response;
  },

  create: async (data: TutorCreateDto) => {
    const payload = {
      Curp: data.curp,
      Nombres: data.nombres,
      ApellidoPaterno: data.apellidoPaterno,
      ApellidoMaterno: data.apellidoMaterno,
      Telefono: data.telefono,
      Email: data.email,
      ParentescoId: data.parentescoId,
      Estudiantes: data.estudiantes,
    };
    const response = await apiClient.post('/tutors', payload);
    return response;
  },

  update: async (curp: string, data: TutorUpdateDto) => {
    const payload = {
      Nombres: data.nombres,
      ApellidoPaterno: data.apellidoPaterno,
      ApellidoMaterno: data.apellidoMaterno,
      Telefono: data.telefono,
      Email: data.email,
      ParentescoId: data.parentescoId,
      Estudiantes: data.estudiantes,
    };
    const response = await apiClient.put(`/tutors/${curp}`, payload);
    return response;
  },

  delete: async (curp: string) => {
    const response = await apiClient.delete(`/tutors/${curp}`);
    return response;
  },
};