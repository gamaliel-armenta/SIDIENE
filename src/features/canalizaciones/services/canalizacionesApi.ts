// src/features/canalizaciones/services/canalizacionesApi.ts

import type {
  Canalizacion,
  CreateCanalizacionDto,
  UpdateCanalizacionDto,
  CanalizacionQueryParams,
} from '../types';

// Datos de prueba (mock)
let mockCanalizaciones: Canalizacion[] = [
  {
    id: 1,
    id_estudiante: 'MAGS010101HDFXXX01',
    nombre_estudiante: 'Ana García Sánchez',
    grado: '1',
    grupo: 'A',
    fecha_solicitud: '2025-05-20',
    area_destino: 'Psicología',
    motivo: 'Problemas de conducta',
    descripcion: 'La estudiante ha mostrado actitud desafiante en clase.',
    estatus: 'PENDIENTE',
    prioridad: 'MEDIA',
    respuesta: '',
    created_by: 'SOC001',
  },
  {
    id: 2,
    id_estudiante: 'PERE020202HDFXXX02',
    nombre_estudiante: 'Juan Pérez López',
    grado: '2',
    grupo: 'B',
    fecha_solicitud: '2025-05-21',
    area_destino: 'Orientación Educativa',
    motivo: 'Dificultades de aprendizaje',
    descripcion: 'Presenta bajo rendimiento en matemáticas.',
    estatus: 'ATENDIDO',
    prioridad: 'ALTA',
    respuesta: 'Se citó a los padres para una entrevista.',
    fecha_respuesta: '2025-05-22',
    created_by: 'SOC001',
  },
];

const delay = (ms: number) => new Promise(resolve => setTimeout(resolve, ms));

export const canalizacionesApi = {
  // Obtener todas las canalizaciones con filtros
  getAll: async (params?: CanalizacionQueryParams) => {
    await delay(600);
    let filtered = [...mockCanalizaciones];
    if (params?.id_estudiante) {
      filtered = filtered.filter(c => c.id_estudiante === params.id_estudiante);
    }
    if (params?.area_destino) {
      filtered = filtered.filter(c => c.area_destino === params.area_destino);
    }
    if (params?.estatus) {
      filtered = filtered.filter(c => c.estatus === params.estatus);
    }
    if (params?.fecha_inicio) {
      filtered = filtered.filter(c => c.fecha_solicitud >= params.fecha_inicio!);
    }
    if (params?.fecha_fin) {
      filtered = filtered.filter(c => c.fecha_solicitud <= params.fecha_fin!);
    }
    return { data: { success: true, data: filtered, count: filtered.length } };
  },

  // Obtener una canalización por su ID
  getById: async (id: number) => {
    await delay(400);
    const found = mockCanalizaciones.find(c => c.id === id);
    if (!found) throw new Error('Canalización no encontrada');
    return { data: { success: true, data: found } };
  },

  // Crear una nueva canalización
  create: async (data: CreateCanalizacionDto) => {
    await delay(800);
    const newId = mockCanalizaciones.length + 1;
    const newCanalizacion: Canalizacion = {
      id: newId,
      ...data,
      nombre_estudiante: 'Estudiante Simulado', // Idealmente se obtiene del backend
      grado: '',
      grupo: '',
      fecha_solicitud: new Date().toISOString().split('T')[0],
      estatus: 'PENDIENTE',
      respuesta: '',
      created_by: localStorage.getItem('curp') || 'SOC001',
    };
    mockCanalizaciones.push(newCanalizacion);
    return { data: { success: true, message: 'Canalización creada', data: newCanalizacion } };
  },

  // Actualizar una canalización existente
  update: async (id: number, data: UpdateCanalizacionDto) => {
    await delay(800);
    const index = mockCanalizaciones.findIndex(c => c.id === id);
    if (index === -1) throw new Error('Canalización no encontrada');
    mockCanalizaciones[index] = { ...mockCanalizaciones[index], ...data };
    if (data.estatus === 'ATENDIDO' && !mockCanalizaciones[index].fecha_respuesta) {
      mockCanalizaciones[index].fecha_respuesta = new Date().toISOString().split('T')[0];
    }
    return { data: { success: true, message: 'Canalización actualizada', data: mockCanalizaciones[index] } };
  },
};