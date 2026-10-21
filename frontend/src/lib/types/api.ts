export type Rol = 'DIRECTIVO' | 'PREFECTO' | 'DOCENTE' | 'TRABAJADOR_SOCIAL';

export interface ApiResponse<T> {
  success: boolean;
  data: T;
  message?: string;
}

export interface ApiErrorResponse {
  success: false;
  message: string;
  errors?: Record<string, string[]>;
  status?: number;
}

export interface LoginResponse {
  token: string;
  curp: string;
  nombreCompleto: string;
  rol: Rol;
  expira: string;
}

export interface Estudiante {
  curp: string;
  nombres: string;
  apellidoPaterno: string;
  apellidoMaterno?: string;
  grado: string;
  grupo: string;
  estado: string;
  anioInicio: number;
  anioFin: number;
  taller: string;
  fechaIngreso: string;
}

export interface MotivoIncidencia {
  id: number;
  codigo: string;
  descripcion: string;
  categoria: string;
  nivelSeveridad: NivelSeveridad;
}

export interface Incidencia {
  id: number;
  folio: string;
  estudianteCurp: string;
  motivoId: number;
  motivoDescripcion: string;
  motivoCodigo: string;
  motivoCategoria: string;
  descripcion: string;
  nivelSeveridad: NivelSeveridad;
  estado: string;
  personalRegistro: string;
  fecha: string;
  folioExpediente?: string;
  acuerdos: Acuerdo[];
}

export interface Acuerdo {
  id: number;
  descripcion: string;
  estatus: 'ABIERTO' | 'EN_PROCESO' | 'COMPLETADO';
  fechaCreacion: string;
}

export type RolPersonal = 'DIRECTIVO' | 'PREFECTO' | 'DOCENTE' | 'TRABAJADOR_SOCIAL';
export type EstadoPersonal = 'ACTIVO' | 'INACTIVO' | 'JUBILADO';

export interface Personal {
  curp: string;
  nombres: string;
  apellidoPaterno: string;
  apellidoMaterno?: string;
  telefono: string;
  correo: string;
  rol: RolPersonal;
  estado: EstadoPersonal;
  fechaIngreso: string;
  ultimoLogin?: string;
}

export type NivelSeveridad = 'Leve' | 'Moderado' | 'Grave' | 'MuyGrave';
export type EstadoIncidencia = 'PENDIENTE' | 'VALIDADO';

export interface MotivoIncidencia {
  id: number;
  codigo: string;
  descripcion: string;
  categoria: string;
  nivelSeveridad: NivelSeveridad;
}

export interface Incidencia {
  id: number;
  estudianteCurp: string;
  motivoId: number;
  motivoDescripcion: string;
  motivoCodigo: string;
  motivoCategoria: string;
  descripcion: string;
  nivelSeveridad: NivelSeveridad;
  estado: EstadoIncidencia;
  personalRegistro: string;
  fecha: string;
  folioExpediente?: string;
  acuerdos: Acuerdo[];
}

export interface Acuerdo {
  id: number;
  descripcion: string;
  estatus: 'ABIERTO' | 'EN_PROCESO' | 'COMPLETADO';
  fechaCreacion: string;
}

export interface CrearIncidenciaDto {
  estudianteCurp: string;
  motivoId: number;
  descripcion: string;
  nivelSeveridad: NivelSeveridad;
  personalRegistro: string;
}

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
  parentesco: string;
  estudiantes: string[];   // CURPs de estudiantes a cargo
}

export interface CrearTutorDto {
  curp: string;
  nombres: string;
  apellidoPaterno: string;
  apellidoMaterno?: string;
  telefono: string;
  email?: string;
  parentescoId: number;
  estudiantes: string[];
}

export interface ActualizarTutorDto {
  nombres: string;
  apellidoPaterno: string;
  apellidoMaterno?: string;
  telefono: string;
  email?: string;
  parentescoId: number;
  estudiantes: string[];
}

export type EstadoCanalizacion =
  | 'REGISTRADA'
  | 'ASIGNADA'
  | 'EN_PROCESO'
  | 'ACUERDOS_ESTABLECIDOS'
  | 'ACUERDOS_CUMPLIDOS'
  | 'COMPLETADA'
  | 'CANCELADA';

export interface Canalizacion {
  folio: string;
  estudianteCurp: string;
  estudianteNombre: string;
  motivo: string;
  departamento: string;
  personaRecibe: string;
  estado: EstadoCanalizacion;
  fechaCreacion: string;
  fechaUltimaActualizacion: string;
  timeline: EventoCanalizacion[];
}

export interface EventoCanalizacion {
  id: number;
  titulo: string;
  descripcion: string;
  tipo: 'info' | 'success' | 'warning' | 'danger';
  fecha: string;
}

export interface CrearCanalizacionDto {
  estudianteCurp: string;
  motivo: string;
  departamento: string;
  personaRecibe: string;
}

export interface AgregarEventoDto {
  titulo: string;
  descripcion: string;
  tipo: 'info' | 'success' | 'warning' | 'danger';
}

export interface Expediente {
  folio: string;
  estudianteCurp: string;
  estudianteNombre: string;
  grado: string;
  grupo: string;
  fechaCreacion: string;
  totalIncidencias: number;
}

export interface ExpedienteDetalle {
  folio: string;
  estudianteCurp: string;
  estudianteNombre: string;
  grado: string;
  grupo: string;
  fechaCreacion: string;
  incidencias: Incidencia[];
}