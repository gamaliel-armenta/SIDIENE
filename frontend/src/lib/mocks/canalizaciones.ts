import { mockStudents, delay, type Student } from '../mocks/tutores.ts';

export type EstadoCanalizacion =
  | 'REGISTRADA'
  | 'ASIGNADA'
  | 'EN_PROCESO'
  | 'ACUERDOS_ESTABLECIDOS'
  | 'ACUERDOS_CUMPLIDOS'
  | 'COMPLETADA'
  | 'CANCELADA';

export type Paso = {
  estado: EstadoCanalizacion;
  titulo: string;
  descripcion: string;
};

export const PASOS_CANALIZACION: Paso[] = [
  { estado: 'REGISTRADA',          titulo: 'Registrada',           descripcion: 'La canalización fue creada en el sistema.' },
  { estado: 'ASIGNADA',            titulo: 'Asignada',             descripcion: 'Se asignó al departamento y persona responsable.' },
  { estado: 'EN_PROCESO',          titulo: 'En proceso',           descripcion: 'El responsable está atendiendo el caso.' },
  { estado: 'ACUERDOS_ESTABLECIDOS', titulo: 'Acuerdos establecidos', descripcion: 'Se firmaron acuerdos con los involucrados.' },
  { estado: 'ACUERDOS_CUMPLIDOS',  titulo: 'Acuerdos cumplidos',   descripcion: 'Los acuerdos se cumplieron en su totalidad.' },
  { estado: 'COMPLETADA',          titulo: 'Completada',           descripcion: 'La canalización se cerró satisfactoriamente.' },
];

export type EventoTimeline = {
  fecha: string;
  titulo: string;
  descripcion: string;
  tipo: 'info' | 'success' | 'warning' | 'danger';
};

export type Canalizacion = {
  id_canalizacion: string;
  curp_estudiante: string;
  motivo: string;
  departamento: string;
  persona_recibe: string;
  fecha_creacion: string;
  fecha_ultima_actualizacion: string;
  estado: EstadoCanalizacion;
  acuerdos: { id: string; descripcion: string; cumplido: boolean }[];
  timeline: EventoTimeline[];
};

// --- Mock data ---
export const mockCanalizaciones: Canalizacion[] = [
  {
    id_canalizacion: 'CAN-2026-001',
    curp_estudiante: 'LORU080315HSRPRRA1',
    motivo: 'Portación de sustancias nocivas',
    departamento: 'Trabajo Social',
    persona_recibe: 'Patricia Ramírez Ruiz',
    fecha_creacion: '2026-02-10T09:30:00Z',
    fecha_ultima_actualizacion: '2026-02-20T14:15:00Z',
    estado: 'ACUERDOS_CUMPLIDOS',
    acuerdos: [
      { id: 'AC-01', descripcion: 'Asistencia a pláticas de prevención', cumplido: true },
      { id: 'AC-02', descripcion: 'Entrega de carta compromiso firmada', cumplido: true },
      { id: 'AC-03', descripcion: 'Seguimiento quincenal por 1 mes', cumplido: true },
    ],
    timeline: [
      { fecha: '2026-02-10T09:30:00Z', titulo: 'Canalización registrada', descripcion: 'Creada por el prefecto a partir de la incidencia INC-2026-001.', tipo: 'info' },
      { fecha: '2026-02-10T10:00:00Z', titulo: 'Asignada a Trabajo Social', descripcion: 'Responsable: Patricia Ramírez Ruiz.', tipo: 'info' },
      { fecha: '2026-02-12T11:00:00Z', titulo: 'En proceso', descripcion: 'Entrevista inicial con el estudiante y su tutor.', tipo: 'info' },
      { fecha: '2026-02-15T16:00:00Z', titulo: 'Acuerdos establecidos', descripcion: 'Se firmaron 3 acuerdos con los involucrados.', tipo: 'success' },
      { fecha: '2026-02-20T14:15:00Z', titulo: 'Acuerdos cumplidos', descripcion: 'Todos los acuerdos fueron verificados.', tipo: 'success' },
    ],
  },
  {
    id_canalizacion: 'CAN-2026-002',
    curp_estudiante: 'DOPT090721MSRMDRA2',
    motivo: 'Daño a las instalaciones de la institución',
    departamento: 'Trabajo Social',
    persona_recibe: 'Patricia Ramírez Ruiz',
    fecha_creacion: '2026-03-02T10:15:00Z',
    fecha_ultima_actualizacion: '2026-03-05T09:00:00Z',
    estado: 'EN_PROCESO',
    acuerdos: [
      { id: 'AC-01', descripcion: 'Reparación del daño en un plazo de 5 días', cumplido: false },
      { id: 'AC-02', descripcion: 'El tutor buscará al proveedor del vidrio', cumplido: false },
    ],
    timeline: [
      { fecha: '2026-03-02T10:15:00Z', titulo: 'Canalización registrada', descripcion: 'Creada a partir de la incidencia INC-2026-003.', tipo: 'info' },
      { fecha: '2026-03-02T10:30:00Z', titulo: 'Asignada a Trabajo Social', descripcion: 'Responsable: Patricia Ramírez Ruiz.', tipo: 'info' },
      { fecha: '2026-03-03T08:00:00Z', titulo: 'En proceso', descripcion: 'Se contactó al tutor para acordar la reparación.', tipo: 'info' },
      { fecha: '2026-03-05T09:00:00Z', titulo: 'Acuerdos establecidos', descripcion: 'Firmados 2 acuerdos con el tutor.', tipo: 'warning' },
    ],
  },
  {
    id_canalizacion: 'CAN-2026-003',
    curp_estudiante: 'TONE090508HSRRVRA4',
    motivo: 'Reincidencia en incidencias leves',
    departamento: 'Orientación Educativa',
    persona_recibe: 'Roberto Salas Medina',
    fecha_creacion: '2026-03-06T08:45:00Z',
    fecha_ultima_actualizacion: '2026-03-06T08:45:00Z',
    estado: 'REGISTRADA',
    acuerdos: [],
    timeline: [
      { fecha: '2026-03-06T08:45:00Z', titulo: 'Canalización registrada', descripcion: 'Creada a partir de la incidencia INC-2026-004.', tipo: 'info' },
    ],
  },
];

