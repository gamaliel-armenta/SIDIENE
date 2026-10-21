<script lang="ts">
  import { page } from '$app/stores';
  import { goto } from '$app/navigation';
  import { Button } from '$lib/components/ui/button/index.js';
  import { Badge } from '$lib/components/ui/badge/index.js';
  import Loader2 from '@lucide/svelte/icons/loader-2';
  import {
    Eye, Pencil, FileDown, FileText, UserCircle, GraduationCap,
    Calendar, AlertCircle, MessageSquare, Clock, Hash, Users,
    BookOpen, ClipboardList, FileCheck,
  } from '@lucide/svelte/icons';
  import EmptyState from '$lib/components/EmptyState.svelte';
  import { expedientesApi } from '../../../../../lib/api/endpoints.ts';
  import { ApiError } from '../../../../../lib/api/errors.ts';
  import { SEVERIDAD_BADGE, ESTADO_BADGE, ESTADO_LABEL } from '../../../../../lib/utils/incidencias.ts';
  import type { ExpedienteDetalle } from '../../../../../lib/types/api.ts';

  const curp = $derived($page.params.curp);

  let expediente = $state<ExpedienteDetalle | null>(null);
  let cargando = $state(true);
  let error = $state('');
  let descargando = $state(false);

  // ============================================================
  // Derivados
  // ============================================================
  const iniciales = $derived(
    expediente
      ? `${expediente.estudianteNombre.split(' ')[0]?.[0] ?? ''}${expediente.estudianteNombre.split(' ')[1]?.[0] ?? ''}`.toUpperCase()
      : '?'
  );

  const totalIncidencias = $derived(expediente?.incidencias?.length ?? 0);
  const incidenciasLeves = $derived(
    expediente?.incidencias?.filter((i) => i.nivelSeveridad === 'Leve').length ?? 0
  );
  const incidenciasModeradas = $derived(
    expediente?.incidencias?.filter((i) => i.nivelSeveridad === 'Moderado').length ?? 0
  );
  const incidenciasGraves = $derived(
    expediente?.incidencias?.filter(
      (i) => i.nivelSeveridad === 'Grave' || i.nivelSeveridad === 'MuyGrave'
    ).length ?? 0
  );
  const totalAcuerdos = $derived(
    expediente?.incidencias?.reduce((acc, i) => acc + (i.acuerdos?.length ?? 0), 0) ?? 0
  );

  const incidenciasOrdenadas = $derived(
    [...(expediente?.incidencias ?? [])].sort(
      (a, b) => new Date(b.fecha).getTime() - new Date(a.fecha).getTime()
    )
  );

  async function cargar() {
    if (!curp) return;
    cargando = true;
    error = '';
    try {
      const res = await expedientesApi.porEstudiante(curp);
      expediente = res.data;
    } catch (err) {
      error = err instanceof ApiError ? err.message : 'Error al cargar el expediente';
    } finally {
      cargando = false;
    }
  }

  async function descargarPdf() {
    if (!expediente) return;
    descargando = true;
    try {
      await expedientesApi.descargarPdf(expediente.folio);
    } catch { /* silencioso */ }
    finally { descargando = false; }
  }

  $effect(() => {
    if (curp) cargar();
  });

  function formatearFecha(iso: string | undefined) {
    if (!iso) return '—';
    return new Date(iso).toLocaleDateString('es-MX', {
      day: '2-digit', month: 'short', year: 'numeric',
    });
  }

  function formatearFechaHora(iso: string | undefined) {
    if (!iso) return '—';
    return new Date(iso).toLocaleString('es-MX', {
      day: '2-digit', month: 'short', year: 'numeric',
      hour: '2-digit', minute: '2-digit',
    });
  }

  function colorEstadoAcuerdo(estatus: string) {
    switch (estatus?.toUpperCase()) {
      case 'CERRADO':    return 'bg-emerald-100 text-emerald-700 dark:bg-emerald-950 dark:text-emerald-300';
      case 'EN_PROCESO': return 'bg-amber-100 text-amber-700 dark:bg-amber-950 dark:text-amber-300';
      case 'ABIERTO':    return 'bg-blue-100 text-blue-700 dark:bg-blue-950 dark:text-blue-300';
      default:           return 'bg-slate-100 text-slate-600 dark:bg-slate-800 dark:text-slate-300';
    }
  }
</script>

