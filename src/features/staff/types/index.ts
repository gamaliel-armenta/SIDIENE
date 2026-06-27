// src/features/staff/types/index.ts
export interface Staff {
  curp: string;
  nombres: string;
  apellidoPaterno: string;
  apellidoMaterno?: string;
  telefono: string;
  rol: 'DIRECTIVO' | 'PREFECTO' | 'DOCENTE' | 'TRABAJADOR SOCIAL';
  estatus: 'ACTIVO' | 'INACTIVO' | 'JUBILADO';
}

export interface StaffCreateDto {
  curp: string;
  nombres: string;
  apellidoPaterno: string;
  apellidoMaterno?: string;
  telefono: string;
  rol: string;
}

export interface StaffUpdateDto {
  nombres: string;
  apellidoPaterno: string;
  apellidoMaterno?: string;
  rol: string;
  estatus: string;
}

export interface StaffQueryParams {
  searchQuery?: string;
  rol?: string[];
}