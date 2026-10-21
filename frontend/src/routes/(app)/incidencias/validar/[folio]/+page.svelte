<script lang="ts">
  import { page } from '$app/stores';
  import { goto } from '$app/navigation';
  import { Button, buttonVariants } from '$lib/components/ui/button/index.js';
  import { Input } from '$lib/components/ui/input/index.js';
  import { Label } from '$lib/components/ui/label/index.js';
  import { Textarea } from '$lib/components/ui/textarea/index.js';
  import * as Dialog from '$lib/components/ui/dialog/index.js';
  import * as Alert from '$lib/components/ui/alert/index.js';
  import { Badge } from '$lib/components/ui/badge/index.js';
  import {
    Loader2, CheckCircle2, XCircle, AlertTriangle, Info, Mail,
    FileText, UserCircle, Search, GraduationCap, Fingerprint,
    IdCard, Hash, Calendar, Clock, UserCog, Tag, AlertCircle,
    ClipboardCheck, ShieldCheck, CircleCheckBig,
  } from '@lucide/svelte/icons';
  import EmptyState from '$lib/components/EmptyState.svelte';
  import SeveridadBadge from '../../crear/severidad-badge.svelte';
  import { incidenciasApi, estudiantesApi } from '../../../../../lib/api/endpoints.ts';
  import { ApiError } from '../../../../../lib/api/errors.ts';
  import { ESTADO_BADGE, ESTADO_LABEL } from '../../../../../lib/utils/incidencias.ts';
  import type { Incidencia, Estudiante } from '../../../../../lib/types/api.ts';

  const folio = $derived($page.params.folio);

  let incidencia = $state<Incidencia | null>(null);
  let estudiante = $state<Estudiante | null>(null);
  let cargando = $state(true);
  let error = $state('');

  let dialogConfirm = $state(false);
  let dialogSuccess = $state(false);
  let dialogError = $state(false);
  let enviando = $state(false);
  let mensajeError = $state('');

  // ============================================================
  // Derivados
  // ============================================================
  const inicialesEstudiante = $derived(
    estudiante
      ? `${estudiante.nombres[0] ?? ''}${estudiante.apellidoPaterno[0] ?? ''}`.toUpperCase()
      : '?'
  );

  const nombreCompletoEstudiante = $derived(
    estudiante
      ? `${estudiante.nombres} ${estudiante.apellidoPaterno} ${estudiante.apellidoMaterno ?? ''}`.trim()
      : ''
  );

  const fechaFormateada = $derived(
    incidencia ? new Date(incidencia.fecha).toLocaleString() : '—'
  );
  const fechaCorta = $derived(
    incidencia ? new Date(incidencia.fecha).toLocaleDateString() : '—'
  );

  const esPendiente = $derived(incidencia?.estado === 'PENDIENTE');
  const esValidado = $derived(incidencia?.estado === 'VALIDADO');

  // ============================================================
  // Carga inicial
  // ============================================================
  $effect(() => {
    if (!folio) return;
    cargando = true;
    error = '';

    incidenciasApi.obtenerPorFolio(folio)
      .then(async (res) => {
        incidencia = res.data;
        try {
          const est = await estudiantesApi.obtener(res.data.estudianteCurp);
          estudiante = est.data;
        } catch { /* opcional */ }
      })
      .catch((err) => {
        error = err instanceof ApiError ? err.message : 'Error al cargar';
      })
      .finally(() => (cargando = false));
  });

  // ============================================================
  // Validar
  // ============================================================
  async function handleValidar(e: SubmitEvent) {
    e.preventDefault();
    if (enviando || !incidencia) return;
    enviando = true;
    mensajeError = '';

    try {
      await incidenciasApi.validar(incidencia.id);
      dialogConfirm = false;
      dialogSuccess = true;
      setTimeout(() => goto('/incidencias'), 2500);
    } catch (err) {
      mensajeError = err instanceof ApiError ? err.message : 'No se pudo validar';
      dialogConfirm = false;
      dialogError = true;
    } finally {
      enviando = false;
    }
  }

  function reintentar() {
    dialogError = false;
    setTimeout(() => (dialogConfirm = true), 150);
  }

  function irAIncidencias() {
    dialogSuccess = false;
    goto('/incidencias');
  }
