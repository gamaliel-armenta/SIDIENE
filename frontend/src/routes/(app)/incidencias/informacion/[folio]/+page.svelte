<script lang="ts">
  import { page } from '$app/stores';
  import { goto } from '$app/navigation';
  import { Button } from '$lib/components/ui/button/index.js';
  import { Badge } from '$lib/components/ui/badge/index.js';
  import {
    Eye, Pencil, CircleCheckBig, Calendar, AlertCircle, Mail,
    FileText, UserCircle, Clock, Hash, MessageSquare, Loader2,
    Fingerprint, IdCard, FileCheck, UserCog, Tag, ClipboardList,
    ShieldCheck, GraduationCap,
  } from '@lucide/svelte/icons';
  import EmptyState from '$lib/components/EmptyState.svelte';
  import { incidenciasApi, estudiantesApi, pdfApi } from '../../../../../lib/api/endpoints.ts';
  import { ApiError } from '../../../../../lib/api/errors.ts';
  import { SEVERIDAD_BADGE, ESTADO_BADGE, ESTADO_LABEL } from '../../../../../lib/utils/incidencias.ts';
  import type { Incidencia, Estudiante } from '../../../../../lib/types/api.ts';

  const folio = $derived($page.params.folio);

  let incidencia = $state<Incidencia | null>(null);
  let estudiante = $state<Estudiante | null>(null);
  let cargando = $state(true);
  let error = $state('');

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

  async function descargarPdf() {
    if (!incidencia) return;
    try {
      await pdfApi.descargarIncidencia(String(incidencia.id));
    } catch {
      alert('Error al descargar');
    }
  }
</script>

