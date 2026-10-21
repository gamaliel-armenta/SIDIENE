<script lang="ts">
	import { onMount } from 'svelte';
	import { goto } from '$app/navigation';
	import { Button, buttonVariants } from '$lib/components/ui/button/index.js';
	import { Input } from '$lib/components/ui/input/index.js';
	import { Label } from '$lib/components/ui/label/index.js';
	import * as Select from '$lib/components/ui/select/index.js';
	import * as RadioGroup from '$lib/components/ui/radio-group/index.js';
	import { Textarea } from '$lib/components/ui/textarea/index.js';
	import * as Dialog from '$lib/components/ui/dialog/index.js';
	import * as Alert from '$lib/components/ui/alert/index.js';
	import {
		Loader2,
		Search,
		CheckCircle2,
		XCircle,
		AlertTriangle,
		Info,
		FilePlus,
		UserCircle,
		GraduationCap,
		IdCard,
		AlertCircle,
		FileText,
		Fingerprint,
		Tag,
		ShieldAlert,
	} from '@lucide/svelte/icons';
	import StudentSearchModal from '$lib/components/tutores/StudentSearchModal.svelte';
	import SeveridadBadge from './severidad-badge.svelte';
	import { auth } from '../../../../lib/stores/auth.ts';
	import { incidenciasApi, estudiantesApi } from '../../../../lib/api/endpoints.ts';
	import { ApiError } from '../../../../lib/api/errors.ts';
	import type { Estudiante, MotivoIncidencia, NivelSeveridad } from '../../../../lib/types/api.ts';

	// ============================================================
	// Catálogo
	// ============================================================
	let motivos = $state<MotivoIncidencia[]>([]);
	let cargandoCatalogo = $state(true);

	// ============================================================
	// Búsqueda
	// ============================================================
	let grado = $state('');
	let grupo = $state('');
	let estudiantesFiltrados = $state<Estudiante[]>([]);
	let curpSeleccionada = $state('');
	let buscando = $state(false);
	let modalBusqueda = $state(false);

	// ============================================================
	// Formulario
	// ============================================================
	let motivoId = $state<number | null>(null);
	let nivelSeveridad = $state<NivelSeveridad | ''>('');
	let descripcion = $state('');

	// ============================================================
	// Envío y errores
	// ============================================================
	let enviando = $state(false);
	let errorValidacion = $state('');
	let erroresCampo = $state<Record<string, string[]>>({});
	let dialogConfirm = $state(false);
	let dialogSuccess = $state(false);
	let dialogError = $state(false);
	let mensajeError = $state('');
	let datosPendientes = $state<any>(null);

	// ============================================================
	// Derivados
	// ============================================================
	const estSeleccionado = $derived<Estudiante | null>(
		estudiantesFiltrados.find((e) => e.curp === curpSeleccionada) ?? null
	);
	const nombreEstudiante = $derived.by(() => {
		const estudiante = estudiantesFiltrados.find((e) => e.curp === curpSeleccionada);
		return estudiante
			? `${estudiante.nombres} ${estudiante.apellidoPaterno}`
			: 'Seleccionar';
	});

	const motivoSeleccionado = $derived(motivos.find((m) => m.id === motivoId) ?? null);

	const motivosFiltrados = $derived.by(() => {
		if (!nivelSeveridad) return motivos;
		return motivos.filter((m) => m.nivelSeveridad === nivelSeveridad);
	});

	const motivosPorCategoria = $derived.by(() => {
		const map: Record<string, MotivoIncidencia[]> = {};
		for (const m of motivosFiltrados) (map[m.categoria] ||= []).push(m);
		return map;
	});

	const iniciales = $derived(
		estSeleccionado
			? `${estSeleccionado.nombres[0] ?? ''}${estSeleccionado.apellidoPaterno[0] ?? ''}`.toUpperCase()
			: '?'
	);

	// ============================================================
	// Efecto: limpiar motivo si ya no aplica a la severidad elegida
	// ============================================================
	$effect(() => {
		if (nivelSeveridad && motivoId) {
			const m = motivos.find((x) => x.id === motivoId);
			if (m && m.nivelSeveridad !== nivelSeveridad) {
				motivoId = null;
			}
		}
	});

	// ============================================================
	// Carga catálogo
	// ============================================================
	onMount(async () => {
		try {
			const res = await incidenciasApi.catalogos();
			motivos = res.data;
		} finally {
			cargandoCatalogo = false;
		}
	});

	// ============================================================
	// Búsqueda de estudiantes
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

	function onMotivoChange(value: string) {
		motivoId = Number(value);
		const m = motivos.find((x) => x.id === motivoId);
		if (m) nivelSeveridad = m.nivelSeveridad;
	}

	// ============================================================
	// Submit
	// ============================================================
	function handleSubmit(ev: SubmitEvent) {
		ev.preventDefault();
		errorValidacion = '';
		erroresCampo = {};

		if (!curpSeleccionada) return (errorValidacion = 'Selecciona un estudiante');
		if (!motivoId) return (errorValidacion = 'Selecciona el motivo');
		if (!nivelSeveridad) return (errorValidacion = 'Selecciona el nivel de severidad');
		if (!descripcion.trim()) return (errorValidacion = 'Escribe una descripción');

		datosPendientes = {
			estudianteCurp: curpSeleccionada,
			motivoId,
			descripcion,
			nivelSeveridad,
			personalRegistro: $auth.nombre ?? 'Desconocido'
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
			await incidenciasApi.crear(datosPendientes);
			dialogConfirm = false;
			dialogSuccess = true;
			setTimeout(() => goto('/incidencias'), 2500);
		} catch (err) {
			dialogConfirm = false;
			if (err instanceof ApiError) {
				mensajeError = err.message;
				if (err.errors) {
					erroresCampo = err.errors;
					errorValidacion = Object.values(err.errors).flat().join(' · ');
				}
			} else {
				mensajeError = 'Error inesperado al crear incidencia';
			}
			dialogError = true;
		} finally {
			enviando = false;
		}
	}

	function reintentar() {
		dialogError = false;
		setTimeout(() => (dialogConfirm = true), 150);
	}
