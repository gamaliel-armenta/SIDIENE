// src/features/students/services/studentsApi.ts
import apiClient from '../../../features/shared/services/apiClient';
import type { Student, StudentCreateDto, StudentUpdateDto, StudentQueryParams } from '../types/index';

export const studentsApi = {
  getAll: (params: StudentQueryParams) => {
    const query = new URLSearchParams();
    if (params.searchQuery) query.append('searchQuery', params.searchQuery);
    if (params.grado?.length) query.append('grado', params.grado.join(','));
    if (params.grupo?.length) query.append('grupo', params.grupo.join(','));
    return apiClient.get<{ success: boolean; data: Student[]; count: number }>(`/students?${query.toString()}`);
  },

  getByCurp: (curp: string) =>
    apiClient.get<{ success: boolean; data: Student }>(`/students/${curp}`),

create: (data: StudentCreateDto) => {
  const payload = {
    Curp: data.curp,
    Nombres: data.nombres,
    ApellidoPaterno: data.apellidoPaterno,
    ApellidoMaterno: data.apellidoMaterno,
    Grado: data.grado,
    Grupo: data.grupo,
    AnioIngreso: data.anioIngreso,
  };
  console.log('Payload enviado (PascalCase):', payload); // 👈 para depurar
  return apiClient.post('/students', payload);
},

  update: (curp: string, data: StudentUpdateDto) =>
    apiClient.put<{ success: boolean; message: string; data: Student }>(`/students/${curp}`, data),

  delete: (curp: string) =>
    apiClient.delete<{ success: boolean; message: string }>(`/students/${curp}`),

  uploadPdf: (file: File) => {
    const formData = new FormData();
    formData.append('file', file);
    return apiClient.post('/students/upload', formData, {
      headers: { 'Content-Type': 'multipart/form-data' },
    });
  },
};

export const getStudentsByGradeGroup = (grado: string, grupo: string) => {
  return apiClient.get<{ success: boolean; data: { curp: string; nombre_completo: string }[] }>(
    `/students/by-grade-group?grado=${grado}&grupo=${grupo}`
  );
};