<div class="w-full max-w-7xl mx-auto p-2 flex flex-col gap-5">

  <!-- HEADER -->
  <div class="flex items-center gap-3">
    <div class="flex items-center justify-center size-9 rounded-xl bg-primary/10">
      <FileText class="size-5 text-primary" />
    </div>
    <div>
      <h2 class="text-xl font-bold text-primary">Información de la Incidencia</h2>
      <p class="text-xs text-slate-500 dark:text-slate-400">
        Consulta el detalle, estudiante y acuerdos asociados
      </p>
    </div>
  </div>

  {#if cargando}
    <div class="flex items-center justify-center gap-2 py-16 text-sm text-muted-foreground">
      <Loader2 class="size-4 animate-spin" /> Cargando…
    </div>
  {:else if error || !incidencia}
    <EmptyState icono="documento" variante="error"
      titulo="No pudimos cargar la incidencia"
      descripcion={error || 'Incidencia no encontrada'}
      accionLabel="Reintentar" onAccion={() => location.reload()} />
  {:else}

    <div class="flex flex-col lg:flex-row gap-6 items-start w-full">
      <div class="flex-1 w-full flex flex-col gap-5 lg:w-2/3">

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
                <span class="font-mono text-xs text-slate-500 dark:text-slate-400">#{incidencia.id}</span>
                <Badge class={SEVERIDAD_BADGE[incidencia.nivelSeveridad]}>{incidencia.nivelSeveridad}</Badge>
                <span class="inline-block text-[10px] font-semibold uppercase tracking-wider px-2 py-0.5 rounded-full {ESTADO_BADGE[incidencia.estado as keyof typeof ESTADO_BADGE]}">
                  {ESTADO_LABEL[incidencia.estado as keyof typeof ESTADO_BADGE]}
                </span>
              </h3>
              <p class="text-[11px] text-slate-500 dark:text-slate-400 truncate">
                {incidencia.motivoDescripcion}
              </p>
            </div>
          </div>

          <div class="p-6 flex flex-col gap-6">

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
                    #{incidencia.folio}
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
                    <FileCheck class="size-3" /> Folio expediente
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

            <div class="flex flex-col gap-3">
              <div class="flex items-center gap-2">
                <Tag class="size-3.5 text-slate-400" />
                <span class="text-[10px] font-bold uppercase tracking-widest text-slate-400 dark:text-slate-500">
                  Motivo y severidad
                </span>
                <div class="flex-1 border-b border-slate-100 dark:border-slate-800"></div>
              </div>

              <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div class="grid gap-1.5">
                  <span class="text-xs font-medium text-slate-600 dark:text-slate-400">Severidad</span>
                  <Badge class={SEVERIDAD_BADGE[incidencia.nivelSeveridad] + ' w-fit'}>
                    {incidencia.nivelSeveridad}
                  </Badge>
                </div>
                <div class="grid gap-1.5">
                  <span class="text-xs font-medium text-slate-600 dark:text-slate-400">Motivo</span>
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

            <div class="p-6 flex flex-col gap-4">
              <div class="rounded-xl border border-primary/20 bg-primary/5 p-4">
                <div class="flex items-center gap-3">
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
              </div>

              <div class="flex justify-end">
                <Button variant="outline" size="sm"
                  class="border-slate-200 dark:border-slate-800 hover:bg-slate-50 dark:hover:bg-slate-800"
                  href="/estudiantes/informacion/{estudiante.curp}">
                  <Eye class="size-4 mr-1" /> Ver estudiante
                </Button>
              </div>
            </div>
          </div>
        {/if}

        <!-- ============================================================
             CARD: ACUERDOS
             ============================================================ -->
        <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
            <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
              <MessageSquare class="size-4 text-primary" />
            </div>
            <div class="flex-1">
              <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100 flex items-center gap-2">
                Acuerdos relacionados
                {#if (incidencia.acuerdos?.length ?? 0) > 0}
                  <span class="inline-flex items-center gap-1 px-2 py-0.5 rounded-full
                               bg-primary/10 text-primary text-[10px] font-bold">
                    {incidencia.acuerdos?.length}
                  </span>
                {/if}
              </h3>
              <p class="text-[11px] text-slate-500 dark:text-slate-400">
                Compromisos establecidos a partir de esta incidencia
              </p>
            </div>
          </div>

          <div class="p-6">
            {#if !incidencia.acuerdos || incidencia.acuerdos.length === 0}
              <div class="rounded-xl border border-dashed border-slate-200 dark:border-slate-800 py-8 text-center text-sm text-muted-foreground">
                Aún no hay acuerdos asociados.
              </div>
            {:else}
              <div class="flex flex-col gap-2">
                {#each incidencia.acuerdos as a (a.id)}
                  <div class="rounded-lg border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 px-4 py-3">
                    <div class="flex items-start gap-3">
                      <div class="mt-0.5 size-5 rounded-full bg-emerald-100 dark:bg-emerald-950 text-emerald-600 dark:text-emerald-400 flex items-center justify-center shrink-0">
                        <CircleCheckBig class="size-3" />
                      </div>
                      <div class="flex-1">
                        <p class="text-sm text-slate-700 dark:text-slate-300">{a.descripcion}</p>
                        <p class="text-xs text-muted-foreground mt-1">
                          {a.estatus} · {new Date(a.fechaCreacion).toLocaleDateString()}
                        </p>
                      </div>
                    </div>
                  </div>
                {/each}
              </div>
            {/if}
          </div>
        </div>
      </div>

      <!-- SIDEBAR -->
      <div class="w-full lg:w-1/3 rounded-2xl border border-slate-200 dark:border-slate-800
                  bg-white dark:bg-slate-900 shadow-sm lg:sticky lg:top-4 self-start overflow-hidden">

        <div class="px-5 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30 flex items-center gap-2.5">
          <div class="flex items-center justify-center size-7 rounded-lg bg-primary/10">
            <FileText class="size-3.5 text-primary" />
          </div>
          <h3 class="text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider">
            Resumen
          </h3>
        </div>

        <div class="p-5 flex flex-col gap-4">

          <div class="flex flex-col gap-1.5">
            <span class="text-[10px] font-semibold uppercase tracking-wider text-primary/70">
              Motivo
            </span>
            <p class="text-sm font-semibold text-slate-800 dark:text-slate-100 leading-snug">
              {incidencia.motivoDescripcion}
            </p>
            <span class="inline-block w-fit text-[10px] font-semibold uppercase px-2 py-0.5 rounded-full {ESTADO_BADGE[incidencia.estado as keyof typeof ESTADO_BADGE]}">
              {ESTADO_LABEL[incidencia.estado as keyof typeof ESTADO_BADGE]}
            </span>
          </div>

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

          <div class="flex flex-col gap-2.5 text-sm pt-3 border-t border-slate-100 dark:border-slate-800">
            <span class="text-[10px] font-semibold tracking-wider uppercase text-primary/70">
              Detalles
            </span>

            <div class="flex justify-between items-center">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <Hash class="size-3" /> Folio
              </span>
              <span class="text-xs font-mono font-medium text-slate-700 dark:text-slate-200">
                #{incidencia.id}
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
                <AlertCircle class="size-3" /> Severidad
              </span>
              <Badge class={SEVERIDAD_BADGE[incidencia.nivelSeveridad]}>
                {incidencia.nivelSeveridad}
              </Badge>
            </div>
          </div>

          <div class="flex flex-col gap-2 pt-3 border-t border-slate-100 dark:border-slate-800">
            {#if incidencia.estado === 'PENDIENTE'}
              <Button class="gap-2 w-full bg-primary hover:bg-primary/90 text-white"
                href="/incidencias/validar/{incidencia.folio}">
                <CircleCheckBig class="size-4" /> Validar incidencia
              </Button>
            {/if}
            <Button variant="outline"
              class="border-slate-200 dark:border-slate-800 hover:bg-slate-50 dark:hover:bg-slate-800 w-full gap-2"
              onclick={descargarPdf}>
              <FileText class="size-4" /> Descargar PDF
            </Button>
            <Button variant="outline"
              class="border-slate-200 dark:border-slate-800 hover:bg-slate-50 dark:hover:bg-slate-800 w-full gap-2"
              href="/incidencias">
              <Pencil class="size-4" /> Regresar
            </Button>
          </div>
        </div>
      </div>
    </div>
  {/if}
</div>