<script lang="ts">
	import { onMount } from 'svelte';
	import { goto } from '$app/navigation';
	import { Button, buttonVariants } from '$lib/components/ui/button/index.js';
	import { Input } from '$lib/components/ui/input/index.js';
	import { Label } from '$lib/components/ui/label/index.js';
	import { Textarea } from '$lib/components/ui/textarea/index.js';
	import * as Select from '$lib/components/ui/select/index.js';
	import * as Dialog from '$lib/components/ui/dialog/index.js';
	import * as Alert from '$lib/components/ui/alert/index.js';
	import { Badge } from '$lib/components/ui/badge/index.js';
	import {
		Loader2, Search, Send, CheckCircle2, XCircle, AlertTriangle,
		Info, User, Building2, FileText, UserCircle, GraduationCap,
		IdCard, Tag, Send as SendIcon, Pencil,
	} from '@lucide/svelte/icons';
	import StudentSearchModal from '$lib/components/tutores/StudentSearchModal.svelte';
	import {
		canalizacionesApi,
		estudiantesApi,
		incidenciasApi,
		personalApi,
	} from '../../../../lib/api/endpoints.ts';
	import { ApiError } from '../../../../lib/api/errors.ts';
	import { SEVERIDAD_BADGE } from '../../../../lib/utils/incidencias.ts';
	import type { Estudiante, Incidencia, Personal } from '../../../../lib/types/api.ts';

	// ============================================================
	// Catálogo de departamentos
	// Representan la estructura real de la escuela (no son mock)
	// Si quieres que vengan del backend, necesitas un endpoint
	// /api/canalizaciones/departamentos
	// ============================================================
	const departamentos = [
		'Trabajo Social',
		'Orientación Educativa',
		'Psicología',
		'Prefectura',
		'Dirección'
	];

	// Mapeo rol → departamento
	// Ajusta esto según cómo organices a tu personal
	const rolADepartamento: Record<string, string> = {
		TRABAJADOR_SOCIAL: 'Trabajo Social',
		PREFECTO: 'Prefectura',
		DIRECTIVO: 'Dirección',
		// Orientación Educativa y Psicología no tienen rol propio,
		// se llenarían manualmente si agregas esos roles
	};

	// ============================================================
	// Personal (responsables) — cargado del backend
	// ============================================================
	let personal = $state<Personal[]>([]);
	let cargandoPersonal = $state(true);

	onMount(async () => {
		try {
			const res = await personalApi.listar({ estado: 'ACTIVO' });
			personal = res.data ?? [];
		} catch {
			personal = [];
		} finally {
			cargandoPersonal = false;
		}
	});

	// Responsables agrupados por departamento
	const responsablesPorDepto = $derived.by(() => {
		const map: Record<string, string[]> = {};

		for (const p of personal) {
			const depto = rolADepartamento[p.rol];
			if (!depto) continue;

			const nombre = `${p.nombres} ${p.apellidoPaterno} ${p.apellidoMaterno ?? ''}`.trim();
			(map[depto] ||= []).push(nombre);
		}

		return map;
	});

	// ============================================================
	// Búsqueda de estudiante
	// ============================================================
	let grado = $state('');
	let grupo = $state('');
	let estudiantesFiltrados = $state<Estudiante[]>([]);
	let curpSeleccionada = $state('');
	let buscando = $state(false);
	let modalBusqueda = $state(false);

	// ============================================================
	// Incidencias del estudiante
	// ============================================================
	let incidencias = $state<Incidencia[]>([]);
	let cargandoIncidencias = $state(false);
	let incidenciaSeleccionada = $state<Incidencia | null>(null);

	// Estado del modal de incidencias
	let modalIncidencias = $state(false);
	let busquedaIncidencia = $state('');

	// ============================================================
	// Formulario
	// ============================================================
	let descripcion = $state('');
	let departamento = $state('');
	let personaRecibe = $state('');

	// ============================================================
	// Envío y errores
	// ============================================================
	let enviando = $state(false);
	let errorValidacion = $state('');
	let dialogConfirm = $state(false);
	let dialogSuccess = $state(false);
	let dialogError = $state(false);
	let mensajeError = $state('');
	let folioCreado = $state('');
	let datosPendientes = $state<any>(null);

	// ============================================================
	// Derivados
	// ============================================================
	const estSeleccionado = $derived.by<Estudiante | null>(() => {
		const curp = curpSeleccionada;
		if (!curp) return null;
		return estudiantesFiltrados.find((e) => e.curp === curp) ?? null;
	});

	const inicialesEstudiante = $derived(
		estSeleccionado
			? `${estSeleccionado.nombres?.[0] ?? ''}${estSeleccionado.apellidoPaterno?.[0] ?? ''}`.toUpperCase()
			: '?'
	);

	const nombreEstudianteSeleccionado = $derived.by(() => {
		const estudiante = estSeleccionado;
		if (!estudiante) return 'Seleccionar';
		return `${estudiante.nombres ?? ''} ${estudiante.apellidoPaterno ?? ''}`.trim() || 'Seleccionar';
	});

	const responsablesDisponibles = $derived(
		departamento ? (responsablesPorDepto[departamento] ?? []) : []
	);

	const pasosCompletados = $derived.by(() => {
		let c = 0;
		if (curpSeleccionada) c++;
		if (incidenciaSeleccionada) c++;
		if (departamento) c++;
		if (personaRecibe) c++;
		return c;
	});

	const incidenciasFiltradas = $derived.by(() => {
		const q = busquedaIncidencia.trim().toLowerCase();
		if (!q) return incidencias;
		return incidencias.filter(
			(i) =>
				i.folio.toLowerCase().includes(q) ||
				i.motivoDescripcion.toLowerCase().includes(q) ||
				(i.motivoCategoria?.toLowerCase().includes(q) ?? false)
		);
	});

	// ============================================================
	// Efecto 1: cargar incidencias
	// ============================================================
	$effect(() => {
		const curp = curpSeleccionada;
		if (!curp) {
			incidencias = [];
			incidenciaSeleccionada = null;
			return;
		}
		incidenciaSeleccionada = null;
		cargandoIncidencias = true;

		incidenciasApi
			.porEstudiante(curp)
			.then((r) => {
				incidencias = [...r.data].sort(
					(a, b) => new Date(b.fecha).getTime() - new Date(a.fecha).getTime()
				);
			})
			.catch(() => {
				incidencias = [];
			})
			.finally(() => (cargandoIncidencias = false));
	});

	// ============================================================
	// Efecto 2: limpiar responsable
	// ============================================================
	$effect(() => {
		if (departamento) personaRecibe = '';
	});

	// ============================================================
	// Handlers
	// ============================================================
	async function buscarEstudiantes() {
		if (!grado || !grupo) return;
		buscando = true;
		try {
			const res = await estudiantesApi.listar({ grado, grupo });
			estudiantesFiltrados = res.data;
			curpSeleccionada = '';
		} finally {
			buscando = false;
		}
	}

	function onStudentSelect(e: Estudiante) {
		if (!estudiantesFiltrados.some((x) => x.curp === e.curp)) {
			estudiantesFiltrados = [...estudiantesFiltrados, e];
		}
		curpSeleccionada = e.curp;
		modalBusqueda = false;
	}

	function seleccionarIncidencia(inc: Incidencia) {
		incidenciaSeleccionada = inc;
		modalIncidencias = false;
		busquedaIncidencia = '';
	}

	function abrirModalIncidencias() {
		busquedaIncidencia = '';
		modalIncidencias = true;
	}

	function handleSubmit(ev: SubmitEvent) {
		ev.preventDefault();
		errorValidacion = '';

		if (!curpSeleccionada) return (errorValidacion = 'Selecciona un estudiante');
		if (!incidenciaSeleccionada)
			return (errorValidacion = 'Selecciona la incidencia que motiva la canalización');
		if (!departamento) return (errorValidacion = 'Selecciona el departamento');
		if (!personaRecibe) return (errorValidacion = 'Selecciona la persona que recibe');

		datosPendientes = {
			estudianteCurp: curpSeleccionada,
			motivo: incidenciaSeleccionada.motivoDescripcion,
			descripcion: `[Incidencia ${incidenciaSeleccionada.folio}] ${descripcion}`.trim(),
			departamento,
			personaRecibe
		};

		dialogConfirm = true;
	}

	async function confirmarCreacion(ev: SubmitEvent) {
		ev.preventDefault();
		if (!datosPendientes || enviando) return;

		enviando = true;
		errorValidacion = '';
		mensajeError = '';

		try {
			const res = await canalizacionesApi.crear(datosPendientes);
			dialogConfirm = false;
			dialogSuccess = true;
			folioCreado = res.data.folio;
			setTimeout(() => goto('/canalizaciones/seguimiento'), 2500);
		} catch (err) {
			dialogConfirm = false;
			mensajeError =
				err instanceof ApiError ? err.message : 'Error inesperado al crear canalización';
			dialogError = true;
		} finally {
			enviando = false;
		}
	}

	function reintentar() {
		dialogError = false;
		setTimeout(() => (dialogConfirm = true), 150);
	}

	function irASeguimiento() {
		dialogSuccess = false;
		goto('/canalizaciones/seguimiento');
	}

	function formatearFecha(iso: string) {
		return new Date(iso).toLocaleDateString('es-MX', {
			day: '2-digit',
			month: 'short',
			year: 'numeric'
		});
	}
