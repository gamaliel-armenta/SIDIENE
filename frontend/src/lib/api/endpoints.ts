import type { Personal, RolPersonal, EstadoPersonal } from '../../lib/types/api.ts';
import { apiFetch } from './client.ts';
import type {
	ApiResponse,
	Estudiante,
	Incidencia,
	MotivoIncidencia,
	LoginResponse,
	Rol,
	Canalizacion,
	Acuerdo,
	Tutor,
	CrearIncidenciaDto,
	Parentesco,
	CrearTutorDto,
	ActualizarTutorDto,
	EstadoCanalizacion,
	EventoCanalizacion,
	AgregarEventoDto,
	CrearCanalizacionDto,
	Expediente,
	ExpedienteDetalle
} from '../types/api.ts';

// ===== AUTH =====
export const authApi = {
	login: (curp: string, password: string) =>
		apiFetch('/auth/login', {
			method: 'POST',
			body: JSON.stringify({ curp, password })
		}),

	verificar2FA: (curp: string, codigo: string) =>
		apiFetch('/auth/2fa/verificar', {
			method: 'POST',
			body: JSON.stringify({ curp, codigo })
		}),

	reenviar2FA: (curp: string) =>
		apiFetch('/auth/2fa/reenviar', {
			method: 'POST',
			body: JSON.stringify({ curp })
		}),

	solicitarRecuperacion: (correo: string) =>
		apiFetch('/auth/recuperacion/solicitar', {
			method: 'POST',
			body: JSON.stringify({ correo })
		}),

	confirmarRecuperacion: (data: { correo: string; codigo: string; nuevaPassword: string }) =>
		apiFetch('/auth/recuperacion/confirmar', {
			method: 'POST',
			body: JSON.stringify(data)
		}),

	// 👇 ESTE ES EL QUE FALTA
	cambiarPassword: (passwordActual: string, passwordNueva: string) =>
		apiFetch('/auth/cambiar-password', {
			method: 'POST',
			body: JSON.stringify({ passwordActual, passwordNueva })
		}),

	me: () => apiFetch('/auth/me')
};

// ===== ESTUDIANTES =====
export const estudiantesApi = {
	listar: (filtros: { grado?: string; grupo?: string; searchQuery?: string } = {}) => {
		const q = new URLSearchParams(
			Object.entries(filtros).filter(([, v]) => v) as [string, string][]
		).toString();
		return apiFetch<ApiResponse<Estudiante[]>>(`/students${q ? `?${q}` : ''}`);
	},

	obtener: (curp: string) => apiFetch<ApiResponse<Estudiante>>(`/students/${curp}`),

	crear: (data: {
		curp: string;
		nombres: string;
		apellidoPaterno: string;
		apellidoMaterno?: string;
		grado: string;
		grupo: string;
		anioInicio: number;
		anioFin: number;
		tecnologia: string;
	}) =>
		apiFetch<ApiResponse<Estudiante>>('/students', {
			method: 'POST',
			body: JSON.stringify(data)
		}),

	actualizar: (
		curp: string,
		data: {
			nombres: string;
			apellidoPaterno: string;
			apellidoMaterno?: string;
			grado: string;
			grupo: string;
			tecnologia: string;
			estado: string;
		}
	) =>
		apiFetch<ApiResponse<Estudiante>>(`/students/${curp}`, {
			method: 'PUT',
			body: JSON.stringify(data)
		}),

	cambiarEstado: (curp: string, nuevoEstado: string) =>
		apiFetch<ApiResponse<Estudiante>>(`/students/${curp}/estado`, {
			method: 'PATCH',
			body: JSON.stringify({ nuevoEstado })
		}),

	eliminar: (curp: string) =>
		apiFetch<ApiResponse<null>>(`/students/${curp}`, { method: 'DELETE' }),

	descargarListaPdf: async (curps: string[]) => {
		const blob = await apiFetch<Blob>('/students/pdf-lista', {
			method: 'POST',
			body: JSON.stringify({ curps })
		});
		const url = URL.createObjectURL(blob);
		const a = document.createElement('a');
		a.href = url;
		a.download = `estudiantes_${new Date().toISOString().slice(0, 10)}.pdf`;
		a.click();
		URL.revokeObjectURL(url);
	}
};

// ===== PDFs =====
export const pdfApi = {
	descargarIncidencia: (folio: string) =>
		apiFetch<Blob>(`/incidencias/folio/${folio}/pdf`).then((blob) =>
			descargarBlob(blob, `incidencia_${folio}.pdf`)
		),

	descargarCanalizacion: (folio: string) =>
		apiFetch<Blob>(`/canalizaciones/${folio}/pdf`).then((blob) =>
			descargarBlob(blob, `canalizacion_${folio}.pdf`)
		),

	// ⬇️ deja esta por compatibilidad si alguien la usa
	descargarExpediente: (folio: string) =>
		apiFetch<Blob>(`/expedientes/${folio}/pdf`).then((blob) =>
			descargarBlob(blob, `expediente_${folio}.pdf`)
		)
};

