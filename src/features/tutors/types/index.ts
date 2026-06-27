// src/features/tutors/types/index.ts
export interface Parentesco {
  id: number;
  tipo: string;
}

export interface Tutor {
  curp: string;
  nombres: string;
  apellidoPaterno: string;
  apellidoMaterno?: string;
  telefono: string;
  email?: string;
  parentescoId: number;
  parentesco?: string;
  estudiantes?: string[]; // CURPs de estudiantes asociados
}

export interface TutorCreateDto {
  curp: string;
  nombres: string;
  apellidoPaterno: string;
  apellidoMaterno?: string;
  telefono: string;
  email?: string;
  parentescoId: number;
  estudiantes: string[];
}

export interface TutorUpdateDto {
  nombres: string;
  apellidoPaterno: string;
  apellidoMaterno?: string;
  telefono: string;
  email?: string;
  parentescoId: number;
  estudiantes: string[];
}

export interface TutorQueryParams {
  searchQuery?: string;
  grado?: string;
  grupo?: string;
  curpEstudiante?: string;
}