// src/features/canalizaciones/types/index.ts

// Áreas de destino comúnmente usadas en las escuelas secundarias técnicas
export const areasDestinoList: string[] = [
  'Orientación Educativa',
  'Psicología',
  'Trabajo Social',
  'Tutoría',
  'Apoyo Psicopedagógico',
  'Servicio Médico',
];

export interface Canalizacion {
  id: number;
  id_estudiante: string;      // CURP del estudiante
  nombre_estudiante: string;  // Para mostrar en listas
  grado: string;
  grupo: string;
  fecha_solicitud: string;    // Fecha en formato ISO (YYYY-MM-DD)
  area_destino: string;       // Área a la que se canaliza (de la lista areasDestinoList)
  motivo: string;             // Razón de la canalización (ej. "Problemas de conducta")
  descripcion: string;        // Descripción detallada de la situación
  estatus: 'PENDIENTE' | 'ATENDIDO' | 'CERRADO'; // Estado del proceso
  prioridad: 'BAJA' | 'MEDIA' | 'ALTA';
  respuesta?: string;         // Retroalimentación del área destino
  fecha_respuesta?: string;   // Fecha en que se respondió
  created_by: string;         // CURP del Trabajador Social que crea el registro
}

// Objeto para crear una nueva canalización (contiene los campos obligatorios)
export interface CreateCanalizacionDto {
  id_estudiante: string;
  area_destino: string;
  motivo: string;
  descripcion: string;
  prioridad: 'BAJA' | 'MEDIA' | 'ALTA';
}

// Objeto para actualizar una canalización existente
export interface UpdateCanalizacionDto {
  area_destino?: string;
  motivo?: string;
  descripcion?: string;
  prioridad?: 'BAJA' | 'MEDIA' | 'ALTA';
  estatus?: 'PENDIENTE' | 'ATENDIDO' | 'CERRADO';
  respuesta?: string;
  fecha_respuesta?: string;
}

// Parámetros para consultar la lista de canalizaciones con filtros
export interface CanalizacionQueryParams {
  id_estudiante?: string;
  area_destino?: string;
  estatus?: string;
  fecha_inicio?: string;
  fecha_fin?: string;
}