// --- API mock ---
export async function mockFetchCanalizaciones(filters: {
  grado?: string;
  grupo?: string;
  estado?: EstadoCanalizacion | '';
} = {}): Promise<Canalizacion[]> {
  await delay();
  return mockCanalizaciones.filter((c) => {
    if (filters.estado && c.estado !== filters.estado) return false;
    if (filters.grado || filters.grupo) {
      const s = mockStudents.find((st) => st.curp === c.curp_estudiante);
      if (!s) return false;
      if (filters.grado && s.grado !== filters.grado) return false;
      if (filters.grupo && s.grupo !== filters.grupo) return false;
    }
    return true;
  });
}

export async function mockFetchCanalizacionById(id: string): Promise<Canalizacion | null> {
  await delay();
  return mockCanalizaciones.find((c) => c.id_canalizacion === id) ?? null;
}

export async function mockCreateCanalizacion(data: {
  curp_estudiante: string;
  motivo: string;
  departamento: string;
  persona_recibe: string;
}): Promise<{ ok: true; canalizacion: Canalizacion }> {
  await delay();
  const id = `CAN-2026-${String(Math.floor(100 + Math.random() * 900))}`;
  const canalizacion: Canalizacion = {
    id_canalizacion: id,
    curp_estudiante: data.curp_estudiante,
    motivo: data.motivo,
    departamento: data.departamento,
    persona_recibe: data.persona_recibe,
    fecha_creacion: new Date().toISOString(),
    fecha_ultima_actualizacion: new Date().toISOString(),
    estado: 'REGISTRADA',
    acuerdos: [],
    timeline: [
      {
        fecha: new Date().toISOString(),
        titulo: 'Canalización registrada',
        descripcion: `Enviada a ${data.departamento} (${data.persona_recibe}).`,
        tipo: 'info',
      },
    ],
  };
  mockCanalizaciones.push(canalizacion);
  return { ok: true, canalizacion };
}

export function pasoActualIndex(estado: EstadoCanalizacion): number {
  if (estado === 'CANCELADA') return -1;
  const idx = PASOS_CANALIZACION.findIndex((p) => p.estado === estado);
  return idx >= 0 ? idx : 0;
}

export function colorEstado(estado: EstadoCanalizacion): {
  bg: string;
  text: string;
  label: string;
} {
  const map: Record<EstadoCanalizacion, { bg: string; text: string; label: string }> = {
    REGISTRADA:            { bg: 'bg-blue-100',    text: 'text-blue-700',    label: 'Registrada' },
    ASIGNADA:              { bg: 'bg-indigo-100',  text: 'text-indigo-700',  label: 'Asignada' },
    EN_PROCESO:            { bg: 'bg-amber-100',   text: 'text-amber-700',   label: 'En proceso' },
    ACUERDOS_ESTABLECIDOS: { bg: 'bg-orange-100',  text: 'text-orange-700',  label: 'Acuerdos establecidos' },
    ACUERDOS_CUMPLIDOS:    { bg: 'bg-emerald-100', text: 'text-emerald-700', label: 'Acuerdos cumplidos' },
    COMPLETADA:            { bg: 'bg-green-100',   text: 'text-green-700',   label: 'Completada' },
    CANCELADA:             { bg: 'bg-red-100',     text: 'text-red-700',     label: 'Cancelada' },
  };
  return map[estado];
}

export function nombreEstudiante(curp: string): string {
  const s = mockStudents.find((st) => st.curp === curp);
  if (!s) return 'Estudiante no encontrado';
  return `${s.nombres} ${s.apellidoPaterno} ${s.apellidoMaterno ?? ''}`.trim();
}

export function datosEstudiante(curp: string): Student | null {
  return mockStudents.find((s) => s.curp === curp) ?? null;
}