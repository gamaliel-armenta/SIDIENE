// src/features/students/types/index.ts
export interface Student {
  curp: string;
  nombres: string;
  apellidoPaterno: string;
  apellidoMaterno?: string;
  grado: string;
  grupo: string;
  anioIngreso: string;
  estatus: 'ACTIVO' | 'BAJA ADMINISTRATIVA' | 'EGRESADO';
}

export interface StudentCreateDto {
  curp: string;
  nombres: string;
  apellidoPaterno: string;
  apellidoMaterno?: string;
  grado: string;
  grupo: string;
  anioIngreso: string;
}

export interface StudentUpdateDto {
  nombres: string;
  apellidoPaterno: string;
  apellidoMaterno?: string;
  grado: string;
  grupo: string;
  anioIngreso: string;
  estatus: string;
}

export interface StudentQueryParams {
  searchQuery?: string;
  grado?: string[];
  grupo?: string[];
}