</script>

<div class="w-full max-w-7xl mx-auto p-2 flex flex-col gap-5">

	<!-- HEADER -->
	<div class="flex items-center gap-3">
		<div class="flex items-center justify-center size-9 rounded-xl bg-primary/10">
			<FilePlus class="size-5 text-primary" />
		</div>
		<div>
			<h2 class="text-xl font-bold text-primary">Crear Incidencia</h2>
			<p class="text-xs text-slate-500">
				Registra una nueva incidencia para un estudiante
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
			<Alert.Root class="border-blue-200 bg-blue-50/60">
				<Info class="size-4 text-blue-600" />
				<Alert.Title class="text-blue-800">Registrando incidencia</Alert.Title>
				<Alert.Description class="text-blue-700 text-xs">
					Al guardar, si es la primera incidencia del estudiante, se generará su expediente
					automáticamente con folio único.
				</Alert.Description>
			</Alert.Root>

			<!-- ============================================================
			     CARD: ESTUDIANTE
			     ============================================================ -->
			<div class="rounded-2xl border border-slate-200 bg-white shadow-sm overflow-hidden">

				<div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 bg-slate-50/50">
					<div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
						<UserCircle class="size-4 text-primary" />
					</div>
					<div class="flex-1">
						<h3 class="text-sm font-bold text-slate-800">Estudiante</h3>
						<p class="text-[11px] text-slate-500">Busca y selecciona al estudiante involucrado</p>
					</div>
					{#if estSeleccionado}
						<span
							class="text-[10px] font-semibold uppercase tracking-wider
							       px-2.5 py-1 rounded-full bg-emerald-100 text-emerald-700
							       flex items-center gap-1.5"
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
								<Label class="text-xs font-medium text-slate-600">Grado</Label>
								<Select.Root type="single" bind:value={grado}>
									<Select.Trigger class="bg-white border-slate-200 w-full">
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
								<Label class="text-xs font-medium text-slate-600">Grupo</Label>
								<Select.Root type="single" bind:value={grupo}>
									<Select.Trigger class="bg-white border-slate-200 w-full">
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
								class="gap-2 border-slate-200 hover:bg-slate-50"
							>
								{#if buscando}<Loader2 class="size-4 animate-spin" />{:else}<Search class="size-4" />{/if}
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
								<Label class="text-xs font-medium text-slate-600">Selecciona estudiante</Label>
								<Select.Root type="single" bind:value={curpSeleccionada}>
									<Select.Trigger class="bg-white border-slate-200">
										{nombreEstudiante}
									</Select.Trigger>
									<Select.Content>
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
						<!-- ESTUDIANTE SELECCIONADO -->
						<div class="rounded-xl border border-primary/20 bg-primary/5 p-4">
							<div class="flex items-center gap-3 mb-4">
								<div
									class="flex items-center justify-center size-12 rounded-full
									       bg-linear-to-br from-primary to-primary/70
									       text-white font-bold ring-2 ring-white shrink-0"
								>
									{iniciales}
								</div>
								<div class="flex-1 min-w-0">
									<p class="text-sm font-semibold text-slate-800 truncate">
										{estSeleccionado.nombres}
										{estSeleccionado.apellidoPaterno}
										{estSeleccionado.apellidoMaterno ?? ''}
									</p>
									<p class="text-[10px] font-mono text-muted-foreground">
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

							<!-- Grid de datos -->
							<div class="grid grid-cols-1 md:grid-cols-3 gap-3">
								<div class="grid gap-1.5">
									<Label class="text-xs font-medium text-slate-600 flex items-center gap-1.5">
										<IdCard class="size-3" /> CURP
									</Label>
									<Input value={estSeleccionado.curp} disabled class="bg-white font-mono text-xs" />
								</div>
								<div class="grid gap-1.5">
									<Label class="text-xs font-medium text-slate-600">Grado</Label>
									<Input value={`${estSeleccionado.grado}°`} disabled class="bg-white" />
								</div>
								<div class="grid gap-1.5">
									<Label class="text-xs font-medium text-slate-600">Grupo</Label>
									<Input value={estSeleccionado.grupo} disabled class="bg-white" />
								</div>
							</div>
						</div>
					{/if}
				</div>
			</div>

			<!-- ============================================================
			     CARD: DATOS DE LA INCIDENCIA
			     ============================================================ -->
			<div class="rounded-2xl border border-slate-200 bg-white shadow-sm overflow-hidden">

				<div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 bg-slate-50/50">
					<div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
						<FileText class="size-4 text-primary" />
					</div>
					<div class="flex-1">
						<h3 class="text-sm font-bold text-slate-800">Datos de la incidencia</h3>
						<p class="text-[11px] text-slate-500">
							Especifica severidad, motivo y describe lo sucedido
						</p>
					</div>
				</div>

				<div class="p-6 flex flex-col gap-6">

					<!-- SECCIÓN: Severidad -->
					<div class="flex flex-col gap-3">
						<div class="flex items-center gap-2">
							<ShieldAlert class="size-3.5 text-slate-400" />
							<span class="text-[10px] font-bold uppercase tracking-widest text-slate-400">
								Nivel de severidad
							</span>
							{#if motivoSeleccionado}
								<span class="text-[10px] text-slate-400 normal-case font-normal tracking-normal">
									(sugerido: {motivoSeleccionado.nivelSeveridad})
								</span>
							{/if}
							<div class="flex-1 border-b border-slate-100"></div>
						</div>

						<RadioGroup.Root bind:value={nivelSeveridad} class="grid grid-cols-2 sm:grid-cols-4 gap-2">
							<label
								class="relative flex items-center gap-2.5 rounded-lg border p-3 cursor-pointer
								       transition-all duration-150
								       {nivelSeveridad === 'Leve'
								         ? 'border-amber-300 bg-amber-50/60 ring-1 ring-amber-200'
								         : 'border-slate-200 bg-white hover:border-amber-200 hover:bg-amber-50/30'}"
							>
								<RadioGroup.Item value="Leve" id="l" />
								<div class="flex-1 min-w-0">
									<p class="text-xs font-semibold text-slate-700">Leve</p>
								</div>
							</label>

							<label
								class="relative flex items-center gap-2.5 rounded-lg border p-3 cursor-pointer
								       transition-all duration-150
								       {nivelSeveridad === 'Moderado'
								         ? 'border-orange-300 bg-orange-50/60 ring-1 ring-orange-200'
								         : 'border-slate-200 bg-white hover:border-orange-200 hover:bg-orange-50/30'}"
							>
								<RadioGroup.Item value="Moderado" id="m" />
								<div class="flex-1 min-w-0">
									<p class="text-xs font-semibold text-slate-700">Moderado</p>
								</div>
							</label>

							<label
								class="relative flex items-center gap-2.5 rounded-lg border p-3 cursor-pointer
								       transition-all duration-150
								       {nivelSeveridad === 'Grave'
								         ? 'border-rose-300 bg-rose-50/60 ring-1 ring-rose-200'
								         : 'border-slate-200 bg-white hover:border-rose-200 hover:bg-rose-50/30'}"
							>
								<RadioGroup.Item value="Grave" id="g" />
								<div class="flex-1 min-w-0">
									<p class="text-xs font-semibold text-slate-700">Grave</p>
								</div>
							</label>

							<label
								class="relative flex items-center gap-2.5 rounded-lg border p-3 cursor-pointer
								       transition-all duration-150
								       {nivelSeveridad === 'MuyGrave'
								         ? 'border-primary/40 bg-primary/5 ring-1 ring-primary/20'
								         : 'border-slate-200 bg-white hover:border-primary/30 hover:bg-primary/5'}"
							>
								<RadioGroup.Item value="MuyGrave" id="mg" />
								<div class="flex-1 min-w-0">
									<p class="text-xs font-semibold text-slate-700">Muy Grave</p>
								</div>
							</label>
						</RadioGroup.Root>
					</div>

					<!-- SECCIÓN: Motivo -->
					<div class="flex flex-col gap-3">
						<div class="flex items-center gap-2">
							<Tag class="size-3.5 text-slate-400" />
							<span class="text-[10px] font-bold uppercase tracking-widest text-slate-400">
								Motivo de la incidencia
							</span>
							{#if nivelSeveridad}
								<span class="text-[10px] text-slate-400 normal-case font-normal tracking-normal">
									(filtrando por: {nivelSeveridad})
								</span>
							{/if}
							<div class="flex-1 border-b border-slate-100"></div>
						</div>

						{#if cargandoCatalogo}
							<div class="flex items-center justify-center gap-2 py-6 text-sm text-muted-foreground">
								<Loader2 class="size-4 animate-spin" /> Cargando motivos…
							</div>
						{:else if motivosFiltrados.length === 0}
							<div class="rounded-lg border border-dashed border-slate-200 py-6 text-center text-xs text-muted-foreground">
								No hay motivos para el nivel "{nivelSeveridad}".
							</div>
						{:else}
							<Select.Root type="single" onValueChange={onMotivoChange}>
								<Select.Trigger class="bg-white border-slate-200 w-full">
									{motivoSeleccionado?.descripcion ?? 'Selecciona un motivo'}
								</Select.Trigger>
								<Select.Content>
									{#each Object.entries(motivosPorCategoria) as [cat, ms]}
										<Select.Group>
											<Select.GroupHeading>{cat}</Select.GroupHeading>
											{#each ms as m}
												<Select.Item value={String(m.id)}>{m.descripcion}</Select.Item>
											{/each}
										</Select.Group>
									{/each}
								</Select.Content>
							</Select.Root>

							{#if motivoSeleccionado}
								<div class="flex items-center gap-2.5 rounded-lg border border-slate-200 bg-slate-50/60 px-3 py-2.5">
									<div class="flex items-center justify-center size-7 rounded-md bg-white border border-slate-200 shrink-0">
										<Tag class="size-3.5 text-primary" />
									</div>
									<div class="flex-1 min-w-0">
										<p class="text-[10px] uppercase tracking-wider text-slate-400 font-semibold">
											Categoría
										</p>
										<p class="text-xs text-slate-700 font-medium truncate">
											{motivoSeleccionado.categoria}
										</p>
									</div>
									<SeveridadBadge severidad={motivoSeleccionado.nivelSeveridad} />
								</div>
							{/if}
						{/if}
					</div>

					<!-- SECCIÓN: Descripción -->
					<div class="flex flex-col gap-3">
						<div class="flex items-center gap-2">
							<AlertCircle class="size-3.5 text-slate-400" />
							<span class="text-[10px] font-bold uppercase tracking-widest text-slate-400">
								Descripción de los hechos
							</span>
							<div class="flex-1 border-b border-slate-100"></div>
						</div>

						<div class="grid gap-1.5">
							<Textarea
								id="descripcion"
								bind:value={descripcion}
								rows={5}
								class="bg-white border-slate-200 focus-visible:border-primary resize-none"
								placeholder="Describe lo sucedido con el mayor detalle posible: qué pasó, quiénes estuvieron involucrados, cuándo ocurrió…"
							/>
							<p class="text-[10px] text-slate-400">
								{descripcion.length} caracteres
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
					class="border-slate-200 hover:bg-slate-50 px-6"
					href="/incidencias"
				>
					Regresar
				</Button>

				<Dialog.Root bind:open={dialogConfirm}>
					<Button
						type="submit"
						disabled={enviando || !estSeleccionado}
						class="gap-2 bg-primary hover:bg-primary/90 text-white shadow-sm px-6"
					>
						{#if enviando}
							<Loader2 class="size-4 animate-spin" /> Creando…
						{:else}
							<FilePlus class="size-4" /> Crear incidencia
						{/if}
					</Button>

					<Dialog.Content class="sm:max-w-115">
						<form onsubmit={confirmarCreacion}>
							<Dialog.Header>
								<div
									class="flex items-center justify-center size-12 rounded-full
									       bg-primary/10 text-primary mx-auto mb-2"
								>
									<FilePlus class="size-6" />
								</div>
								<Dialog.Title class="font-bold text-center">
									¿Confirmar creación?
								</Dialog.Title>
								<Dialog.Description class="text-center">
									Vas a registrar una incidencia para
									<strong>{estSeleccionado?.nombres} {estSeleccionado?.apellidoPaterno}</strong>.
								</Dialog.Description>
							</Dialog.Header>

							<div class="rounded-lg border border-slate-200 bg-slate-50/60 px-4 py-3 text-xs space-y-2 mb-4">
								<div class="flex items-center justify-between gap-3">
									<span class="text-slate-500">Severidad:</span>
									<SeveridadBadge severidad={nivelSeveridad || ''} />
								</div>
								<div class="flex items-start justify-between gap-3">
									<span class="text-slate-500 shrink-0">Motivo:</span>
									<span class="font-medium text-slate-700 text-right">
										{motivoSeleccionado?.descripcion ?? '—'}
									</span>
								</div>
								<div class="flex items-start justify-between gap-3 pt-1.5 border-t">
									<span class="text-slate-500 shrink-0">Estudiante:</span>
									<span class="font-mono text-[10px] text-slate-700 text-right">
										{estSeleccionado?.curp}
									</span>
								</div>
								<div class="text-slate-500 pt-2 border-t text-[11px] leading-relaxed">
									Al guardar, se notificará a los tutores del estudiante por correo electrónico.
								</div>
							</div>

							<Dialog.Footer>
								<Dialog.Close type="button" class={buttonVariants({ variant: 'outline' })}>
									Cancelar
								</Dialog.Close>
								<Button type="submit" disabled={enviando} class="gap-2">
									{#if enviando}
										<Loader2 class="size-4 animate-spin" /> Guardando…
									{:else}
										<CheckCircle2 class="size-4" /> Sí, crear
									{/if}
								</Button>
							</Dialog.Footer>
						</form>
					</Dialog.Content>
				</Dialog.Root>
			</div>
		</div>

		<!-- ============================================================
		     CARD LATERAL
		     ============================================================ -->
		<div
			class="w-full lg:w-1/3 rounded-2xl border border-slate-200 bg-white shadow-sm
			       mt-4 lg:mt-0 lg:sticky lg:top-4 self-start overflow-hidden"
		>
			<!-- Header -->
			<div class="px-5 py-4 border-b border-slate-100 bg-slate-50/50 flex items-center gap-2.5">
				<div class="flex items-center justify-center size-7 rounded-lg bg-primary/10">
					<FileText class="size-3.5 text-primary" />
				</div>
				<h3 class="text-xs font-bold text-slate-700 uppercase tracking-wider">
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
							       text-white font-bold ring-2 ring-slate-100"
						>
							{iniciales}
						</div>
						<div class="flex-1 min-w-0">
							<p class="text-sm font-semibold text-slate-800 truncate">
								{estSeleccionado.nombres}
								{estSeleccionado.apellidoPaterno}
							</p>
							<p class="text-[10px] font-mono text-muted-foreground truncate">
								{estSeleccionado.curp}
							</p>
						</div>
					</div>

					<!-- Datos del estudiante -->
					<div class="flex flex-col gap-2 text-sm pt-3 border-t border-slate-100">
						<div class="flex justify-between items-center">
							<span class="text-xs text-slate-500 flex items-center gap-1.5">
								<GraduationCap class="size-3" /> Grupo
							</span>
							<span class="text-xs font-medium text-slate-700">
								{estSeleccionado.grado}° {estSeleccionado.grupo}
							</span>
						</div>
					</div>

					<!-- Datos de la incidencia -->
					{#if motivoSeleccionado || nivelSeveridad}
						<div class="flex flex-col gap-2.5 text-sm pt-3 border-t border-slate-100">
							<span class="text-[10px] font-semibold tracking-wider uppercase text-primary/70">
								Incidencia
							</span>

							{#if nivelSeveridad}
								<div class="flex justify-between items-center">
									<span class="text-xs text-slate-500">Severidad</span>
									<SeveridadBadge severidad={nivelSeveridad} />
								</div>
							{/if}

							{#if motivoSeleccionado}
								<div class="flex flex-col gap-1">
									<span class="text-xs text-slate-500">Motivo</span>
									<span class="text-xs text-slate-700 leading-snug">
										{motivoSeleccionado.descripcion}
									</span>
								</div>
								<div class="flex justify-between items-center pt-1.5 border-t border-slate-100">
									<span class="text-xs text-slate-500">Categoría</span>
									<span class="text-[10px] font-medium text-slate-600 truncate max-w-35 text-right">
										{motivoSeleccionado.categoria}
									</span>
								</div>
							{/if}
						</div>
					{/if}

					<!-- Progreso -->
					<div class="pt-3 border-t border-slate-100">
						<div class="flex items-center justify-between mb-2">
							<span class="text-[10px] font-semibold uppercase tracking-wider text-slate-400">
								Progreso
							</span>
							<span class="text-[10px] font-bold text-primary">
								{[
									!!estSeleccionado,
									!!nivelSeveridad,
									!!motivoId,
									!!descripcion.trim()
								].filter(Boolean).length}/4
							</span>
						</div>
						<div class="flex gap-1">
							{#each [0, 1, 2, 3] as i}
								<div
									class="h-1.5 flex-1 rounded-full transition-colors duration-300
									       {[
												!!estSeleccionado,
												!!nivelSeveridad,
												!!motivoId,
												!!descripcion.trim()
											][i]
									         ? 'bg-primary'
									         : 'bg-slate-200'}"
								></div>
							{/each}
						</div>
					</div>
				{:else}
					<div class="flex flex-col items-center justify-center gap-3 py-8 text-center">
						<div class="rounded-full bg-primary/10 p-3">
							<Search class="size-6 text-primary" />
						</div>
						<div>
							<p class="text-sm font-medium text-slate-700">Sin estudiante</p>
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

<StudentSearchModal bind:isOpen={modalBusqueda} onSelect={onStudentSelect} />

<!-- ============================================================
     DIALOG ÉXITO
     ============================================================ -->
<Dialog.Root bind:open={dialogSuccess}>
	<Dialog.Content class="sm:max-w-106.25" showCloseButton={false}>
		<div class="flex flex-col items-center text-center gap-4 py-2">
			<div class="rounded-full bg-emerald-100 p-3">
				<CheckCircle2 class="size-10 text-emerald-600" />
			</div>
			<Dialog.Header class="items-center text-center">
				<Dialog.Title class="text-lg font-bold">Incidencia creada</Dialog.Title>
				<Dialog.Description class="text-sm text-muted-foreground">
					La incidencia se registró correctamente y se notificó a los tutores.
				</Dialog.Description>
			</Dialog.Header>
			<Dialog.Footer class="w-full flex-col-reverse sm:flex-row sm:justify-center gap-2">
				<Button
					variant="outline"
					onclick={() => goto('/incidencias')}
					class="w-full sm:w-auto px-6"
				>
					Ver listado
				</Button>
				<Button
					onclick={() => goto('/incidencias/crear')}
					class="w-full sm:w-auto px-6 gap-2 bg-primary hover:bg-primary/90 text-white"
				>
					<FilePlus class="size-4" /> Crear otra
				</Button>
			</Dialog.Footer>
		</div>
	</Dialog.Content>
</Dialog.Root>

<!-- ============================================================
     DIALOG ERROR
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