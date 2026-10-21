import { mockStudents, delay, type Student } from '../mocks/tutores.ts';

export type { Student };

export type Incidencia = {
  id_incidencia: number;
  curp_estudiante: string;
  motivo: string;
  descripcion: string;
  nivel_severidad: 'Leve' | 'Moderado' | 'Grave' | 'MuyGrave';
  fecha: string;
  estado: 'PENDIENTE' | 'VALIDADO';
};

export type Acuerdo = {
  id_acuerdo: string;
  descripcion: string;
  estatus: 'ABIERTO' | 'EN PROCESO' | 'COMPLETADO';
  fecha_creacion: string;
  id_incidencia: number;
};

export type Expediente = {
  id_expediente: string;
  id_estudiante: string;
  fecha_creacion: string;
  incidencias: (Incidencia & { acuerdos: Acuerdo[] })[];
};

// --- Data mock ---
const acuerdosMock: Acuerdo[] = [
  { id_acuerdo: 'AC-0001', descripcion: 'Reunión con tutor legal el próximo lunes.', estatus: 'ABIERTO', fecha_creacion: '2026-02-10T10:00:00Z', id_incidencia: 1 },
  { id_acuerdo: 'AC-0002', descripcion: 'Carta compromiso firmada por el estudiante.', estatus: 'COMPLETADO', fecha_creacion: '2026-02-12T09:30:00Z', id_incidencia: 1 },
  { id_acuerdo: 'AC-0003', descripcion: 'Canalización a trabajo social.', estatus: 'EN PROCESO', fecha_creacion: '2026-03-01T11:15:00Z', id_incidencia: 3 },
];

const incidenciasMock: Incidencia[] = [
  { id_incidencia: 1, curp_estudiante: 'LORU080315HSRPRRA1', motivo: 'Falta', descripcion: 'Faltó sin justificación el 3 de febrero.', nivel_severidad: 'Leve', fecha: '2026-02-03T08:00:00Z', estado: 'VALIDADO' },
  { id_incidencia: 2, curp_estudiante: 'LORU080315HSRPRRA1', motivo: 'Retardo', descripcion: 'Llegó 20 minutos tarde.', nivel_severidad: 'Leve', fecha: '2026-02-18T07:50:00Z', estado: 'VALIDADO' },
  { id_incidencia: 3, curp_estudiante: 'DOPT090721MSRMDRA2', motivo: 'Inasistencia', descripcion: 'Faltó durante tres días consecutivos.', nivel_severidad: 'Grave', fecha: '2026-03-01T08:00:00Z', estado: 'PENDIENTE' },
  { id_incidencia: 4, curp_estudiante: 'TONE090508HSRRVRA4', motivo: 'Falta', descripcion: 'Faltó a clase de matemáticas.', nivel_severidad: 'Moderado', fecha: '2026-03-04T08:00:00Z', estado: 'PENDIENTE' },
];

const expedientesMock: Expediente[] = [
  {
    id_expediente: 'EXP-2026-001',
    id_estudiante: 'LORU080315HSRPRRA1',
    fecha_creacion: '2026-02-01T08:00:00Z',
    incidencias: [
      { ...incidenciasMock[0], acuerdos: acuerdosMock.filter((a) => a.id_incidencia === 1) },
      { ...incidenciasMock[1], acuerdos: [] },
    ],
  },
  {
    id_expediente: 'EXP-2026-002',
    id_estudiante: 'DOPT090721MSRMDRA2',
    fecha_creacion: '2026-02-15T08:00:00Z',
    incidencias: [
      { ...incidenciasMock[2], acuerdos: acuerdosMock.filter((a) => a.id_incidencia === 3) },
    ],
  },
];

// --- API mock ---
export async function mockFetchStudents(grado: string, grupo: string): Promise<Student[]> {
  await delay();
  return mockStudents.filter((s) => s.grado === grado && s.grupo === grupo);
}

export async function mockFetchIncidenciasByStudent(curp: string): Promise<Incidencia[]> {
  await delay();
  return incidenciasMock.filter((i) => i.curp_estudiante === curp);
}

export async function mockFetchExpedienteByStudent(curp: string): Promise<Expediente | null> {
  await delay();
  return expedientesMock.find((e) => e.id_estudiante === curp) ?? null;
}