function descargarBlob(blob: Blob, nombre: string) {
	const url = URL.createObjectURL(blob);
	const a = document.createElement('a');
	a.href = url;
	a.download = nombre;
	a.click();
	URL.revokeObjectURL(url);
}

// ===== PERSONAL =====
export const personalApi = {
	listar: (filtros: { rol?: string; estado?: string; searchQuery?: string } = {}) => {
		const q = new URLSearchParams(
			Object.entries(filtros).filter(([, v]) => v) as [string, string][]
		).toString();
		return apiFetch<ApiResponse<Personal[]>>(`/personal${q ? `?${q}` : ''}`);
	},

	obtener: (curp: string) => apiFetch<ApiResponse<Personal>>(`/personal/${curp}`),

	crear: (data: {
		curp: string;
		nombres: string;
		apellidoPaterno: string;
		apellidoMaterno?: string;
		telefono: string;
		correo: string;
		rol: RolPersonal;
		password: string;
	}) =>
		apiFetch<ApiResponse<Personal>>('/personal', {
			method: 'POST',
			body: JSON.stringify(data)
		}),

	actualizar: (
		curp: string,
		data: {
			nombres: string;
			apellidoPaterno: string;
			apellidoMaterno?: string;
			telefono: string;
			correo: string;
			rol: RolPersonal;
			estado: EstadoPersonal;
		}
	) =>
		apiFetch<ApiResponse<Personal>>(`/personal/${curp}`, {
			method: 'PUT',
			body: JSON.stringify(data)
		}),

	cambiarEstado: (curp: string, nuevoEstado: EstadoPersonal) =>
		apiFetch<ApiResponse<Personal>>(`/personal/${curp}/estado`, {
			method: 'PATCH',
			body: JSON.stringify({ nuevoEstado })
		}),

	eliminar: (curp: string) =>
		apiFetch<ApiResponse<null>>(`/personal/${curp}`, { method: 'DELETE' }),

	descargarListaPdf: async (curps: string[]) => {
		const blob = await apiFetch<Blob>('/personal/pdf-lista', {
			method: 'POST',
			body: JSON.stringify({ curps })
		});
		const url = URL.createObjectURL(blob);
		const a = document.createElement('a');
		a.href = url;
		a.download = `personal_${new Date().toISOString().slice(0, 10)}.pdf`;
		a.click();
		URL.revokeObjectURL(url);
	}
};

// ===== INCIDENCIAS =====
export const incidenciasApi = {
	listar: (filtros: { curp?: string; estado?: string; severidad?: string } = {}) => {
		const q = new URLSearchParams(
			Object.entries(filtros).filter(([, v]) => v) as [string, string][]
		).toString();
		return apiFetch<ApiResponse<Incidencia[]>>(`/incidencias${q ? `?${q}` : ''}`);
	},

	obtener: (id: number) => apiFetch<ApiResponse<Incidencia>>(`/incidencias/${id}`),

	porEstudiante: (curp: string) =>
		apiFetch<ApiResponse<Incidencia[]>>(`/incidencias/student/${curp}`),

	crear: (data: CrearIncidenciaDto) =>
		apiFetch<ApiResponse<Incidencia>>('/incidencias', {
			method: 'POST',
			body: JSON.stringify(data)
		}),

	validar: (id: number) =>
		apiFetch<ApiResponse<Incidencia>>(`/incidencias/${id}/validar`, { method: 'PATCH' }),

	agregarAcuerdo: (id: number, data: { descripcion: string; estatus: string }) =>
		apiFetch<ApiResponse<Acuerdo>>(`/incidencias/${id}/acuerdos`, {
			method: 'POST',
			body: JSON.stringify(data)
		}),

	catalogos: () => apiFetch<ApiResponse<MotivoIncidencia[]>>('/incidencias/catalogos'),

	obtenerPorFolio: (folio: string) =>
		apiFetch<ApiResponse<Incidencia>>(`/incidencias/folio/${folio}`),

	descargarListaPdf: async (folios: string[]) => {
		const blob = await apiFetch<Blob>('/incidencias/pdf-lista', {
			method: 'POST',
			body: JSON.stringify({ folios })
		});
		const url = URL.createObjectURL(blob);
		const a = document.createElement('a');
		a.href = url;
		a.download = `incidencias_${new Date().toISOString().slice(0, 10)}.pdf`;
		a.click();
		URL.revokeObjectURL(url);
	}
};

