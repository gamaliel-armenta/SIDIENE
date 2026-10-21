<script lang="ts">
  import { page } from '$app/stores';
  import { goto } from '$app/navigation';
  import { Button, buttonVariants } from '$lib/components/ui/button/index.js';
  import { Input } from '$lib/components/ui/input/index.js';
  import { Label } from '$lib/components/ui/label/index.js';
  import { Textarea } from '$lib/components/ui/textarea/index.js';
  import { Badge } from '$lib/components/ui/badge/index.js';
  import * as Select from '$lib/components/ui/select/index.js';
  import * as Dialog from '$lib/components/ui/dialog/index.js';
  import * as Alert from '$lib/components/ui/alert/index.js';
  import {
    Loader2, Save, MessageSquarePlus, ArrowRight, CheckCircle2, XCircle,
    AlertTriangle, Info, FileText, Building2, User, Calendar, Clock,
    UserCircle, Hash, MessageSquare, Send, FileCheck,
  } from '@lucide/svelte/icons';
  import EmptyState from '$lib/components/EmptyState.svelte';
  import { canalizacionesApi } from '../../../../../lib/api/endpoints.ts';
  import { ApiError } from '../../../../../lib/api/errors.ts';
  import { colorEstado, ESTADO_CANALIZACION, ESTADOS_ORDEN } from '../../../../../lib/utils/canalizaciones.ts';
  import type { Canalizacion, EstadoCanalizacion } from '../../../../../lib/types/api.ts';

  const folio = $derived($page.params.folio);

  let canalizacion = $state<Canalizacion | null>(null);
  let cargando = $state(true);
  let error = $state('');

  // ============================================================
  // Cambiar estado
  // ============================================================
  let nuevoEstado = $state<EstadoCanalizacion | ''>('');
  let guardandoEstado = $state(false);
  let dialogConfirmEstado = $state(false);
  let dialogSuccessEstado = $state(false);
  let dialogErrorEstado = $state(false);
  let mensajeErrorEstado = $state('');

  // ============================================================
  // Agregar evento
  // ============================================================
  let eventoTitulo = $state('');
  let eventoDescripcion = $state('');
  let eventoTipo = $state<'info' | 'success' | 'warning' | 'danger'>('info');
  let guardandoEvento = $state(false);
  let dialogConfirmEvento = $state(false);
  let dialogSuccessEvento = $state(false);
  let dialogErrorEvento = $state(false);
  let mensajeErrorEvento = $state('');

  // ============================================================
  // Derivados
  // ============================================================
  const estActual = $derived(canalizacion ? colorEstado(canalizacion.estado) : null);

  const estNuevo = $derived(
    nuevoEstado ? colorEstado(nuevoEstado as EstadoCanalizacion) : null
  );

  const cambioEstado = $derived(!!nuevoEstado && nuevoEstado !== canalizacion?.estado);

  const fechaCreacion = $derived(
    canalizacion ? new Date(canalizacion.fechaCreacion).toLocaleString() : '—'
  );
  const fechaUltimaAct = $derived(
    canalizacion ? new Date(canalizacion.fechaUltimaActualizacion).toLocaleString() : '—'
  );

  // ============================================================
  // Cargar
  // ============================================================
  async function cargar() {
    if (!folio) return;
    cargando = true;
    error = '';
    try {
      const res = await canalizacionesApi.obtener(folio);
      canalizacion = res.data;
      nuevoEstado = res.data.estado;
    } catch (err) {
      error = err instanceof ApiError ? err.message : 'Error al cargar';
    } finally {
      cargando = false;
    }
  }

  $effect(() => {
    cargar();
  });

  // ============================================================
  // Handlers
  // ============================================================
  function handleSubmitEstado(e: SubmitEvent) {
    e.preventDefault();
    if (!nuevoEstado || !canalizacion || nuevoEstado === canalizacion.estado) return;
    dialogConfirmEstado = true;
  }

  async function confirmarEstado(e: SubmitEvent) {
    e.preventDefault();
    if (!nuevoEstado || !canalizacion) return;

    guardandoEstado = true;
    mensajeErrorEstado = '';
    try {
      const res = await canalizacionesApi.avanzarEstado(
        canalizacion.folio,
        nuevoEstado as EstadoCanalizacion
      );
      canalizacion = res.data;
      dialogConfirmEstado = false;
      dialogSuccessEstado = true;
    } catch (err) {
      mensajeErrorEstado = err instanceof ApiError ? err.message : 'Error al actualizar';
      dialogConfirmEstado = false;
      dialogErrorEstado = true;
    } finally {
      guardandoEstado = false;
    }
  }

  function handleSubmitEvento(e: SubmitEvent) {
    e.preventDefault();
    if (!eventoTitulo.trim()) return;
    dialogConfirmEvento = true;
  }

  async function confirmarEvento(e: SubmitEvent) {
    e.preventDefault();
    if (!canalizacion || !eventoTitulo.trim()) return;

    guardandoEvento = true;
    mensajeErrorEvento = '';
    try {
      await canalizacionesApi.agregarEvento(canalizacion.folio, {
        titulo: eventoTitulo,
        descripcion: eventoDescripcion,
        tipo: eventoTipo,
      });
      await cargar();
      eventoTitulo = '';
      eventoDescripcion = '';
      eventoTipo = 'info';
      dialogConfirmEvento = false;
      dialogSuccessEvento = true;
    } catch (err) {
      mensajeErrorEvento = err instanceof ApiError ? err.message : 'Error al agregar';
      dialogConfirmEvento = false;
      dialogErrorEvento = true;
    } finally {
      guardandoEvento = false;
    }
  }

  function reintentarEstado() {
    dialogErrorEstado = false;
    setTimeout(() => (dialogConfirmEstado = true), 150);
  }
  function reintentarEvento() {
    dialogErrorEvento = false;
    setTimeout(() => (dialogConfirmEvento = true), 150);
  }

  const etiquetaTipo = (t: string) =>
    t === 'info' ? 'Información'
    : t === 'success' ? 'Éxito'
    : t === 'warning' ? 'Advertencia'
    : 'Crítico';
