import type { RolPersonal, EstadoPersonal } from '../../lib/types/api.ts';

export const ROL_LABELS: Record<RolPersonal, string> = {
  DIRECTIVO: 'Directivo',
  PREFECTO: 'Prefecto',
  DOCENTE: 'Docente',
  TRABAJADOR_SOCIAL: 'Trabajador Social',
};

export const ESTADO_LABELS: Record<EstadoPersonal, string> = {
  ACTIVO: 'Activo',
  INACTIVO: 'Inactivo',
  JUBILADO: 'Jubilado',
};

export const FUNCIONES_POR_ROL: Record<RolPersonal, { titulo: string; descripcion: string; icono: 'bell' | 'file' | 'shield' }[]> = {
  DIRECTIVO: [
    {
      titulo: 'Presidir el Consejo Técnico Escolar',
      descripcion: 'Dirige las sesiones del CTE, da seguimiento a los acuerdos y encabeza la planeación escolar para la mejora continua (Art. 33 y 45).',
      icono: 'shield',
    },
    {
      titulo: 'Garantizar derechos humanos y convivencia pacífica',
      descripcion: 'Asegura el respeto a la diversidad, la inclusión y una cultura de paz mediante acuerdos de convivencia y mecanismos alternativos de solución de conflictos (Art. 33-C).',
      icono: 'shield',
    },
    {
      titulo: 'Coordinar seguridad escolar y protección civil',
      descripcion: 'Establece protocolos de entrada, permanencia y salida; supervisa instalaciones y atiende dictámenes del Comité de Protección Civil (Art. 33-D).',
      icono: 'shield',
    },
    {
      titulo: 'Supervisar la práctica docente',
      descripcion: 'Realiza visitas de observación, asesora al personal docente y verifica el cumplimiento del plan y programas vigentes (Art. 33-A).',
      icono: 'file',
    },
    {
      titulo: 'Aplicar medidas formativas y protocolos',
      descripcion: 'Da inicio a la investigación preliminar, emite medidas de seguridad y notifica a las instancias competentes en casos graves o muy graves (Art. 124-126).',
      icono: 'shield',
    },
  ],
  PREFECTO: [
    {
      titulo: 'Facilitar el diálogo y la mediación escolar',
      descripcion: 'Acompaña procesos de diálogo y mediación entre las partes en conflicto, como parte del Comité de Convivencia Escolar (Art. 78-II).',
      icono: 'shield',
    },
    {
      titulo: 'Velar por la seguridad del alumnado',
      descripcion: 'Cuida la integridad física y emocional del alumnado durante clases, receso, entradas y salidas del plantel (Art. 37-V).',
      icono: 'shield',
    },
    {
      titulo: 'Aplicar protocolos de seguridad escolar',
      descripcion: 'Conoce y aplica los protocolos derivados de la Ley de Seguridad Escolar y de la Ley para la Prevención, Atención y Erradicación de la Violencia Escolar (Art. 37-VI).',
      icono: 'bell',
    },
    {
      titulo: 'Denunciar hechos probablemente delictivos',
      descripcion: 'Informa a la autoridad competente, incluso de forma anónima, cualquier hecho que pueda constituir un delito (Art. 37-VIII).',
      icono: 'bell',
    },
  ],
  DOCENTE: [
    {
      titulo: 'Planear el proceso de enseñanza-aprendizaje',
      descripcion: 'Diseña sus labores educativas conforme a los procesos de desarrollo de aprendizaje y al plan y programas vigentes (Art. 36-I y V).',
      icono: 'file',
    },
    {
      titulo: 'Integrar el expediente de incidencias',
      descripcion: 'Documenta las incidencias del desarrollo escolar del alumnado y registra hechos, intervenciones y compromisos conforme al procedimiento (Art. 36-XVII y 122).',
      icono: 'file',
    },
    {
      titulo: 'Fomentar valores y respeto a la diversidad',
      descripcion: 'Promueve actitudes cívicas y de respeto a la diversidad, evitando cualquier forma de discriminación dentro y fuera del Centro Escolar (Art. 36-VIII).',
      icono: 'shield',
    },
    {
      titulo: 'Velar por la seguridad física y emocional',
      descripcion: 'Abstiene de todo maltrato físico o psicológico y cuida la integridad del alumnado bajo su cargo (Art. 36-XI y XII).',
      icono: 'shield',
    },
    {
      titulo: 'Realizar guardias escolares',
      descripcion: 'Participa en guardias de entrada, salida y receso según la asignación de la Dirección (Art. 36-XXII).',
      icono: 'bell',
    },
  ],
  TRABAJADOR_SOCIAL: [
    {
      titulo: 'Atender casos de violencia escolar',
      descripcion: 'Acompaña el seguimiento de denuncias de acoso, maltrato y violencia escolar en coordinación con la Dirección y el CCE (Art. 80).',
      icono: 'bell',
    },
    {
      titulo: 'Facilitar la mediación escolar',
      descripcion: 'Como Secretaría del Comité de Convivencia Escolar, facilita procesos de diálogo y mediación entre las partes (Art. 78-II).',
      icono: 'shield',
    },
    {
      titulo: 'Canalizar a servicios especializados',
      descripcion: 'Facilita a la autoridad educativa la canalización de víctimas a asesoría psicológica, apoyo legal y atención médica (Art. 79-IV-b).',
      icono: 'bell',
    },
    {
      titulo: 'Documentar evidencias y acuerdos',
      descripcion: 'Registra en el expediente la descripción de los hechos, intervenciones, compromisos y medidas implementadas, guardando confidencialidad (Art. 122-123).',
      icono: 'file',
    },
    {
      titulo: 'Promover la denuncia responsable',
      descripcion: 'Difunde los canales institucionales para que víctimas o testigos denuncien situaciones de violencia, acoso u hostigamiento (Art. 79-IV-a).',
      icono: 'bell',
    },
  ],
};