// ===== TUTORES =====
export const tutoresApi = {
	listar: (searchQuery?: string) => {
		const q = searchQuery ? `?searchQuery=${encodeURIComponent(searchQuery)}` : '';
		return apiFetch<ApiResponse<Tutor[]>>(`/tutor${q}`);
	},

	obtener: (curp: string) => apiFetch<ApiResponse<Tutor>>(`/tutor/${curp}`),

	porEstudiante: (estudianteCurp: string) =>
		apiFetch<ApiResponse<Tutor[]>>(`/tutor/student/${estudianteCurp}`),

	estudiantesDeTutor: (curp: string) => apiFetch<ApiResponse<string[]>>(`/tutor/${curp}/students`),

	parentescos: () => apiFetch<ApiResponse<Parentesco[]>>('/tutor/parentescos'),

	crear: (data: CrearTutorDto) =>
		apiFetch<ApiResponse<Tutor>>('/tutor', {
			method: 'POST',
			body: JSON.stringify(data)
		}),

	actualizar: (curp: string, data: ActualizarTutorDto) =>
		apiFetch<ApiResponse<Tutor>>(`/tutor/${curp}`, {
			method: 'PUT',
			body: JSON.stringify(data)
		}),

	eliminar: (curp: string) => apiFetch<ApiResponse<null>>(`/tutor/${curp}`, { method: 'DELETE' }),

	// ===== TUTORES =====
	descargarListaPdf: async (curps: string[]) => {
		const blob = await apiFetch<Blob>('/tutor/pdf-lista', {
			method: 'POST',
			body: JSON.stringify({ curps })
		});
		const url = URL.createObjectURL(blob);
		const a = document.createElement('a');
		a.href = url;
		a.download = `tutores_${new Date().toISOString().slice(0, 10)}.pdf`;
		a.click();
		URL.revokeObjectURL(url);
	}
};

// ===== CANALIZACIONES =====
export const canalizacionesApi = {
	listar: (filtros: { grado?: string; grupo?: string; estado?: string } = {}) => {
		const q = new URLSearchParams(
			Object.entries(filtros).filter(([, v]) => v) as [string, string][]
		).toString();
		return apiFetch<ApiResponse<Canalizacion[]>>(`/canalizaciones${q ? `?${q}` : ''}`);
	},

	obtener: (folio: string) => apiFetch<ApiResponse<Canalizacion>>(`/canalizaciones/${folio}`),

	porEstudiante: (curp: string) =>
		apiFetch<ApiResponse<Canalizacion[]>>(`/canalizaciones/student/${curp}`),

	crear: (data: CrearCanalizacionDto) =>
		apiFetch<ApiResponse<Canalizacion>>('/canalizaciones', {
			method: 'POST',
			body: JSON.stringify(data)
		}),

	avanzarEstado: (folio: string, nuevoEstado: EstadoCanalizacion) =>
		apiFetch<ApiResponse<Canalizacion>>(`/canalizaciones/${folio}/estado`, {
			method: 'PATCH',
			body: JSON.stringify({ nuevoEstado })
		}),

	agregarEvento: (folio: string, data: AgregarEventoDto) =>
		apiFetch<ApiResponse<EventoCanalizacion>>(`/canalizaciones/${folio}/eventos`, {
			method: 'POST',
			body: JSON.stringify(data)
		}),

	// ===== CANALIZACIONES =====
	descargarListaPdf: async (folios: string[]) => {
		const blob = await apiFetch<Blob>('/canalizaciones/pdf-lista', {
			method: 'POST',
			body: JSON.stringify({ folios })
		});
		const url = URL.createObjectURL(blob);
		const a = document.createElement('a');
		a.href = url;
		a.download = `canalizaciones_${new Date().toISOString().slice(0, 10)}.pdf`;
		a.click();
		URL.revokeObjectURL(url);
	}
};

// ===== EXPEDIENTES =====
export const expedientesApi = {
	listar: (filtros: { grado?: string; grupo?: string } = {}) => {
		const q = new URLSearchParams(
			Object.entries(filtros).filter(([, v]) => v) as [string, string][]
		).toString();
		return apiFetch<ApiResponse<Expediente[]>>(`/expedientes${q ? `?${q}` : ''}`);
	},

	porFolio: (folio: string) => apiFetch<ApiResponse<ExpedienteDetalle>>(`/expedientes/${folio}`),

	porEstudiante: (curp: string) =>
		apiFetch<ApiResponse<ExpedienteDetalle>>(`/expedientes/student/${curp}`),

	descargarPdf: async (folio: string) => {
		const blob = await apiFetch<Blob>(`/expedientes/${folio}/pdf`);
		const url = URL.createObjectURL(blob);
		const a = document.createElement('a');
		a.href = url;
		a.download = `expediente_${folio}_${new Date().toISOString().slice(0, 10)}.pdf`;
		a.click();
		URL.revokeObjectURL(url);
	},

	descargarListaPdf: async (folios: string[]) => {
		const blob = await apiFetch<Blob>('/expedientes/pdf-lista', {
			method: 'POST',
			body: JSON.stringify({ folios })
		});
		const url = URL.createObjectURL(blob);
		const a = document.createElement('a');
		a.href = url;
		a.download = `expedientes_${new Date().toISOString().slice(0, 10)}.pdf`;
		a.click();
		URL.revokeObjectURL(url);
	}
};

// ===== VERIFICACIÓN PÚBLICA =====
export const verificacionApi = {
	verificar: (codigo: string) =>
		apiFetch<
			ApiResponse<{
				codigo: string;
				tipo: 'INCIDENCIA' | 'CANALIZACION' | 'EXPEDIENTE';
				folio: string;
				fechaEmision: string;
				estado: string;
				estudianteNombre: string;
				estudianteCurp: string;
			}>
		>(`/verificacion/${codigo}`, { skipAuth: true })
};