</script>

<div class="w-full max-w-7xl mx-auto p-2 flex flex-col gap-5">

  <!-- HEADER -->
  <div class="flex items-center gap-3">
    <div class="flex items-center justify-center size-9 rounded-xl bg-primary/10">
      <ArrowRight class="size-5 text-primary" />
    </div>
    <div>
      <h2 class="text-xl font-bold text-primary">Actualizar Canalización</h2>
      <p class="text-xs text-slate-500 dark:text-slate-400">
        Cambia el estado y agrega eventos al timeline
      </p>
    </div>
  </div>

  {#if cargando}
    <div class="flex items-center justify-center gap-2 py-16 text-sm text-muted-foreground">
      <Loader2 class="size-4 animate-spin" /> Cargando canalización…
    </div>
  {:else if error || !canalizacion}
    <EmptyState icono="documento" variante="error"
      titulo="No pudimos cargar la canalización"
      descripcion={error || 'Canalización no encontrada'}
      accionLabel="Regresar" accionHref="/canalizaciones/seguimiento" />
  {:else}

    <!-- INFO BANNER -->
    <Alert.Root class="border-blue-200 bg-blue-50/60 dark:border-blue-900 dark:bg-blue-950/40">
      <Info class="size-4 text-blue-600 dark:text-blue-400" />
      <Alert.Title class="text-blue-800 dark:text-blue-300">Gestionando canalización {canalizacion.folio}</Alert.Title>
      <Alert.Description class="text-blue-700 dark:text-blue-400/90 text-xs">
        Puedes cambiar el estado de la canalización y agregar eventos al timeline.
        Los cambios se guardan por separado.
      </Alert.Description>
    </Alert.Root>

    <div class="flex flex-col lg:flex-row gap-6 items-start w-full">
      <div class="flex-1 w-full flex flex-col gap-5 lg:w-2/3">

        <!-- ============================================================
             CARD: INFORMACIÓN DE LA CANALIZACIÓN
             ============================================================ -->
        <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
            <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
              <FileText class="size-4 text-primary" />
            </div>
            <div class="flex-1 min-w-0">
              <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100 flex items-center gap-2 flex-wrap">
                <span class="font-mono text-xs text-slate-500 dark:text-slate-400">{canalizacion.folio}</span>
                {#if estActual}
                  <span class="text-[10px] font-semibold uppercase px-2 py-0.5 rounded-full {estActual.bg} {estActual.text}">
                    {estActual.label}
                  </span>
                {/if}
              </h3>
              <p class="text-[11px] text-slate-500 dark:text-slate-400 truncate">
                {canalizacion.motivo}
              </p>
            </div>
          </div>

          <div class="p-6 flex flex-col gap-6">

            <!-- SECCIÓN: Identificación -->
            <div class="flex flex-col gap-3">
              <div class="flex items-center gap-2">
                <Hash class="size-3.5 text-slate-400" />
                <span class="text-[10px] font-bold uppercase tracking-widest text-slate-400 dark:text-slate-500">
                  Identificación
                </span>
                <div class="flex-1 border-b border-slate-100 dark:border-slate-800"></div>
              </div>

              <div class="grid grid-cols-1 md:grid-cols-2 gap-x-8 gap-y-1">
                <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                  <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                    <Hash class="size-3" /> Folio
                  </span>
                  <span class="text-xs font-mono font-medium text-slate-700 dark:text-slate-200">
                    {canalizacion.folio}
                  </span>
                </div>
                <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                  <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                    <UserCircle class="size-3" /> Estudiante
                  </span>
                  <span class="text-xs font-medium text-slate-700 dark:text-slate-200 truncate max-w-50 text-right">
                    {canalizacion.estudianteNombre}
                  </span>
                </div>
                <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                  <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                    <Building2 class="size-3" /> Departamento
                  </span>
                  <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                    {canalizacion.departamento}
                  </span>
                </div>
                <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                  <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                    <User class="size-3" /> Recibe
                  </span>
                  <span class="text-xs font-medium text-slate-700 dark:text-slate-200 truncate max-w-50 text-right">
                    {canalizacion.personaRecibe}
                  </span>
                </div>
              </div>
            </div>

            <!-- SECCIÓN: Motivo -->
            <div class="flex flex-col gap-3">
              <div class="flex items-center gap-2">
                <AlertTriangle class="size-3.5 text-slate-400" />
                <span class="text-[10px] font-bold uppercase tracking-widest text-slate-400 dark:text-slate-500">
                  Motivo
                </span>
                <div class="flex-1 border-b border-slate-100 dark:border-slate-800"></div>
              </div>

              <p class="text-sm font-semibold text-slate-800 dark:text-slate-100">
                {canalizacion.motivo}
              </p>
            </div>

          </div>
        </div>

        <!-- ============================================================
             CARD: CAMBIAR ESTADO
             ============================================================ -->
        <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
            <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
              <Send class="size-4 text-primary" />
            </div>
            <div class="flex-1">
              <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100">Cambiar estado</h3>
              <p class="text-[11px] text-slate-500 dark:text-slate-400">
                Avanza la canalización al siguiente estado del flujo
              </p>
            </div>
          </div>

          <div class="p-6 flex flex-col gap-6">

            <!-- Estado actual → nuevo -->
            <div class="flex flex-col gap-3">
              <div class="flex items-center gap-2">
                <ArrowRight class="size-3.5 text-slate-400" />
                <span class="text-[10px] font-bold uppercase tracking-widest text-slate-400 dark:text-slate-500">
                  Transición
                </span>
                <div class="flex-1 border-b border-slate-100 dark:border-slate-800"></div>
              </div>

              <div class="flex items-center gap-3 flex-wrap">
                {#if estActual}
                  <div class="flex flex-col items-center gap-1.5 rounded-xl border border-slate-200 dark:border-slate-800 bg-slate-50/60 dark:bg-slate-800/50 px-4 py-3 min-w-35">
                    <span class="text-[9px] font-bold uppercase tracking-wider text-slate-400">Actual</span>
                    <span class="text-[10px] font-semibold uppercase px-2 py-0.5 rounded-full {estActual.bg} {estActual.text}">
                      {estActual.label}
                    </span>
                  </div>
                {/if}

                <ArrowRight class="size-4 text-slate-400 shrink-0" />

                <div class="flex flex-col items-center gap-1.5 rounded-xl border px-4 py-3 min-w-35
                            {cambioEstado
                              ? 'border-primary/30 bg-primary/5'
                              : 'border-dashed border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900'}">
                  <span class="text-[9px] font-bold uppercase tracking-wider text-slate-400">Nuevo</span>
                  {#if estNuevo && cambioEstado}
                    <span class="text-[10px] font-semibold uppercase px-2 py-0.5 rounded-full {estNuevo.bg} {estNuevo.text}">
                      {estNuevo.label}
                    </span>
                  {:else}
                    <span class="text-[10px] text-slate-400 font-medium">Sin definir</span>
                  {/if}
                </div>
              </div>
            </div>

            <!-- Selector -->
            <form onsubmit={handleSubmitEstado} class="flex flex-col gap-4">
              <div class="grid gap-1.5">
                <Label class="text-xs font-medium text-slate-600 dark:text-slate-400">
                  Nuevo estado <span class="text-rose-500">*</span>
                </Label>
                <Select.Root type="single" bind:value={nuevoEstado}>
                  <Select.Trigger class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 w-full">
                    {nuevoEstado
                      ? ESTADO_CANALIZACION[nuevoEstado as EstadoCanalizacion].label
                      : 'Seleccione'}
                  </Select.Trigger>
                  <Select.Content>
                    {#each ESTADOS_ORDEN as e}
                      <Select.Item value={e}>{ESTADO_CANALIZACION[e].label}</Select.Item>
                    {/each}
                    <Select.Item value="CANCELADA">Cancelada</Select.Item>
                  </Select.Content>
                </Select.Root>
              </div>

              <div class="flex justify-end">
                <Button type="submit" disabled={guardandoEstado || !cambioEstado} class="gap-2">
                  {#if guardandoEstado}
                    <Loader2 class="size-4 animate-spin" /> Guardando…
                  {:else}
                    <Save class="size-4" /> Guardar cambio
                  {/if}
                </Button>
              </div>
            </form>

          </div>
        </div>

        <!-- ============================================================
             CARD: AGREGAR EVENTO
             ============================================================ -->
        <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
            <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
              <MessageSquarePlus class="size-4 text-primary" />
            </div>
            <div class="flex-1">
              <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100">Agregar evento al timeline</h3>
              <p class="text-[11px] text-slate-500 dark:text-slate-400">
                Registra un seguimiento, entrevista o nota
              </p>
            </div>
          </div>

          <div class="p-6 flex flex-col gap-6">

            <!-- SECCIÓN: Detalles -->
            <div class="flex flex-col gap-3">
              <div class="flex items-center gap-2">
                <MessageSquare class="size-3.5 text-slate-400" />
                <span class="text-[10px] font-bold uppercase tracking-widest text-slate-400 dark:text-slate-500">
                  Detalles del evento
                </span>
                <div class="flex-1 border-b border-slate-100 dark:border-slate-800"></div>
              </div>

              <form onsubmit={handleSubmitEvento} class="flex flex-col gap-4">
                <div class="grid gap-1.5">
                  <Label for="titulo" class="text-xs font-medium text-slate-600 dark:text-slate-400">
                    Título del evento <span class="text-rose-500">*</span>
                  </Label>
                  <Input id="titulo" bind:value={eventoTitulo} required
                    placeholder="Ej. Entrevista con tutor"
                    class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 focus-visible:border-primary" />
                </div>

                <div class="grid gap-1.5">
                  <Label for="desc" class="text-xs font-medium text-slate-600 dark:text-slate-400">
                    Descripción
                  </Label>
                  <Textarea id="desc" bind:value={eventoDescripcion} rows={3}
                    class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 focus-visible:border-primary resize-none"
                    placeholder="Describe el evento…" />
                </div>

                <div class="grid gap-1.5 max-w-xs">
                  <Label class="text-xs font-medium text-slate-600 dark:text-slate-400">
                    Tipo de evento
                  </Label>
                  <Select.Root type="single" bind:value={eventoTipo}>
                    <Select.Trigger class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 w-full">
                      {etiquetaTipo(eventoTipo)}
                    </Select.Trigger>
                    <Select.Content>
                      <Select.Item value="info">Información</Select.Item>
                      <Select.Item value="success">Éxito</Select.Item>
                      <Select.Item value="warning">Advertencia</Select.Item>
                      <Select.Item value="danger">Crítico</Select.Item>
                    </Select.Content>
                  </Select.Root>
                </div>

                <div class="flex justify-end">
                  <Button type="submit" disabled={guardandoEvento || !eventoTitulo.trim()} class="gap-2">
                    {#if guardandoEvento}
                      <Loader2 class="size-4 animate-spin" /> Agregando…
                    {:else}
                      <MessageSquarePlus class="size-4" /> Agregar evento
                    {/if}
                  </Button>
                </div>
              </form>
            </div>
          </div>
        </div>
      </div>

      <!-- ============================================================
           CARD LATERAL: RESUMEN
           ============================================================ -->
      <div class="w-full lg:w-1/3 rounded-2xl border border-slate-200 dark:border-slate-800
                  bg-white dark:bg-slate-900 shadow-sm mt-4 lg:mt-0 lg:sticky lg:top-4 self-start overflow-hidden">

        <div class="px-5 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30 flex items-center gap-2.5">
          <div class="flex items-center justify-center size-7 rounded-lg bg-primary/10">
            <FileText class="size-3.5 text-primary" />
          </div>
          <h3 class="text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider">
            Resumen
          </h3>
        </div>

        <div class="p-5 flex flex-col gap-4">

          <!-- Folio destacado -->
          <div class="flex flex-col gap-1.5">
            <span class="text-[10px] font-semibold uppercase tracking-wider text-primary/70">
              Folio
            </span>
            <p class="font-mono text-sm font-semibold text-slate-800 dark:text-slate-100">
              {canalizacion.folio}
            </p>
            {#if estActual}
              <span class="text-[10px] font-semibold uppercase px-2 py-0.5 rounded-full {estActual.bg} {estActual.text} inline-block w-fit">
                {estActual.label}
              </span>
            {/if}
          </div>

          <!-- Datos -->
          <div class="flex flex-col gap-2.5 text-sm pt-3 border-t border-slate-100 dark:border-slate-800">
            <span class="text-[10px] font-semibold tracking-wider uppercase text-primary/70">
              Detalles
            </span>

            <div class="flex justify-between items-center">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <UserCircle class="size-3" /> Estudiante
              </span>
              <span class="text-[11px] font-medium text-slate-700 dark:text-slate-200 truncate max-w-37.5 text-right">
                {canalizacion.estudianteNombre}
              </span>
            </div>

            <div class="flex justify-between items-center">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <Building2 class="size-3" /> Departamento
              </span>
              <span class="text-[11px] font-medium text-slate-700 dark:text-slate-200 truncate max-w-37.5 text-right">
                {canalizacion.departamento}
              </span>
            </div>

            <div class="flex justify-between items-center">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <User class="size-3" /> Recibe
              </span>
              <span class="text-[11px] font-medium text-slate-700 dark:text-slate-200 truncate max-w-37.5 text-right">
                {canalizacion.personaRecibe}
              </span>
            </div>
          </div>

          <!-- Fechas -->
          <div class="flex flex-col gap-2.5 text-sm pt-3 border-t border-slate-100 dark:border-slate-800">
            <span class="text-[10px] font-semibold tracking-wider uppercase text-primary/70">
              Fechas
            </span>

            <div class="flex justify-between items-center">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <Calendar class="size-3" /> Creada
              </span>
              <span class="text-[11px] font-medium text-slate-700 dark:text-slate-200">
                {new Date(canalizacion.fechaCreacion).toLocaleDateString()}
              </span>
            </div>

            <div class="flex justify-between items-center">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <Clock class="size-3" /> Última act.
              </span>
              <span class="text-[11px] font-medium text-slate-700 dark:text-slate-200">
                {new Date(canalizacion.fechaUltimaActualizacion).toLocaleDateString()}
              </span>
            </div>
          </div>

          <!-- Acciones -->
          <div class="flex flex-col gap-2 pt-3 border-t border-slate-100 dark:border-slate-800">
            <Button class="gap-2 w-full bg-primary hover:bg-primary/90 text-white"
              href="/canalizaciones/seguimiento/{canalizacion.folio}">
              <FileCheck class="size-4" /> Ver detalle completo
            </Button>
            <Button variant="outline"
              class="border-slate-200 dark:border-slate-800 hover:bg-slate-50 dark:hover:bg-slate-800 w-full"
              href="/canalizaciones/seguimiento">
              Regresar
            </Button>
          </div>
        </div>
      </div>
    </div>
  {/if}
</div>

<!-- ============================================================
     DIALOG CONFIRMAR ESTADO
     ============================================================ -->
<Dialog.Root bind:open={dialogConfirmEstado}>
  <Dialog.Content class="sm:max-w-120">
    <form onsubmit={confirmarEstado}>
      <Dialog.Header>
        <div class="flex items-center justify-center size-12 rounded-full bg-primary/10 text-primary mx-auto mb-2">
          <Send class="size-6" />
        </div>
        <Dialog.Title class="font-bold text-center">¿Confirmar cambio de estado?</Dialog.Title>
        <Dialog.Description class="text-center">
          Vas a cambiar el estado de la canalización <strong>{canalizacion?.folio}</strong>.
        </Dialog.Description>
      </Dialog.Header>

      <div class="rounded-lg border border-slate-200 dark:border-slate-800 bg-slate-50/60 dark:bg-slate-800/50 px-4 py-3 text-xs space-y-2 mb-4">
        <div class="flex items-center justify-between gap-3">
          <span class="text-slate-500 dark:text-slate-400">Estado actual:</span>
          {#if estActual}
            <span class="text-[10px] font-semibold uppercase px-2 py-0.5 rounded-full {estActual.bg} {estActual.text}">
              {estActual.label}
            </span>
          {/if}
        </div>
        <div class="flex items-center justify-between gap-3 pt-1.5 border-t border-slate-200 dark:border-slate-700">
          <span class="text-slate-500 dark:text-slate-400">Nuevo estado:</span>
          {#if estNuevo}
            <span class="text-[10px] font-semibold uppercase px-2 py-0.5 rounded-full {estNuevo.bg} {estNuevo.text}">
              {estNuevo.label}
            </span>
          {/if}
        </div>
      </div>

      <Dialog.Footer>
        <Dialog.Close type="button" class={buttonVariants({ variant: 'outline' })}>
          Cancelar
        </Dialog.Close>
        <Button type="submit" disabled={guardandoEstado} class="gap-2">
          {#if guardandoEstado}
            <Loader2 class="size-4 animate-spin" /> Guardando…
          {:else}
            <CheckCircle2 class="size-4" /> Sí, cambiar
          {/if}
        </Button>
      </Dialog.Footer>
    </form>
  </Dialog.Content>
</Dialog.Root>

<!-- ============================================================
     DIALOG CONFIRMAR EVENTO
     ============================================================ -->
<Dialog.Root bind:open={dialogConfirmEvento}>
  <Dialog.Content class="sm:max-w-120">
    <form onsubmit={confirmarEvento}>
      <Dialog.Header>
        <div class="flex items-center justify-center size-12 rounded-full bg-primary/10 text-primary mx-auto mb-2">
          <MessageSquarePlus class="size-6" />
        </div>
        <Dialog.Title class="font-bold text-center">¿Agregar evento al timeline?</Dialog.Title>
        <Dialog.Description class="text-center">
          Se agregará el evento a la canalización <strong>{canalizacion?.folio}</strong>.
        </Dialog.Description>
      </Dialog.Header>

      <div class="rounded-lg border border-slate-200 dark:border-slate-800 bg-slate-50/60 dark:bg-slate-800/50 px-4 py-3 text-xs space-y-2 mb-4">
        <div class="flex items-start justify-between gap-3">
          <span class="text-slate-500 dark:text-slate-400 shrink-0">Título:</span>
          <span class="font-medium text-slate-700 dark:text-slate-200 text-right">{eventoTitulo}</span>
        </div>
        <div class="flex items-center justify-between gap-3">
          <span class="text-slate-500 dark:text-slate-400">Tipo:</span>
          <span class="font-semibold text-primary">{etiquetaTipo(eventoTipo)}</span>
        </div>
        {#if eventoDescripcion}
          <div class="flex items-start justify-between gap-3 pt-1.5 border-t border-slate-200 dark:border-slate-700">
            <span class="text-slate-500 dark:text-slate-400 shrink-0">Descripción:</span>
            <span class="text-slate-700 dark:text-slate-200 text-right">{eventoDescripcion}</span>
          </div>
        {/if}
      </div>

      <Dialog.Footer>
        <Dialog.Close type="button" class={buttonVariants({ variant: 'outline' })}>
          Cancelar
        </Dialog.Close>
        <Button type="submit" disabled={guardandoEvento} class="gap-2">
          {#if guardandoEvento}
            <Loader2 class="size-4 animate-spin" /> Agregando…
          {:else}
            <MessageSquarePlus class="size-4" /> Sí, agregar
          {/if}
        </Button>
      </Dialog.Footer>
    </form>
  </Dialog.Content>
</Dialog.Root>

<!-- ============================================================
     DIALOG ÉXITO ESTADO
     ============================================================ -->
<Dialog.Root bind:open={dialogSuccessEstado}>
  <Dialog.Content class="sm:max-w-106.25" showCloseButton={false}>
    <div class="flex flex-col items-center text-center gap-4 py-2">
      <div class="rounded-full bg-emerald-100 dark:bg-emerald-950 p-3">
        <CheckCircle2 class="size-10 text-emerald-600 dark:text-emerald-400" />
      </div>
      <Dialog.Header class="items-center text-center">
        <Dialog.Title class="text-lg font-bold">Estado actualizado</Dialog.Title>
        <Dialog.Description class="text-sm text-muted-foreground">
          La canalización se movió a <strong>{estNuevo?.label ?? estActual?.label}</strong>.
        </Dialog.Description>
      </Dialog.Header>
      <Dialog.Footer class="w-full sm:justify-center">
        <Button onclick={() => (dialogSuccessEstado = false)} class="w-full sm:w-auto px-6">
          Aceptar
        </Button>
      </Dialog.Footer>
    </div>
  </Dialog.Content>
</Dialog.Root>

<!-- ============================================================
     DIALOG ÉXITO EVENTO
     ============================================================ -->
<Dialog.Root bind:open={dialogSuccessEvento}>
  <Dialog.Content class="sm:max-w-106.25" showCloseButton={false}>
    <div class="flex flex-col items-center text-center gap-4 py-2">
      <div class="rounded-full bg-emerald-100 dark:bg-emerald-950 p-3">
        <CheckCircle2 class="size-10 text-emerald-600 dark:text-emerald-400" />
      </div>
      <Dialog.Header class="items-center text-center">
        <Dialog.Title class="text-lg font-bold">Evento agregado</Dialog.Title>
        <Dialog.Description class="text-sm text-muted-foreground">
          El evento se agregó correctamente al timeline de la canalización.
        </Dialog.Description>
      </Dialog.Header>
      <Dialog.Footer class="w-full sm:justify-center">
        <Button onclick={() => (dialogSuccessEvento = false)} class="w-full sm:w-auto px-6">
          Aceptar
        </Button>
      </Dialog.Footer>
    </div>
  </Dialog.Content>
</Dialog.Root>

<!-- ============================================================
     DIALOG ERROR ESTADO
     ============================================================ -->
<Dialog.Root bind:open={dialogErrorEstado}>
  <Dialog.Content class="sm:max-w-106.25" showCloseButton={false}>
    <div class="flex flex-col items-center text-center gap-4 py-2">
      <div class="rounded-full bg-destructive/10 p-3">
        <XCircle class="size-10 text-destructive" />
      </div>
      <Dialog.Header class="items-center text-center">
        <Dialog.Title class="text-lg font-bold">No se pudo actualizar</Dialog.Title>
        <Dialog.Description class="text-sm text-muted-foreground">
          {mensajeErrorEstado}
        </Dialog.Description>
      </Dialog.Header>
      <Dialog.Footer class="w-full flex-col-reverse sm:flex-row sm:justify-center gap-2">
        <Button variant="outline" onclick={() => (dialogErrorEstado = false)} class="w-full sm:w-auto px-6">
          Cerrar
        </Button>
        <Button onclick={reintentarEstado} class="w-full sm:w-auto px-6">Reintentar</Button>
      </Dialog.Footer>
    </div>
  </Dialog.Content>
</Dialog.Root>

<!-- ============================================================
     DIALOG ERROR EVENTO
     ============================================================ -->
<Dialog.Root bind:open={dialogErrorEvento}>
  <Dialog.Content class="sm:max-w-106.25" showCloseButton={false}>
    <div class="flex flex-col items-center text-center gap-4 py-2">
      <div class="rounded-full bg-destructive/10 p-3">
        <XCircle class="size-10 text-destructive" />
      </div>
      <Dialog.Header class="items-center text-center">
        <Dialog.Title class="text-lg font-bold">No se pudo agregar</Dialog.Title>
        <Dialog.Description class="text-sm text-muted-foreground">
          {mensajeErrorEvento}
        </Dialog.Description>
      </Dialog.Header>
      <Dialog.Footer class="w-full flex-col-reverse sm:flex-row sm:justify-center gap-2">
        <Button variant="outline" onclick={() => (dialogErrorEvento = false)} class="w-full sm:w-auto px-6">
          Cerrar
        </Button>
        <Button onclick={reintentarEvento} class="w-full sm:w-auto px-6">Reintentar</Button>
      </Dialog.Footer>
    </div>
  </Dialog.Content>
</Dialog.Root>