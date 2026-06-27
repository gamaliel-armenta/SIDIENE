export interface Acuerdo {
  id: number;               // antes id_acuerdo
  descripcion: string;
  fechaCreacion: string;    // antes fecha_creacion
  estatus: 'ABIERTO' | 'EN PROCESO' | 'COMPLETADO';
  idIncidencia: number;     // antes id_incidencia
}

export interface Incidencia {
  id_incidencia: number;
  motivo: string;
  fecha: string;
  descripcion: string;
  nivelSeveridad: string;
  acuerdos: Acuerdo[];
}

export interface Expediente {
  id: number;               // antes id_expediente
  idEstudiante: string;     // antes id_estudiante
  fechaCreacion: string;    // antes fecha_creacion
  estudiante?: {
    curp: string;
    nombres: string;
    apellidoPaterno: string;
    apellidoMaterno: string;
    grado: string;
    grupo: string;
  };
  incidencias: Incidencia[];
}
export interface CreateExpedienteDto {
  id_estudiante: string;
}

export interface AddAcuerdoDto {
  descripcion: string;
  estatus: 'ABIERTO' | 'EN PROCESO' | 'COMPLETADO';
}