</script>

<div class="w-full max-w-7xl mx-auto p-2 flex flex-col gap-5">

  <!-- HEADER -->
  <div class="flex items-center gap-3">
    <div class="flex items-center justify-center size-9 rounded-xl bg-primary/10">
      <ClipboardCheck class="size-5 text-primary" />
    </div>
    <div>
      <h2 class="text-xl font-bold text-primary">Validar Incidencia</h2>
      <p class="text-xs text-slate-500 dark:text-slate-400">
        Revisa el detalle y confirma la incidencia registrada
      </p>
    </div>
  </div>

  <!-- ERROR DE CARGA -->
  {#if error}
    <Alert.Root variant="destructive">
      <AlertTriangle class="size-4" />
      <Alert.Title>No se pudo cargar</Alert.Title>
      <Alert.Description>{error}</Alert.Description>
    </Alert.Root>
  {/if}

  {#if cargando}
    <div class="flex items-center justify-center gap-2 py-16 text-sm text-muted-foreground">
      <Loader2 class="size-4 animate-spin" /> Cargando incidencia…
    </div>
  {:else if !incidencia}
    <EmptyState
      icono="documento"
      variante="error"
      titulo="No pudimos cargar la incidencia"
      descripcion="La incidencia no existe o no tenés acceso."
      accionLabel="Regresar"
      accionHref="/incidencias/validar"
    />
  {:else}
    <form onsubmit={handleValidar} class="flex flex-col lg:flex-row gap-6 items-start w-full">
      <div class="flex-1 w-full flex flex-col gap-5 lg:w-2/3">

        <!-- BANNER ESTADO -->
        {#if esPendiente}
          <Alert.Root class="border-blue-200 bg-blue-50/60 dark:border-blue-900 dark:bg-blue-950/40">
            <Info class="size-4 text-blue-600 dark:text-blue-400" />
            <Alert.Title class="text-blue-800 dark:text-blue-300">Revisión de incidencia</Alert.Title>
            <Alert.Description class="text-blue-700 dark:text-blue-400/90 text-xs">
              Verifica que los datos sean correctos. Al validar, no se podrá modificar
              y se notificará a los tutores del estudiante por correo electrónico.
            </Alert.Description>
          </Alert.Root>
        {:else}
          <Alert.Root class="border-emerald-200 bg-emerald-50/60 dark:border-emerald-900 dark:bg-emerald-950/40">
            <CircleCheckBig class="size-4 text-emerald-600 dark:text-emerald-400" />
            <Alert.Title class="text-emerald-800 dark:text-emerald-300">Esta incidencia ya fue validada</Alert.Title>
            <Alert.Description class="text-emerald-700 dark:text-emerald-400/90 text-xs">
              Fue validada previamente por el personal correspondiente. Solo puedes consultarla.
            </Alert.Description>
          </Alert.Root>
        {/if}

        <!-- ============================================================
             CARD: ESTUDIANTE
             ============================================================ -->
        {#if estudiante}
          <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

            <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
              <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
                <UserCircle class="size-4 text-primary" />
              </div>
              <div class="flex-1">
                <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100">Estudiante involucrado</h3>
                <p class="text-[11px] text-slate-500 dark:text-slate-400">
                  Alumno asociado a esta incidencia
                </p>
              </div>
              <Badge class="bg-primary/10 text-primary border-transparent shrink-0">
                {estudiante.grado}° {estudiante.grupo}
              </Badge>
            </div>

            <div class="p-6 flex flex-col gap-6">

              <!-- Identidad -->
              <div class="flex flex-col gap-3">
                <div class="flex items-center gap-2">
                  <Fingerprint class="size-3.5 text-slate-400" />
                  <span class="text-[10px] font-bold uppercase tracking-widest text-slate-400 dark:text-slate-500">
                    Identidad
                  </span>
                  <div class="flex-1 border-b border-slate-100 dark:border-slate-800"></div>
                </div>

                <div class="rounded-xl border border-primary/20 bg-primary/5 p-4">
                  <div class="flex items-center gap-3 mb-4">
                    <div class="flex items-center justify-center size-12 rounded-full shrink-0
                                bg-linear-to-br from-primary to-primary/70
                                text-white font-bold ring-2 ring-white dark:ring-slate-900">
                      {inicialesEstudiante}
                    </div>
                    <div class="flex-1 min-w-0">
                      <p class="text-sm font-semibold text-slate-800 dark:text-slate-100 truncate">
                        {nombreCompletoEstudiante}
                      </p>
                      <p class="text-[10px] font-mono text-muted-foreground truncate">
                        {estudiante.curp}
                      </p>
                    </div>
                  </div>

                  <div class="grid grid-cols-1 md:grid-cols-3 gap-3">
                    <div class="grid gap-1.5">
                      <Label class="text-xs font-medium text-slate-600 dark:text-slate-400 flex items-center gap-1.5">
                        <IdCard class="size-3" /> CURP
                      </Label>
                      <Input value={estudiante.curp} disabled class="bg-white dark:bg-slate-900 font-mono text-xs" />
                    </div>
                    <div class="grid gap-1.5">
                      <Label class="text-xs font-medium text-slate-600 dark:text-slate-400">Grado</Label>
                      <Input value={`${estudiante.grado}°`} disabled class="bg-white dark:bg-slate-900" />
                    </div>
                    <div class="grid gap-1.5">
                      <Label class="text-xs font-medium text-slate-600 dark:text-slate-400">Grupo</Label>
                      <Input value={estudiante.grupo} disabled class="bg-white dark:bg-slate-900" />
                    </div>
                  </div>
                </div>
              </div>

            </div>
          </div>
        {/if}

        <!-- ============================================================
             CARD: DATOS DE LA INCIDENCIA
             ============================================================ -->
        <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
            <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
              <FileText class="size-4 text-primary" />
            </div>
            <div class="flex-1 min-w-0">
              <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100 flex items-center gap-2 flex-wrap">
                <span class="font-mono text-xs text-slate-500 dark:text-slate-400">{incidencia.folio}</span>
                <SeveridadBadge severidad={incidencia.nivelSeveridad} />
                <span class="text-[10px] font-semibold uppercase px-2 py-0.5 rounded-full {ESTADO_BADGE[incidencia.estado as keyof typeof ESTADO_BADGE]}">
                  {ESTADO_LABEL[incidencia.estado as keyof typeof ESTADO_BADGE]}
                </span>
              </h3>
              <p class="text-[11px] text-slate-500 dark:text-slate-400 truncate">
                {incidencia.motivoDescripcion}
              </p>
            </div>
          </div>

          <div class="p-6 flex flex-col gap-6">

            <!-- Identificación -->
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
                    {incidencia.folio}
                  </span>
                </div>
                <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                  <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                    <Clock class="size-3" /> Fecha
                  </span>
                  <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                    {fechaFormateada}
                  </span>
                </div>
                <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                  <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                    <FileText class="size-3" /> Folio expediente
                  </span>
                  <span class="text-xs font-mono font-medium text-slate-700 dark:text-slate-200">
                    {incidencia.folioExpediente ?? '—'}
                  </span>
                </div>
                <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                  <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                    <UserCog class="size-3" /> Registró
                  </span>
                  <span class="text-xs font-medium text-slate-700 dark:text-slate-200 truncate max-w-45 text-right">
                    {incidencia.personalRegistro}
                  </span>
                </div>
              </div>
            </div>

            <!-- Severidad y motivo -->
            <div class="flex flex-col gap-3">
              <div class="flex items-center gap-2">
                <Tag class="size-3.5 text-slate-400" />
                <span class="text-[10px] font-bold uppercase tracking-widest text-slate-400 dark:text-slate-500">
                  Severidad y motivo
                </span>
                <div class="flex-1 border-b border-slate-100 dark:border-slate-800"></div>
              </div>

              <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div class="grid gap-1.5">
                  <Label class="text-xs font-medium text-slate-600 dark:text-slate-400">
                    Nivel de severidad
                  </Label>
                  <div>
                    <SeveridadBadge severidad={incidencia.nivelSeveridad} />
                  </div>
                </div>

                <div class="grid gap-1.5">
                  <Label class="text-xs font-medium text-slate-600 dark:text-slate-400">
                    Motivo
                  </Label>
                  <p class="text-sm font-semibold text-slate-800 dark:text-slate-100">
                    {incidencia.motivoDescripcion}
                  </p>
                  {#if incidencia.motivoCategoria}
                    <p class="text-[10px] text-slate-400 uppercase tracking-wide">
                      {incidencia.motivoCategoria}
                    </p>
                  {/if}
                </div>
              </div>
            </div>

            <!-- Descripción -->
            <div class="flex flex-col gap-3">
              <div class="flex items-center gap-2">
                <AlertCircle class="size-3.5 text-slate-400" />
                <span class="text-[10px] font-bold uppercase tracking-widest text-slate-400 dark:text-slate-500">
                  Descripción de los hechos
                </span>
                <div class="flex-1 border-b border-slate-100 dark:border-slate-800"></div>
              </div>

              <p class="text-sm text-slate-700 dark:text-slate-300 bg-slate-50 dark:bg-slate-800/50
                        rounded-lg p-3 leading-relaxed border border-slate-100 dark:border-slate-800">
                {incidencia.descripcion}
              </p>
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
            href="/incidencias/consultar"
          >
            Regresar
          </Button>

          {#if esPendiente}
            <Dialog.Root bind:open={dialogConfirm}>
              <Button
                type="button"
                onclick={() => (dialogConfirm = true)}
                disabled={enviando}
                class="gap-2 bg-primary hover:bg-primary/90 text-white shadow-sm px-6"
              >
                {#if enviando}
                  <Loader2 class="size-4 animate-spin" /> Validando…
                {:else}
                  <CircleCheckBig class="size-4" /> Validar incidencia
                {/if}
              </Button>

              <Dialog.Content class="sm:max-w-120">
                <form onsubmit={handleValidar}>
                  <Dialog.Header>
                    <div class="flex items-center justify-center size-12 rounded-full bg-primary/10 text-primary mx-auto mb-2">
                      <ShieldCheck class="size-6" />
                    </div>
                    <Dialog.Title class="font-bold text-center">¿Confirmar validación?</Dialog.Title>
                    <Dialog.Description class="text-center">
                      Una vez validada, la incidencia no se podrá modificar.
                    </Dialog.Description>
                  </Dialog.Header>

                  <div class="rounded-lg border border-slate-200 dark:border-slate-800 bg-slate-50/60 dark:bg-slate-800/50 px-4 py-3 text-xs space-y-2 mb-4">
                    <div class="flex items-center justify-between gap-3">
                      <span class="text-slate-500 dark:text-slate-400">Folio:</span>
                      <span class="font-mono text-slate-700 dark:text-slate-200">{incidencia.folio}</span>
                    </div>
                    {#if estudiante}
                      <div class="flex items-start justify-between gap-3">
                        <span class="text-slate-500 dark:text-slate-400 shrink-0">Estudiante:</span>
                        <span class="font-medium text-slate-700 dark:text-slate-200 text-right truncate max-w-55">
                          {nombreCompletoEstudiante}
                        </span>
                      </div>
                    {/if}
                    <div class="flex items-center justify-between gap-3">
                      <span class="text-slate-500 dark:text-slate-400">Severidad:</span>
                      <SeveridadBadge severidad={incidencia.nivelSeveridad} />
                    </div>
                    <div class="flex items-start gap-2 pt-2 border-t border-slate-200 dark:border-slate-700">
                      <Mail class="size-3.5 text-amber-600 dark:text-amber-400 mt-0.5 shrink-0" />
                      <span class="text-[11px] text-amber-700 dark:text-amber-400/90 leading-relaxed">
                        Se enviará un correo electrónico a los tutores del estudiante.
                      </span>
                    </div>
                  </div>

                  <Dialog.Footer>
                    <Dialog.Close type="button" class={buttonVariants({ variant: 'outline' })}>
                      Cancelar
                    </Dialog.Close>
                    <Button type="submit" disabled={enviando} class="gap-2">
                      {#if enviando}
                        <Loader2 class="size-4 animate-spin" /> Validando…
                      {:else}
                        <CircleCheckBig class="size-4" /> Sí, validar
                      {/if}
                    </Button>
                  </Dialog.Footer>
                </form>
              </Dialog.Content>
            </Dialog.Root>
          {:else}
            <div class="rounded-lg border border-emerald-200 bg-emerald-50/60 dark:border-emerald-900 dark:bg-emerald-950/40 px-4 py-2.5 flex items-center gap-2">
              <CheckCircle2 class="size-4 text-emerald-600 dark:text-emerald-400 shrink-0" />
              <span class="text-xs text-emerald-700 dark:text-emerald-400 font-medium">
                Incidencia ya validada
              </span>
            </div>
          {/if}
        </div>
      </div>

      <!-- ============================================================
           CARD LATERAL: RESUMEN
           ============================================================ -->
      <div class="w-full lg:w-1/3 rounded-2xl border border-slate-200 dark:border-slate-800
                  bg-white dark:bg-slate-900 shadow-sm mt-4 lg:mt-0 lg:sticky lg:top-4 self-start overflow-hidden">

        <div class="px-5 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30 flex items-center gap-2.5">
          <div class="flex items-center justify-center size-7 rounded-lg bg-primary/10">
            <ShieldCheck class="size-3.5 text-primary" />
          </div>
          <h3 class="text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider">
            Resumen
          </h3>
        </div>

        <div class="p-5 flex flex-col gap-4">

          <!-- Motivo destacado -->
          <div class="flex flex-col gap-1.5">
            <span class="text-[10px] font-semibold uppercase tracking-wider text-primary/70">
              Motivo
            </span>
            <p class="text-sm font-semibold text-slate-800 dark:text-slate-100 leading-snug">
              {incidencia.motivoDescripcion}
            </p>
            <span class="text-[10px] font-semibold uppercase px-2 py-0.5 rounded-full {ESTADO_BADGE[incidencia.estado as keyof typeof ESTADO_BADGE]} w-fit">
              {ESTADO_LABEL[incidencia.estado as keyof typeof ESTADO_BADGE]}
            </span>
          </div>

          <!-- Estudiante -->
          {#if estudiante}
            <div class="flex items-center gap-3 pt-3 border-t border-slate-100 dark:border-slate-800">
              <div class="flex items-center justify-center size-10 rounded-full shrink-0
                          bg-linear-to-br from-primary to-primary/70
                          text-white font-bold ring-2 ring-slate-100 dark:ring-slate-800">
                {inicialesEstudiante}
              </div>
              <div class="flex-1 min-w-0">
                <p class="text-xs font-semibold text-slate-800 dark:text-slate-100 truncate">
                  {estudiante.nombres} {estudiante.apellidoPaterno}
                </p>
                <p class="text-[10px] font-mono text-muted-foreground truncate">
                  {estudiante.curp}
                </p>
              </div>
            </div>
          {/if}

          <!-- Detalles -->
          <div class="flex flex-col gap-2.5 text-sm pt-3 border-t border-slate-100 dark:border-slate-800">
            <span class="text-[10px] font-semibold tracking-wider uppercase text-primary/70">
              Detalles
            </span>

            <div class="flex justify-between items-center">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <Hash class="size-3" /> Folio
              </span>
              <span class="text-xs font-mono font-medium text-slate-700 dark:text-slate-200">
                {incidencia.folio}
              </span>
            </div>

            <div class="flex justify-between items-center">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <Calendar class="size-3" /> Fecha
              </span>
              <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                {fechaCorta}
              </span>
            </div>

            <div class="flex justify-between items-center">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <AlertTriangle class="size-3" /> Severidad
              </span>
              <SeveridadBadge severidad={incidencia.nivelSeveridad} />
            </div>

            {#if incidencia.folioExpediente}
              <div class="flex justify-between items-center">
                <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                  <FileText class="size-3" /> Expediente
                </span>
                <span class="text-[11px] font-mono font-medium text-slate-700 dark:text-slate-200">
                  {incidencia.folioExpediente}
                </span>
              </div>
            {/if}
          </div>

          <!-- Aviso notificación -->
          {#if esPendiente}
            <div class="rounded-lg border border-amber-200 bg-amber-50/60 dark:border-amber-900 dark:bg-amber-950/40 px-3 py-2.5">
              <div class="flex items-start gap-2">
                <Mail class="size-3.5 text-amber-600 dark:text-amber-400 mt-0.5 shrink-0" />
                <p class="text-[11px] text-amber-700 dark:text-amber-400/90 leading-relaxed">
                  Al validar se enviará un correo a los tutores del estudiante.
                </p>
              </div>
            </div>
          {/if}

          <!-- Flujo -->
          <div class="pt-3 border-t border-slate-100 dark:border-slate-800">
            <div class="flex items-center justify-between mb-2">
              <span class="text-[10px] font-semibold uppercase tracking-wider text-slate-400 dark:text-slate-500">
                Flujo
              </span>
              <span class="text-[10px] font-bold text-primary">
                {esPendiente ? '1/2' : '2/2'}
              </span>
            </div>
            <div class="flex gap-1">
              {#each [0, 1] as i}
                <div
                  class="h-1.5 flex-1 rounded-full transition-colors duration-300
                         {i < (esPendiente ? 1 : 2) ? 'bg-primary' : 'bg-slate-200 dark:bg-slate-800'}"
                ></div>
              {/each}
            </div>
            <div class="flex justify-between text-[10px] text-slate-400 mt-1.5">
              <span>Registrada</span>
              <span>Validada</span>
            </div>
          </div>
        </div>
      </div>
    </form>
  {/if}
</div>

<!-- ============================================================
     DIALOG ÉXITO
     ============================================================ -->
<Dialog.Root bind:open={dialogSuccess}>
  <Dialog.Content class="sm:max-w-106.25" showCloseButton={false}>
    <div class="flex flex-col items-center text-center gap-4 py-2">
      <div class="rounded-full bg-emerald-100 dark:bg-emerald-950 p-3">
        <CheckCircle2 class="size-10 text-emerald-600 dark:text-emerald-400" />
      </div>
      <Dialog.Header class="items-center text-center">
        <Dialog.Title class="text-lg font-bold">Incidencia validada</Dialog.Title>
        <Dialog.Description class="text-sm text-muted-foreground">
          La incidencia <strong>{incidencia?.folio}</strong> se validó correctamente y
          se notificó a los tutores por correo electrónico.
        </Dialog.Description>
      </Dialog.Header>
      <Dialog.Footer class="w-full flex-col-reverse sm:flex-row sm:justify-center gap-2">
        <Button variant="outline" onclick={() => goto('/incidencias/validar')} class="w-full sm:w-auto px-6">
          Validar otra
        </Button>
        <Button onclick={irAIncidencias}
          class="w-full sm:w-auto px-6 gap-2 bg-primary hover:bg-primary/90 text-white">
          <ClipboardCheck class="size-4" /> Ir a incidencias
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
        <Dialog.Title class="text-lg font-bold">No se pudo validar</Dialog.Title>
        <Dialog.Description class="text-sm text-muted-foreground">
          {mensajeError}
        </Dialog.Description>
      </Dialog.Header>
      <Dialog.Footer class="w-full flex-col-reverse sm:flex-row sm:justify-center gap-2">
        <Button variant="outline" onclick={() => (dialogError = false)} class="w-full sm:w-auto px-6">
          Cerrar
        </Button>
        <Button onclick={reintentar} class="w-full sm:w-auto px-6">Reintentar</Button>
      </Dialog.Footer>
    </div>
  </Dialog.Content>
</Dialog.Root>