</script>

<div class="w-full max-w-7xl mx-auto p-2 flex flex-col gap-5">
	<!-- HEADER -->
	<div class="flex items-center gap-3">
		<div class="flex items-center justify-center size-9 rounded-xl bg-primary/10">
			<Send class="size-5 text-primary" />
		</div>
		<div>
			<h2 class="text-xl font-bold text-primary">Nueva Canalización</h2>
			<p class="text-xs text-slate-500 dark:text-slate-400">
				Registra una canalización vinculada a una incidencia
			</p>
		</div>
	</div>

	<!-- ERROR VALIDACIÓN -->
	{#if errorValidacion}
		<Alert.Root variant="destructive">
			<AlertTriangle class="size-4" />
			<Alert.Title>Revisa los datos</Alert.Title>
			<Alert.Description>{errorValidacion}</Alert.Description>
		</Alert.Root>
	{/if}

	<form onsubmit={handleSubmit} class="flex flex-col lg:flex-row gap-6 items-start w-full">
		<div class="flex-1 w-full flex flex-col gap-5 lg:w-2/3">
			<!-- INFO BANNER -->
			<Alert.Root class="border-blue-200 bg-blue-50/60 dark:border-blue-900 dark:bg-blue-950/40">
				<Info class="size-4 text-blue-600 dark:text-blue-400" />
				<Alert.Title class="text-blue-800 dark:text-blue-300">Registrando canalización</Alert.Title>
				<Alert.Description class="text-blue-700 dark:text-blue-400/90 text-xs">
					Selecciona al estudiante y la incidencia que motiva la canalización. El motivo se tomará
					automáticamente de la incidencia elegida.
				</Alert.Description>
			</Alert.Root>

			<!-- ============================================================
			     CARD: ESTUDIANTE
			     ============================================================ -->
			<div
				class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden"
			>
				<div
					class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30"
				>
					<div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
						<UserCircle class="size-4 text-primary" />
					</div>
					<div class="flex-1">
						<h3 class="text-sm font-bold text-slate-800 dark:text-slate-100">Estudiante</h3>
						<p class="text-[11px] text-slate-500 dark:text-slate-400">
							Busca y selecciona al estudiante a canalizar
						</p>
					</div>
					{#if estSeleccionado}
						<span
							class="text-[10px] font-semibold uppercase tracking-wider
							       px-2.5 py-1 rounded-full bg-emerald-100 text-emerald-700
							       flex items-center gap-1.5 dark:bg-emerald-950 dark:text-emerald-300"
						>
							<span class="size-1.5 rounded-full bg-emerald-500"></span>
							Seleccionado
						</span>
					{/if}
				</div>

				<div class="p-6 flex flex-col gap-4">
					{#if !estSeleccionado}
						<div class="flex flex-wrap gap-3 items-end">
							<div class="grid gap-1.5 w-40">
								<Label class="text-xs font-medium text-slate-600 dark:text-slate-400">Grado</Label>
								<Select.Root type="single" bind:value={grado}>
									<Select.Trigger
										class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 w-full"
									>
										{grado ? `${grado}°` : 'Seleccione'}
									</Select.Trigger>
									<Select.Content>
										<Select.Item value="1">1°</Select.Item>
										<Select.Item value="2">2°</Select.Item>
										<Select.Item value="3">3°</Select.Item>
									</Select.Content>
								</Select.Root>
							</div>

							<div class="grid gap-1.5 w-40">
								<Label class="text-xs font-medium text-slate-600 dark:text-slate-400">Grupo</Label>
								<Select.Root type="single" bind:value={grupo}>
									<Select.Trigger
										class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 w-full"
									>
										{grupo || 'Seleccione'}
									</Select.Trigger>
									<Select.Content>
										{#each 'ABCDEF'.split('') as g}
											<Select.Item value={g}>Grupo {g}</Select.Item>
										{/each}
									</Select.Content>
								</Select.Root>
							</div>

							<Button
								type="button"
								variant="outline"
								onclick={buscarEstudiantes}
								disabled={!grado || !grupo || buscando}
								class="gap-2 border-slate-200 dark:border-slate-800 hover:bg-slate-50 dark:hover:bg-slate-800"
							>
								{#if buscando}<Loader2 class="size-4 animate-spin" />{:else}<Search
										class="size-4"
									/>{/if}
								Buscar
							</Button>

							<Button
								type="button"
								onclick={() => (modalBusqueda = true)}
								class="gap-2 bg-primary hover:bg-primary/90 text-white shadow-sm"
							>
								<Search class="size-4" /> Buscar por nombre
							</Button>
						</div>

						{#if estudiantesFiltrados.length > 0}
							<div class="grid gap-1.5">
								<Label class="text-xs font-medium text-slate-600 dark:text-slate-400">
									Selecciona estudiante
								</Label>
								<Select.Root type="single" bind:value={curpSeleccionada}>
									<Select.Trigger
										class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800"
									>
										{nombreEstudianteSeleccionado}
									</Select.Trigger>
									<Select.Content>
									<!-- Select para estudiante -->
										{#each estudiantesFiltrados as e (e.curp)}
											<Select.Item value={e.curp}>
												{e.nombres}
												{e.apellidoPaterno}
												{e.apellidoMaterno ?? ''}
											</Select.Item>
										{/each}
									</Select.Content>
								</Select.Root>
							</div>
						{/if}
					{:else}
						<div class="rounded-xl border border-primary/20 bg-primary/5 p-4">
							<div class="flex items-center gap-3 mb-4">
								<div
									class="flex items-center justify-center size-12 rounded-full
									       bg-linear-to-br from-primary to-primary/70
									       text-white font-bold ring-2 ring-white dark:ring-slate-900 shrink-0"
								>
									{inicialesEstudiante}
								</div>
								<div class="flex-1 min-w-0">
									<p class="text-sm font-semibold text-slate-800 dark:text-slate-100 truncate">
										{estSeleccionado.nombres}
										{estSeleccionado.apellidoPaterno}
										{estSeleccionado.apellidoMaterno ?? ''}
									</p>
									<p class="text-[10px] font-mono text-muted-foreground truncate">
										{estSeleccionado.curp}
									</p>
								</div>
								<button
									type="button"
									onclick={() => (curpSeleccionada = '')}
									class="text-xs font-medium text-primary hover:underline shrink-0"
								>
									Cambiar
								</button>
							</div>

							<div class="grid grid-cols-1 md:grid-cols-3 gap-3">
								<div class="grid gap-1.5">
									<Label
										class="text-xs font-medium text-slate-600 dark:text-slate-400 flex items-center gap-1.5"
									>
										<IdCard class="size-3" /> CURP
									</Label>
									<Input
										value={estSeleccionado.curp}
										disabled
										class="bg-white dark:bg-slate-900 font-mono text-xs"
									/>
								</div>
								<div class="grid gap-1.5">
									<Label class="text-xs font-medium text-slate-600 dark:text-slate-400">Grado</Label
									>
									<Input
										value={`${estSeleccionado.grado}°`}
										disabled
										class="bg-white dark:bg-slate-900"
									/>
								</div>
								<div class="grid gap-1.5">
									<Label class="text-xs font-medium text-slate-600 dark:text-slate-400">Grupo</Label
									>
									<Input
										value={estSeleccionado.grupo}
										disabled
										class="bg-white dark:bg-slate-900"
									/>
								</div>
							</div>
						</div>
					{/if}
				</div>
			</div>

			<!-- ============================================================
			     CARD: INCIDENCIA MOTIVANTE (compacta + modal)
			     ============================================================ -->
			{#if estSeleccionado}
				<div
					class="rounded-2xl border border-slate-200 dark:border-slate-800
					       bg-white dark:bg-slate-900 shadow-sm overflow-hidden"
				>
					<div
						class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30"
					>
						<div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
							<FileText class="size-4 text-primary" />
						</div>
						<div class="flex-1">
							<h3
								class="text-sm font-bold text-slate-800 dark:text-slate-100 flex items-center gap-2"
							>
								Incidencia motivante
								{#if incidencias.length > 0}
									<span
										class="inline-flex items-center gap-1 px-2 py-0.5 rounded-full
										       bg-primary/10 text-primary text-[10px] font-bold"
									>
										{incidencias.length}
									</span>
								{/if}
							</h3>
							<p class="text-[11px] text-slate-500 dark:text-slate-400">
								{incidenciaSeleccionada
									? 'Incidencia seleccionada. Puedes cambiarla si lo necesitas.'
									: 'Elige la incidencia que motiva la canalización'}
							</p>
						</div>
						{#if incidenciaSeleccionada}
							<span
								class="text-[10px] font-semibold uppercase tracking-wider
								       px-2.5 py-1 rounded-full bg-emerald-100 text-emerald-700
								       flex items-center gap-1.5 dark:bg-emerald-950 dark:text-emerald-300"
							>
								<span class="size-1.5 rounded-full bg-emerald-500"></span>
								Lista
							</span>
						{/if}
					</div>

					<div class="p-6">
						{#if cargandoIncidencias}
							<div class="flex items-center justify-center gap-2 py-6 text-sm text-muted-foreground">
								<Loader2 class="size-4 animate-spin" /> Cargando incidencias…
							</div>
						{:else if incidencias.length === 0}
							<Alert.Root
								class="border-amber-200 bg-amber-50/60 dark:border-amber-900 dark:bg-amber-950/40"
							>
								<AlertTriangle class="size-4 text-amber-600 dark:text-amber-400" />
								<Alert.Title class="text-amber-800 dark:text-amber-300"
									>Sin incidencias registradas</Alert.Title
								>
								<Alert.Description class="text-amber-700 dark:text-amber-400/90 text-xs">
									Este estudiante no tiene incidencias registradas. Registra una incidencia primero
									para poder generar una canalización.
								</Alert.Description>
							</Alert.Root>
						{:else if incidenciaSeleccionada}
							<div class="rounded-xl border-2 border-primary/30 bg-primary/4 p-4">
								<div class="flex items-start gap-3">
									<div
										class="flex items-center justify-center size-10 rounded-lg
										       bg-primary/10 shrink-0"
									>
										<FileText class="size-5 text-primary" />
									</div>

									<div class="flex-1 min-w-0">
										<div class="flex items-center gap-2 mb-1 flex-wrap">
											<span
												class="font-mono text-[10px] font-medium text-primary
												       bg-white dark:bg-slate-900 px-1.5 py-0.5 rounded
												       ring-1 ring-primary/20"
											>
												{incidenciaSeleccionada.folio}
											</span>
											<Badge
												class="{SEVERIDAD_BADGE[
													incidenciaSeleccionada.nivelSeveridad
												]} text-[10px] px-2 py-0.5"
											>
												{incidenciaSeleccionada.nivelSeveridad}
											</Badge>
											<span
												class="text-[10px] text-slate-400 dark:text-slate-500 ml-auto tabular-nums"
											>
												{formatearFecha(incidenciaSeleccionada.fecha)}
											</span>
										</div>
										<p class="text-sm font-semibold text-slate-800 dark:text-slate-100 leading-tight">
											{incidenciaSeleccionada.motivoDescripcion}
										</p>
										{#if incidenciaSeleccionada.motivoCategoria}
											<p class="text-[10px] text-slate-400 uppercase tracking-wider mt-0.5">
												{incidenciaSeleccionada.motivoCategoria}
											</p>
										{/if}
									</div>
								</div>

								<div class="flex justify-end mt-3 pt-3 border-t border-primary/10">
									<Button
										type="button"
										variant="outline"
										size="sm"
										onclick={abrirModalIncidencias}
										class="gap-1.5 border-slate-200 dark:border-slate-800 hover:bg-white dark:hover:bg-slate-800"
									>
										<Pencil class="size-3.5" /> Cambiar incidencia
									</Button>
								</div>
							</div>
						{:else}
							<button
								type="button"
								onclick={abrirModalIncidencias}
								class="group w-full rounded-xl border-2 border-dashed
								       border-slate-200 dark:border-slate-700
								       bg-slate-50/50 dark:bg-slate-800/20
								       p-6 flex items-center justify-center gap-4
								       hover:border-primary/40 hover:bg-primary/3
								       transition-all duration-150"
							>
								<div
									class="flex items-center justify-center size-11 rounded-full
									       bg-primary/10 text-primary
									       group-hover:bg-primary group-hover:text-white
									       transition-colors duration-150"
								>
									<Search class="size-5" />
								</div>
								<div class="text-left">
									<p
										class="text-sm font-semibold text-slate-700 dark:text-slate-200
										       group-hover:text-primary transition-colors"
									>
										Seleccionar incidencia
									</p>
									<p class="text-xs text-slate-500 dark:text-slate-400 mt-0.5">
										{incidencias.length}
										{incidencias.length === 1 ? 'disponible' : 'disponibles'} · clic para abrir el buscador
									</p>
								</div>
							</button>
						{/if}
					</div>
				</div>
			{/if}

			<!-- ============================================================
			     CARD: DATOS DE LA CANALIZACIÓN
			     ============================================================ -->
			<div
				class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden"
			>
				<div
					class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30"
				>
					<div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
						<Building2 class="size-4 text-primary" />
					</div>
					<div class="flex-1">
						<h3 class="text-sm font-bold text-slate-800 dark:text-slate-100">
							Datos de la canalización
						</h3>
						<p class="text-[11px] text-slate-500 dark:text-slate-400">
							Departamento receptor y notas adicionales
						</p>
					</div>
				</div>

				<div class="p-6 flex flex-col gap-6">
					<!-- SECCIÓN: Destino -->
					<div class="flex flex-col gap-3">
						<div class="flex items-center gap-2">
							<Building2 class="size-3.5 text-slate-400" />
							<span
								class="text-[10px] font-bold uppercase tracking-widest text-slate-400 dark:text-slate-500"
							>
								Destino
							</span>
							<div class="flex-1 border-b border-slate-100 dark:border-slate-800"></div>
						</div>

						<div class="grid grid-cols-1 md:grid-cols-2 gap-4">
							<div class="grid gap-1.5">
								<Label class="text-xs font-medium text-slate-600 dark:text-slate-400">
									Departamento que recibe <span class="text-rose-500">*</span>
								</Label>
								<Select.Root type="single" bind:value={departamento}>
									<Select.Trigger
										class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 w-full"
									>
										{departamento || 'Seleccione'}
									</Select.Trigger>
									<Select.Content>
										{#each departamentos as d}
											<Select.Item value={d}>{d}</Select.Item>
										{/each}
									</Select.Content>
								</Select.Root>
							</div>

							<div class="grid gap-1.5">
								<Label class="text-xs font-medium text-slate-600 dark:text-slate-400">
									Persona que recibe <span class="text-rose-500">*</span>
								</Label>
								<Select.Root type="single" bind:value={personaRecibe}>
									<Select.Trigger
										class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 w-full"
									>
										{personaRecibe ||
											(departamento ? 'Seleccione responsable' : 'Primero elija depto.')}
									</Select.Trigger>
									<Select.Content>
										{#each responsablesDisponibles as r}
											<Select.Item value={r}>{r}</Select.Item>
										{/each}
									</Select.Content>
								</Select.Root>
							</div>
						</div>
					</div>

					<!-- SECCIÓN: Notas -->
					<div class="flex flex-col gap-3">
						<div class="flex items-center gap-2">
							<Tag class="size-3.5 text-slate-400" />
							<span
								class="text-[10px] font-bold uppercase tracking-widest text-slate-400 dark:text-slate-500"
							>
								Notas adicionales
							</span>
							<div class="flex-1 border-b border-slate-100 dark:border-slate-800"></div>
						</div>

						<div class="grid gap-1.5">
							<Textarea
								id="descripcion"
								bind:value={descripcion}
								rows={4}
								class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 focus-visible:border-primary resize-none"
								placeholder="Detalles o contexto adicional sobre la canalización…"
							/>
							<p class="text-[10px] text-slate-400">
								{descripcion.length} caracteres · se anexará al folio de la incidencia
							</p>
						</div>
					</div>
				</div>
			</div>

			<!-- ============================================================
			     ACCIONES
			     ============================================================ -->
			<div class="flex justify-end gap-3 pt-2">
				<Button
					type="button"
					variant="outline"
					class="border-slate-200 dark:border-slate-800 hover:bg-slate-50 dark:hover:bg-slate-800 px-6"
					href="/canalizaciones/seguimiento"
				>
					Regresar
				</Button>

				<Dialog.Root bind:open={dialogConfirm}>
					<Button
						type="submit"
						disabled={enviando || !incidenciaSeleccionada}
						class="gap-2 bg-primary hover:bg-primary/90 text-white shadow-sm px-6"
					>
						{#if enviando}
							<Loader2 class="size-4 animate-spin" /> Creando…
						{:else}
							<Send class="size-4" /> Crear canalización
						{/if}
					</Button>

					<Dialog.Content class="sm:max-w-120">
						<form onsubmit={confirmarCreacion}>
							<Dialog.Header>
								<div
									class="flex items-center justify-center size-12 rounded-full bg-primary/10 text-primary mx-auto mb-2"
								>
									<Send class="size-6" />
								</div>
								<Dialog.Title class="font-bold text-center">¿Confirmar canalización?</Dialog.Title>
								<Dialog.Description class="text-center">
									Se enviará a <strong>{departamento}</strong> y se notificará a
									<strong> {personaRecibe}</strong>.
								</Dialog.Description>
							</Dialog.Header>

							<div
								class="rounded-lg border border-slate-200 dark:border-slate-800 bg-slate-50/60 dark:bg-slate-800/50 px-4 py-3 text-xs space-y-2 mb-4"
							>
								<div class="flex items-start justify-between gap-3">
									<span class="text-slate-500 dark:text-slate-400 shrink-0">Estudiante:</span>
									<span
										class="font-medium text-slate-700 dark:text-slate-200 text-right truncate max-w-55"
									>
										{estSeleccionado?.nombres}
										{estSeleccionado?.apellidoPaterno}
									</span>
								</div>
								<div class="flex items-center justify-between gap-3">
									<span class="text-slate-500 dark:text-slate-400">Incidencia:</span>
									<span class="font-mono text-primary font-medium"
										>{incidenciaSeleccionada?.folio}</span
									>
								</div>
								<div class="flex items-start justify-between gap-3">
									<span class="text-slate-500 dark:text-slate-400 shrink-0">Motivo:</span>
									<span class="font-medium text-slate-700 dark:text-slate-200 text-right">
										{incidenciaSeleccionada?.motivoDescripcion}
									</span>
								</div>
								<div
									class="flex items-center justify-between gap-3 pt-1.5 border-t border-slate-200 dark:border-slate-700"
								>
									<span class="text-slate-500 dark:text-slate-400">Destino:</span>
									<span class="font-semibold text-primary text-right">
										{departamento} · {personaRecibe}
									</span>
								</div>
							</div>

							<Dialog.Footer>
								<Dialog.Close type="button" class={buttonVariants({ variant: 'outline' })}>
									Cancelar
								</Dialog.Close>
								<Button type="submit" disabled={enviando} class="gap-2">
									{#if enviando}
										<Loader2 class="size-4 animate-spin" /> Enviando…
									{:else}
										<Send class="size-4" /> Sí, crear
									{/if}
								</Button>
							</Dialog.Footer>
						</form>
					</Dialog.Content>
				</Dialog.Root>
			</div>
		</div>

		<!-- ============================================================
		     CARD LATERAL: RESUMEN
		     ============================================================ -->
		<div
			class="w-full lg:w-1/3 rounded-2xl border border-slate-200 dark:border-slate-800
			       bg-white dark:bg-slate-900 shadow-sm mt-4 lg:mt-0 lg:sticky lg:top-4 self-start overflow-hidden"
		>
			<div
				class="px-5 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30 flex items-center gap-2.5"
			>
				<div class="flex items-center justify-center size-7 rounded-lg bg-primary/10">
					<FileText class="size-3.5 text-primary" />
				</div>
				<h3 class="text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider">
					Resumen
				</h3>
			</div>

			<div class="p-5 flex flex-col gap-4">
				{#if estSeleccionado}
					<!-- Estudiante -->
					<div class="flex items-center gap-3">
						<div
							class="flex items-center justify-center size-12 rounded-full shrink-0
							       bg-linear-to-br from-primary to-primary/70
							       text-white font-bold ring-2 ring-slate-100 dark:ring-slate-800"
						>
							{inicialesEstudiante}
						</div>
						<div class="flex-1 min-w-0">
							<p class="text-sm font-semibold text-slate-800 dark:text-slate-100 truncate">
								{estSeleccionado.nombres}
								{estSeleccionado.apellidoPaterno}
							</p>
							<p class="text-[10px] font-mono text-muted-foreground truncate">
								{estSeleccionado.curp}
							</p>
						</div>
					</div>

					<!-- Datos -->
					<div
						class="flex flex-col gap-2.5 text-sm pt-3 border-t border-slate-100 dark:border-slate-800"
					>
						<span class="text-[10px] font-semibold tracking-wider uppercase text-primary/70">
							Datos
						</span>

						<div class="flex justify-between items-center">
							<span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
								<GraduationCap class="size-3" /> Grupo
							</span>
							<span class="text-xs font-medium text-slate-700 dark:text-slate-200">
								{estSeleccionado.grado}° {estSeleccionado.grupo}
							</span>
						</div>

						<div class="flex justify-between items-center">
							<span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
								<FileText class="size-3" /> Incidencias
							</span>
							<span class="text-xs font-semibold text-primary">{incidencias.length}</span>
						</div>
					</div>

					<!-- Incidencia seleccionada -->
					{#if incidenciaSeleccionada}
						<div class="pt-3 border-t border-slate-100 dark:border-slate-800 flex flex-col gap-2">
							<span class="text-[10px] font-semibold tracking-wider uppercase text-primary/70">
								Incidencia seleccionada
							</span>
							<div class="flex items-center gap-2">
								<FileText class="size-3 text-slate-400 shrink-0" />
								<span class="font-mono text-[10px] text-primary font-medium">
									{incidenciaSeleccionada.folio}
								</span>
							</div>
							<div class="flex items-start justify-between gap-2">
								<span class="text-xs text-slate-700 dark:text-slate-300 leading-snug">
									{incidenciaSeleccionada.motivoDescripcion}
								</span>
								<Badge class={SEVERIDAD_BADGE[incidenciaSeleccionada.nivelSeveridad]}>
									{incidenciaSeleccionada.nivelSeveridad}
								</Badge>
							</div>
						</div>
					{/if}

					<!-- Destino -->
					{#if departamento && personaRecibe}
						<div class="pt-3 border-t border-slate-100 dark:border-slate-800 flex flex-col gap-2">
							<span class="text-[10px] font-semibold tracking-wider uppercase text-primary/70">
								Se enviará a
							</span>
							<div class="flex items-center gap-2">
								<Building2 class="size-3 text-slate-400 shrink-0" />
								<span class="text-xs text-slate-700 dark:text-slate-300 font-medium"
									>{departamento}</span
								>
							</div>
							<div class="flex items-center gap-2">
								<User class="size-3 text-slate-400 shrink-0" />
								<span class="text-xs text-slate-600 dark:text-slate-400">{personaRecibe}</span>
							</div>
						</div>
					{/if}

					<!-- Progreso -->
					<div class="pt-3 border-t border-slate-100 dark:border-slate-800">
						<div class="flex items-center justify-between mb-2">
							<span
								class="text-[10px] font-semibold uppercase tracking-wider text-slate-400 dark:text-slate-500"
							>
								Progreso
							</span>
							<span class="text-[10px] font-bold text-primary">
								{pasosCompletados}/4
							</span>
						</div>
						<div class="flex gap-1">
							{#each [0, 1, 2, 3] as i}
								<div
									class="h-1.5 flex-1 rounded-full transition-colors duration-300
									       {i < pasosCompletados ? 'bg-primary' : 'bg-slate-200 dark:bg-slate-800'}"
								></div>
							{/each}
						</div>
						<p class="text-[10px] text-slate-400 mt-2 leading-relaxed">
							{#if pasosCompletados === 4}
								Formulario completo. Listo para crear.
							{:else}
								Completa los campos marcados con <span class="text-rose-500">*</span>.
							{/if}
						</p>
					</div>
				{:else}
					<div class="flex flex-col items-center justify-center gap-3 py-8 text-center">
						<div class="rounded-full bg-primary/10 p-3">
							<Search class="size-6 text-primary" />
						</div>
						<div>
							<p class="text-sm font-medium text-slate-700 dark:text-slate-300">Sin estudiante</p>
							<p class="text-xs text-muted-foreground mt-1">
								Busca y selecciona un estudiante para comenzar.
							</p>
						</div>
					</div>
				{/if}
			</div>
		</div>
	</form>
</div>

<!-- ============================================================
     MODALES EXTERNOS
     ============================================================ -->
<StudentSearchModal bind:isOpen={modalBusqueda} onSelect={onStudentSelect} />

<!-- ============================================================
     MODAL: SELECCIONAR INCIDENCIA
     ============================================================ -->
<Dialog.Root bind:open={modalIncidencias}>
	<Dialog.Content class="sm:max-w-140 p-0 gap-0 overflow-hidden">

		<!-- Header -->
		<div class="px-6 pt-6 pb-4 border-b border-slate-100 dark:border-slate-800">
			<div class="flex items-center gap-3">
				<div class="flex items-center justify-center size-10 rounded-lg bg-primary/10 shrink-0">
					<FileText class="size-5 text-primary" />
				</div>
				<div class="flex-1 min-w-0">
					<Dialog.Title class="text-base font-bold text-slate-800 dark:text-slate-100">
						Seleccionar incidencia
					</Dialog.Title>
					<Dialog.Description class="text-xs text-slate-500 dark:text-slate-400 mt-0.5">
						{incidencias.length}
						{incidencias.length === 1 ? 'incidencia registrada' : 'incidencias registradas'}
					</Dialog.Description>
				</div>
			</div>
		</div>

		<!-- Buscador -->
		<div
			class="px-6 py-3 border-b border-slate-100 dark:border-slate-800
			       bg-slate-50/50 dark:bg-slate-800/30"
		>
			<div class="relative">
				<Search
					class="absolute left-3 top-1/2 -translate-y-1/2 size-4 text-slate-400 pointer-events-none"
				/>
				<Input
					bind:value={busquedaIncidencia}
					placeholder="Buscar por folio, motivo o categoría…"
					class="pl-9 bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800
					       focus-visible:border-primary"
				/>
				{#if busquedaIncidencia.trim()}
					<button
						type="button"
						onclick={() => (busquedaIncidencia = '')}
						class="absolute right-2 top-1/2 -translate-y-1/2 text-slate-400
						       hover:text-slate-700 dark:hover:text-slate-200 p-1 rounded-md
						       hover:bg-slate-100 dark:hover:bg-slate-800"
						aria-label="Limpiar búsqueda"
					>
						<XCircle class="size-4" />
					</button>
				{/if}
			</div>
		</div>

		<!-- Lista -->
		<div class="max-h-95 overflow-y-auto p-3">
			{#if incidenciasFiltradas.length === 0}
				<div class="flex flex-col items-center justify-center gap-3 py-12 text-center">
					<div class="rounded-full bg-slate-100 dark:bg-slate-800 p-3">
						<Search class="size-6 text-slate-400" />
					</div>
					<div>
						<p class="text-sm font-medium text-slate-600 dark:text-slate-300">Sin resultados</p>
						<p class="text-xs text-slate-400 mt-1">
							No hay incidencias que coincidan con "{busquedaIncidencia}"
						</p>
					</div>
				</div>
			{:else}
				<div class="flex flex-col gap-1">
					{#each incidenciasFiltradas as inc (inc.id)}
						{@const seleccionada = incidenciaSeleccionada?.id === inc.id}
						<button
							type="button"
							onclick={() => seleccionarIncidencia(inc)}
							class="group w-full text-left rounded-lg border transition-all duration-150
							       flex items-center gap-3 px-3 py-2.5
							       {seleccionada
								? 'border-primary bg-primary/5 ring-1 ring-primary/20'
								: 'border-transparent hover:border-slate-200 dark:hover:border-slate-700 hover:bg-slate-50 dark:hover:bg-slate-800/50'}"
						>
							<!-- Radio visual -->
							<div class="shrink-0">
								{#if seleccionada}
									<div class="flex items-center justify-center size-5 rounded-full bg-primary text-white">
										<CheckCircle2 class="size-3.5" />
									</div>
								{:else}
									<div
										class="size-5 rounded-full border-2 border-slate-300 dark:border-slate-700
										       group-hover:border-primary/40 transition-colors"
									></div>
								{/if}
							</div>

							<!-- Contenido -->
							<div class="flex-1 min-w-0">
								<div class="flex items-center gap-2 mb-0.5 flex-wrap">
									<span
										class="font-mono text-[10px] font-medium text-primary
										       bg-primary/5 px-1.5 py-0.5 rounded ring-1 ring-primary/10"
									>
										{inc.folio}
									</span>
									<Badge class="{SEVERIDAD_BADGE[inc.nivelSeveridad]} text-[9px] px-1.5 py-0">
										{inc.nivelSeveridad}
									</Badge>
									<span class="text-[10px] text-slate-400 dark:text-slate-500 ml-auto tabular-nums">
										{formatearFecha(inc.fecha)}
									</span>
								</div>
								<p class="text-xs font-medium text-slate-800 dark:text-slate-100 leading-tight truncate">
									{inc.motivoDescripcion}
								</p>
								{#if inc.motivoCategoria}
									<p
										class="text-[9px] text-slate-400 uppercase tracking-wider leading-tight mt-0.5 truncate"
									>
										{inc.motivoCategoria}
									</p>
								{/if}
							</div>

							<!-- Indicador check a la derecha -->
							{#if seleccionada}
								<span
									class="text-[9px] font-bold uppercase tracking-wider text-primary
									       bg-primary/10 px-2 py-0.5 rounded-full shrink-0"
								>
									Actual
								</span>
							{/if}
						</button>
					{/each}
				</div>
			{/if}
		</div>

		<!-- Footer -->
		<div
			class="px-6 py-3 border-t border-slate-100 dark:border-slate-800
			       bg-slate-50/50 dark:bg-slate-800/30 flex items-center justify-between gap-3"
		>
			<span class="text-[10px] text-slate-400 dark:text-slate-500">
				{#if busquedaIncidencia.trim()}
					{incidenciasFiltradas.length} de {incidencias.length} coinciden
				{:else}
					{incidencias.length} {incidencias.length === 1 ? 'incidencia' : 'incidencias'}
				{/if}
			</span>
			<Dialog.Close type="button" class={buttonVariants({ variant: 'outline', size: 'sm' })}>
				Cerrar
			</Dialog.Close>
		</div>
	</Dialog.Content>
</Dialog.Root>

<!-- ============================================================
     DIALOG: ÉXITO
     ============================================================ -->
<Dialog.Root bind:open={dialogSuccess}>
	<Dialog.Content class="sm:max-w-106.25" showCloseButton={false}>
		<div class="flex flex-col items-center text-center gap-4 py-2">
			<div class="rounded-full bg-emerald-100 dark:bg-emerald-950 p-3">
				<CheckCircle2 class="size-10 text-emerald-600 dark:text-emerald-400" />
			</div>
			<Dialog.Header class="items-center text-center">
				<Dialog.Title class="text-lg font-bold">Canalización creada</Dialog.Title>
				<Dialog.Description class="text-sm text-muted-foreground">
					{#if folioCreado}
						Folio <span class="font-mono text-primary font-medium">{folioCreado}</span> registrado correctamente.
					{:else}
						La canalización se registró correctamente.
					{/if}
				</Dialog.Description>
			</Dialog.Header>
			<Dialog.Footer class="w-full flex-col-reverse sm:flex-row sm:justify-center gap-2">
				<Button variant="outline" onclick={irASeguimiento} class="w-full sm:w-auto px-6">
					Ver seguimiento
				</Button>
				<Button
					onclick={() => goto('/canalizaciones/crear')}
					class="w-full sm:w-auto px-6 gap-2 bg-primary hover:bg-primary/90 text-white"
				>
					<SendIcon class="size-4" /> Crear otra
				</Button>
			</Dialog.Footer>
		</div>
	</Dialog.Content>
</Dialog.Root>

<!-- ============================================================
     DIALOG: ERROR
     ============================================================ -->
<Dialog.Root bind:open={dialogError}>
	<Dialog.Content class="sm:max-w-106.25" showCloseButton={false}>
		<div class="flex flex-col items-center text-center gap-4 py-2">
			<div class="rounded-full bg-destructive/10 p-3">
				<XCircle class="size-10 text-destructive" />
			</div>
			<Dialog.Header class="items-center text-center">
				<Dialog.Title class="text-lg font-bold">No se pudo crear</Dialog.Title>
				<Dialog.Description class="text-sm text-muted-foreground">
					{mensajeError}
				</Dialog.Description>
			</Dialog.Header>
			<Dialog.Footer class="w-full flex-col-reverse sm:flex-row sm:justify-center gap-2">
				<Button
					variant="outline"
					onclick={() => (dialogError = false)}
					class="w-full sm:w-auto px-6"
				>
					Cerrar
				</Button>
				<Button onclick={reintentar} class="w-full sm:w-auto px-6">Reintentar</Button>
			</Dialog.Footer>
		</div>
	</Dialog.Content>
</Dialog.Root>