export async function mockStudentsWithExpediente(grado: string, grupo: string) {
  await delay();
  const base = mockStudents.filter((s) => s.grado === grado && s.grupo === grupo);
  return base.map((s) => ({
    ...s,
    expediente_count: expedientesMock.find((e) => e.id_estudiante === s.curp)?.incidencias.length ?? 0,
  }));
}

// NUEVO: crear incidencia que auto-genera expediente
export async function mockCreateIncidencia(data: {
  curp_estudiante: string;
  motivo: string;
  descripcion: string;
  nivel_severidad: Incidencia['nivel_severidad'];
  anioInicio: number;
  anioFin: number;
  taller: Taller;
}): Promise<{ ok: true; incidencia: Incidencia; folioExpediente: string }> {
  await delay();

  const idIncidencia = Math.floor(1000 + Math.random() * 9000);
  const incidencia: Incidencia = {
    id_incidencia: idIncidencia,
    curp_estudiante: data.curp_estudiante,
    motivo: data.motivo,
    descripcion: data.descripcion,
    nivel_severidad: data.nivel_severidad,
    fecha: new Date().toISOString(),
    estado: 'PENDIENTE',
  };
  incidenciasMock.push(incidencia);

  // Buscar o crear expediente
  let expediente = expedientesMock.find((e) => e.id_estudiante === data.curp_estudiante);
  let folio: string;

  if (!expediente) {
    folio = generarFolioExpediente(data.curp_estudiante, data.anioInicio, data.anioFin, data.taller);
    expediente = {
      id_expediente: folio,
      id_estudiante: data.curp_estudiante,
      fecha_creacion: new Date().toISOString(),
      incidencias: [],
    };
    expedientesMock.push(expediente);
  } else {
    folio = expediente.id_expediente;
  }

  expediente.incidencias.push({ ...incidencia, acuerdos: [] });

  return { ok: true, incidencia, folioExpediente: folio };
}

export async function mockCreateAcuerdo(idIncidencia: number, data: { descripcion: string; estatus: Acuerdo['estatus'] }): Promise<{ ok: true; acuerdo: Acuerdo }> {
  await delay();
  const acuerdo: Acuerdo = {
    id_acuerdo: `AC-${String(Math.floor(1000 + Math.random() * 9000))}`,
    descripcion: data.descripcion,
    estatus: data.estatus,
    fecha_creacion: new Date().toISOString(),
    id_incidencia: idIncidencia,
  };
  acuerdosMock.push(acuerdo);
  // Si querés que aparezca en el expediente, acá habría que asociarlo. Para el mock basta con guardar.
  return { ok: true, acuerdo };
}

export async function mockExportExpedientePDF(curp: string): Promise<{ ok: true; nombre: string }> {
  await delay(1200);
  if (Math.random() < 0.85) {
    return { ok: true, nombre: `expediente_${curp}.pdf` };
  }
  throw new Error('No se pudo generar el PDF. Intenta de nuevo.');
}

// src/lib/mocks/expedientes.ts

export const TALLERES = {
  'Informática':            'INF',
  'Industria del Vestido':  'IND',
  'Electrónica':            'ELE',
  'Carpintería':            'CAR',
  'Soldadura':              'SOL',
  'Ofimática':              'OFI',
} as const;

export type Taller = keyof typeof TALLERES;

/**
 * Genera un folio único de expediente.
 * @param curp CURP del estudiante (18 chars)
 * @param anioInicio año de ingreso (ej. 2024)
 * @param anioFin año de egreso (ej. 2027)
 * @param taller nombre del taller
 */
export function generarFolioExpediente(
  curp: string,
  anioInicio: number,
  anioFin: number,
  taller: Taller
): string {
  const prefijo = curp.slice(0, 4).toUpperCase();
  const generacion = `${String(anioInicio).slice(-2)}${String(anioFin).slice(-2)}`; // "2427"
  const codTaller = TALLERES[taller];
  const aleatorio = Array.from({ length: 3 }, () => {
    const chars = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789';
    return chars[Math.floor(Math.random() * chars.length)];
  }).join('');
  return `${prefijo}${generacion}${codTaller}${aleatorio}`;
}

// Validación por si querés verificar formato
export const FOLIO_REGEX = /^[A-Z]{4}\d{4}[A-Z]{3}[A-Z0-9]{3}$/;