<div class="w-full max-w-7xl mx-auto p-2 flex flex-col gap-5">

  <!-- HEADER -->
  <div class="flex items-center gap-3">
    <div class="flex items-center justify-center size-9 rounded-xl bg-primary/10">
      <FileCheck class="size-5 text-primary" />
    </div>
    <div>
      <h2 class="text-xl font-bold text-primary">Información del Expediente</h2>
      <p class="text-xs text-slate-500 dark:text-slate-400">
        Consulta el detalle completo del expediente y sus incidencias
      </p>
    </div>
  </div>

  {#if cargando}
    <div class="flex items-center justify-center gap-2 py-16 text-sm text-muted-foreground">
      <Loader2 class="size-4 animate-spin" /> Cargando expediente…
    </div>
  {:else if error}
    <EmptyState icono="documento" variante="error"
      titulo="No pudimos cargar el expediente"
      descripcion={error}
      accionLabel="Reintentar" onAccion={cargar} />
  {:else if !expediente}
    <EmptyState icono="buscar"
      titulo="Expediente no encontrado"
      descripcion="El expediente que buscas no existe o fue eliminado del sistema."
      accionLabel="Regresar al listado" accionHref="/expedientes" />
  {:else}
    <div class="flex flex-col lg:flex-row gap-6 items-start w-full">
      <div class="flex-1 w-full flex flex-col gap-5 lg:w-2/3">

        <!-- ============================================================
             CARD: DATOS DEL ESTUDIANTE
             ============================================================ -->
        <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
            <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
              <UserCircle class="size-4 text-primary" />
            </div>
            <div class="flex-1 min-w-0">
              <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100 flex items-center gap-2 flex-wrap">
                <span class="font-mono text-xs text-slate-500 dark:text-slate-400">{expediente.folio}</span>
              </h3>
              <p class="text-[11px] text-slate-500 dark:text-slate-400 truncate">
                {expediente.estudianteNombre}
              </p>
            </div>
            <Badge class="bg-primary/10 text-primary border-transparent shrink-0">
              {expediente.grado}° {expediente.grupo}
            </Badge>
          </div>

          <div class="p-6 flex flex-col gap-6">

            <div class="rounded-xl border border-primary/20 bg-primary/5 p-4">
              <div class="flex items-center gap-3">
                <div class="flex items-center justify-center size-12 rounded-full shrink-0
                            bg-linear-to-br from-primary to-primary/70
                            text-white font-bold ring-2 ring-white dark:ring-slate-900">
                  {iniciales}
                </div>
                <div class="flex-1 min-w-0">
                  <p class="text-sm font-semibold text-slate-800 dark:text-slate-100 truncate">
                    {expediente.estudianteNombre}
                  </p>
                  <p class="text-[10px] font-mono text-muted-foreground truncate">
                    {expediente.estudianteCurp}
                  </p>
                </div>
              </div>
            </div>

            <div class="flex flex-col gap-3">
              <div class="flex items-center gap-2">
                <UserCircle class="size-3.5 text-slate-400" />
                <span class="text-[10px] font-bold uppercase tracking-widest text-slate-400 dark:text-slate-500">
                  Datos del estudiante
                </span>
                <div class="flex-1 border-b border-slate-100 dark:border-slate-800"></div>
              </div>

              <div class="grid grid-cols-1 md:grid-cols-2 gap-x-8 gap-y-1">
                <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                  <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                    <Hash class="size-3" /> CURP
                  </span>
                  <span class="text-xs font-mono font-medium text-slate-700 dark:text-slate-200">
                    {expediente.estudianteCurp}
                  </span>
                </div>
                <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                  <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                    <GraduationCap class="size-3" /> Grado y Grupo
                  </span>
                  <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                    {expediente.grado}° {expediente.grupo}
                  </span>
                </div>
                <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800 md:col-span-2">
                  <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                    <Calendar class="size-3" /> Creado
                  </span>
                  <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                    {formatearFecha(expediente.fechaCreacion)}
                  </span>
                </div>
              </div>
            </div>

            <div class="flex justify-end">
              <Button variant="outline" size="sm"
                class="border-slate-200 dark:border-slate-800 hover:bg-slate-50 dark:hover:bg-slate-800"
                href="/estudiantes/informacion/{expediente.estudianteCurp}">
                <Eye class="size-4 mr-1" /> Ver estudiante
              </Button>
            </div>

          </div>
        </div>

        <!-- ============================================================
             CARD: INCIDENCIAS
             ============================================================ -->
        <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
            <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
              <FileText class="size-4 text-primary" />
            </div>
            <div class="flex-1">
              <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100 flex items-center gap-2">
                Incidencias en el expediente
                {#if totalIncidencias > 0}
                  <span class="inline-flex items-center gap-1 px-2 py-0.5 rounded-full
                               bg-primary/10 text-primary text-[10px] font-bold">
                    {totalIncidencias}
                  </span>
                {/if}
              </h3>
              <p class="text-[11px] text-slate-500 dark:text-slate-400">
                Historial ordenado de incidencias y acuerdos
              </p>
            </div>
          </div>

          <div class="p-6">
            {#if totalIncidencias === 0}
              <div class="rounded-xl border border-dashed border-slate-200 dark:border-slate-800 py-8 text-center text-sm text-muted-foreground">
                Este expediente no tiene incidencias registradas.
              </div>
            {:else}
              <div class="flex flex-col gap-3 max-h-150 overflow-y-auto pr-1">
                {#each incidenciasOrdenadas as inc (inc.id)}
                  <div class="rounded-xl border border-slate-200 dark:border-slate-800 p-4
                              hover:border-primary/30 transition-colors">
                    <div class="flex items-center justify-between mb-2 flex-wrap gap-2">
                      <div class="flex items-center gap-2 flex-wrap">
                        <span class="inline-flex items-center font-mono text-[10px] font-medium
                                     text-primary bg-primary/5 px-2 py-0.5 rounded-md
                                     ring-1 ring-primary/10">
                          {inc.folio}
                        </span>
                        <Badge class={SEVERIDAD_BADGE[inc.nivelSeveridad]}>
                          {inc.nivelSeveridad}
                        </Badge>
                        <span class="inline-block text-[10px] font-semibold uppercase tracking-wider
                                     px-2 py-0.5 rounded-full {ESTADO_BADGE[inc.estado as keyof typeof ESTADO_BADGE]}">
                          {ESTADO_LABEL[inc.estado as keyof typeof ESTADO_BADGE]}
                        </span>
                      </div>
                      <span class="text-xs text-muted-foreground flex items-center gap-1 shrink-0">
                        <Calendar class="size-3" />
                        {formatearFechaHora(inc.fecha)}
                      </span>
                    </div>

                    <h4 class="font-semibold text-primary text-sm">{inc.motivoDescripcion}</h4>
                    {#if inc.motivoCategoria}
                      <p class="text-[10px] uppercase tracking-wide text-slate-400 mt-0.5">
                        {inc.motivoCategoria}
                      </p>
                    {/if}

                    <p class="text-sm text-slate-700 dark:text-slate-300 mt-2 leading-relaxed">
                      {inc.descripcion}
                    </p>

                    <div class="mt-3 flex items-center gap-2 text-[10px] text-slate-500 dark:text-slate-400">
                      <UserCircle class="size-3" />
                      <span>Registró: <strong class="text-slate-700 dark:text-slate-200">{inc.personalRegistro}</strong></span>
                    </div>

                    {#if inc.acuerdos && inc.acuerdos.length > 0}
                      <div class="mt-3 pl-3 border-l-2 border-secondary/40">
                        <div class="flex items-center gap-1.5 mb-2">
                          <MessageSquare class="size-3 text-secondary" />
                          <p class="text-xs font-semibold text-secondary">
                            Acuerdos ({inc.acuerdos.length})
                          </p>
                        </div>
                        <div class="flex flex-col gap-1.5">
                          {#each inc.acuerdos as ac (ac.id)}
                            <div class="rounded-md border border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/50 px-3 py-2">
                              <div class="flex items-center justify-between gap-2 mb-1">
                                <span class="inline-block text-[10px] font-semibold uppercase
                                             tracking-wider px-2 py-0.5 rounded-full
                                             {colorEstadoAcuerdo(ac.estatus)}">
                                  {ac.estatus}
                                </span>
                                <span class="text-[10px] text-slate-400">
                                  {formatearFecha(ac.fechaCreacion)}
                                </span>
                              </div>
                              <p class="text-xs text-slate-700 dark:text-slate-300 leading-relaxed">
                                {ac.descripcion}
                              </p>
                            </div>
                          {/each}
                        </div>
                      </div>
                    {/if}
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
            <FileCheck class="size-3.5 text-primary" />
          </div>
          <h3 class="text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider">
            Resumen
          </h3>
        </div>

        <div class="p-5 flex flex-col gap-4">

          <div class="flex flex-col gap-1.5">
            <span class="text-[10px] font-semibold uppercase tracking-wider text-primary/70">
              Folio del expediente
            </span>
            <p class="font-mono text-sm font-semibold text-slate-800 dark:text-slate-100">
              {expediente.folio}
            </p>
          </div>

          <div class="flex items-center gap-3 pt-3 border-t border-slate-100 dark:border-slate-800">
            <div class="flex items-center justify-center size-10 rounded-full shrink-0
                        bg-linear-to-br from-primary to-primary/70
                        text-white font-bold ring-2 ring-slate-100 dark:ring-slate-800">
              {iniciales}
            </div>
            <div class="flex-1 min-w-0">
              <p class="text-xs font-semibold text-slate-800 dark:text-slate-100 truncate">
                {expediente.estudianteNombre}
              </p>
              <p class="text-[10px] font-mono text-muted-foreground truncate">
                {expediente.estudianteCurp}
              </p>
            </div>
          </div>

          <div class="flex flex-col gap-2.5 text-sm pt-3 border-t border-slate-100 dark:border-slate-800">
            <span class="text-[10px] font-semibold tracking-wider uppercase text-primary/70">
              Detalles
            </span>

            <div class="flex justify-between items-center">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <GraduationCap class="size-3" /> Grupo
              </span>
              <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                {expediente.grado}° {expediente.grupo}
              </span>
            </div>

            <div class="flex justify-between items-center">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <Calendar class="size-3" /> Creado
              </span>
              <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                {formatearFecha(expediente.fechaCreacion)}
              </span>
            </div>
          </div>

          <div class="pt-3 border-t border-slate-100 dark:border-slate-800">
            <span class="text-[10px] font-semibold tracking-wider uppercase text-primary/70">
              Resumen de incidencias
            </span>
            <div class="grid grid-cols-2 gap-2 mt-3">
              <div class="rounded-lg bg-primary/5 p-2.5 text-center">
                <p class="text-lg font-bold text-primary">{totalIncidencias}</p>
                <p class="text-[9px] uppercase tracking-wide text-muted-foreground">Totales</p>
              </div>
              <div class="rounded-lg bg-amber-50 dark:bg-amber-950/40 p-2.5 text-center">
                <p class="text-lg font-bold text-amber-700 dark:text-amber-300">{incidenciasLeves}</p>
                <p class="text-[9px] uppercase tracking-wide text-muted-foreground">Leves</p>
              </div>
              <div class="rounded-lg bg-rose-50 dark:bg-rose-950/40 p-2.5 text-center">
                <p class="text-lg font-bold text-rose-700 dark:text-rose-300">
                  {incidenciasGraves + incidenciasModeradas}
                </p>
                <p class="text-[9px] uppercase tracking-wide text-muted-foreground">Mod/Graves</p>
              </div>
              <div class="rounded-lg bg-emerald-50 dark:bg-emerald-950/40 p-2.5 text-center">
                <p class="text-lg font-bold text-emerald-700 dark:text-emerald-300">{totalAcuerdos}</p>
                <p class="text-[9px] uppercase tracking-wide text-muted-foreground">Acuerdos</p>
              </div>
            </div>
          </div>

          <div class="flex flex-col gap-2 pt-3 border-t border-slate-100 dark:border-slate-800">
            <Button class="gap-2 w-full bg-primary hover:bg-primary/90 text-white"
              href="/expedientes/actualizar?curp={expediente.estudianteCurp}">
              <Pencil class="size-4" /> Agregar acuerdo
            </Button>
            <Button variant="outline"
              class="border-slate-200 dark:border-slate-800 hover:bg-slate-50 dark:hover:bg-slate-800 w-full gap-2"
              onclick={descargarPdf} disabled={descargando}>
              {#if descargando}
                <Loader2 class="size-4 animate-spin" /> Generando…
              {:else}
                <FileDown class="size-4" /> Descargar PDF
              {/if}
            </Button>
            <Button variant="outline"
              class="border-slate-200 dark:border-slate-800 hover:bg-slate-50 dark:hover:bg-slate-800 w-full gap-2"
              href="/expedientes/consultar">
              <Eye class="size-4" /> Consultar más
            </Button>
          </div>
        </div>
      </div>
    </div>

    <div class="flex justify-end pt-2">
      <Button variant="outline"
        class="border-slate-200 dark:border-slate-800 hover:bg-slate-50 dark:hover:bg-slate-800 px-6"
        href="/expedientes">
        Regresar
      </Button>
    </div>
  {/if}
</div>