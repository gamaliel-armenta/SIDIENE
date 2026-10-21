<script lang="ts">
  import { page } from '$app/stores';
  import { Button } from '$lib/components/ui/button/index.js';
  import { Badge } from '$lib/components/ui/badge/index.js';
  import Loader2 from '@lucide/svelte/icons/loader-2';
  import {
    ArrowRight, Pencil, FileDown, Building2, User, Calendar,
    AlertCircle, UserCircle, Clock, MessageSquare, FileText, GraduationCap,
  } from '@lucide/svelte/icons';
  import EmptyState from '$lib/components/EmptyState.svelte';
  import CanalizacionStepper from '$lib/components/ui/custom/canalizacion-stepper.svelte';
  import { canalizacionesApi, pdfApi } from '../../../../../lib/api/endpoints.ts';
  import { ApiError } from '../../../../../lib/api/errors.ts';
  import type { Canalizacion } from '../../../../../lib/types/api.ts';

  type CanalizacionDetalle = Canalizacion & {
    acuerdos?: Array<{
      id: string | number;
      descripcion?: string;
      estatus?: string;
      fechaCreacion?: string;
    }>;
  };

  const folio = $derived($page.params.folio);

  let canalizacion = $state<CanalizacionDetalle | null>(null);
  let cargando = $state(true);
  let error = $state('');
  let descargando = $state(false);

  async function cargar() {
    if (!folio) return;
    cargando = true;
    error = '';
    try {
      const res = await canalizacionesApi.obtener(folio);
      canalizacion = res.data;
    } catch (err) {
      error = err instanceof ApiError ? err.message : 'Error al cargar la canalización';
    } finally {
      cargando = false;
    }
  }

  async function descargar() {
    if (!canalizacion) return;
    descargando = true;
    try {
      await pdfApi.descargarCanalizacion(canalizacion.folio);
    } catch {
      // silencioso
    } finally {
      descargando = false;
    }
  }

  $effect(() => {
    if (folio) cargar();
  });

  function formatearFecha(iso: string | undefined) {
    if (!iso) return '—';
    return new Date(iso).toLocaleDateString('es-MX', {
      day: '2-digit',
      month: 'short',
      year: 'numeric',
    });
  }

  function formatearFechaHora(iso: string | undefined) {
    if (!iso) return '—';
    return new Date(iso).toLocaleString('es-MX', {
      day: '2-digit',
      month: 'short',
      year: 'numeric',
      hour: '2-digit',
      minute: '2-digit',
    });
  }

  // Color del dot por tipo de evento
  function colorEvento(tipo: string) {
    switch (tipo?.toUpperCase()) {
      case 'SUCCESS': return 'bg-emerald-500';
      case 'WARNING': return 'bg-amber-500';
      case 'DANGER':  return 'bg-rose-500';
      default:        return 'bg-blue-500';
    }
  }
</script>

<div class="w-full max-w-7xl mx-auto p-2 flex flex-col gap-4">
  <h2 class="text-2xl font-bold text-primary">Información de la Canalización</h2>

  {#if cargando}
    <div class="flex items-center justify-center gap-2 py-16 text-sm text-muted-foreground">
      <Loader2 class="size-4 animate-spin" /> Cargando canalización…
    </div>

  {:else if error}
    <EmptyState
      icono="documento"
      variante="error"
      titulo="No pudimos cargar la canalización"
      descripcion={error}
      accionLabel="Reintentar"
      onAccion={cargar}
    />

  {:else if !canalizacion}
    <EmptyState
      icono="buscar"
      titulo="Canalización no encontrada"
      descripcion="La canalización que buscas no existe o fue eliminada del sistema."
      accionLabel="Regresar al listado"
      accionHref="/canalizaciones"
    />

  {:else}
    <!-- ENCABEZADO + STEPPER -->
    <div class="flex flex-col gap-6 border-b pb-6">
      <div class="flex flex-wrap items-start justify-between gap-4">
        <div class="flex-1 min-w-0">
          <span class="inline-flex items-center font-mono text-[11px] font-medium
                       text-primary bg-primary/5 px-2 py-1 rounded-md
                       ring-1 ring-primary/10">
            {canalizacion.folio}
          </span>
          <h3 class="text-xl font-bold text-primary mt-2 truncate">
            {canalizacion.motivo}
          </h3>
          <p class="text-sm text-gray-600 mt-0.5 truncate">
            {canalizacion.estudianteNombre}
          </p>
        </div>

        <div class="flex items-center gap-2 shrink-0">
          <Badge class="bg-primary/10 text-primary border-transparent">
            {canalizacion.departamento}
          </Badge>
        </div>
      </div>

      <div class="max-w-2xl">
        <CanalizacionStepper estado={canalizacion.estado} />
      </div>
    </div>

    <div class="grid grid-cols-1 lg:grid-cols-3 gap-6">
      <!-- COLUMNA IZQUIERDA -->
      <div class="lg:col-span-2 flex flex-col gap-6">

        <!-- DATOS GENERALES -->
        <section class="rounded-xl border border-gray-200 bg-white shadow-sm p-6">
          <div class="flex items-center gap-4 mb-5">
            <FileText class="size-5 text-primary" />
            <h3 class="text-primary font-semibold text-sm">Datos de la canalización</h3>
            <div class="flex-1 border-b border-gray-200"></div>
          </div>
          <div class="grid grid-cols-1 md:grid-cols-2 gap-x-8 gap-y-3">
            <div class="flex justify-between py-1 border-b border-gray-100">
              <span class="text-xs text-gray-500">Folio</span>
              <span class="text-sm font-mono text-gray-800">{canalizacion.folio}</span>
            </div>
            <div class="flex justify-between py-1 border-b border-gray-100">
              <span class="text-xs text-gray-500">Fecha de creación</span>
              <span class="text-sm text-gray-800">{formatearFecha(canalizacion.fechaCreacion)}</span>
            </div>
            <div class="flex justify-between py-1 border-b border-gray-100 md:col-span-2">
              <span class="text-xs text-gray-500">Motivo</span>
              <span class="text-sm text-gray-800 text-right">{canalizacion.motivo}</span>
            </div>
            <div class="flex justify-between py-1 border-b border-gray-100">
              <span class="text-xs text-gray-500">Departamento</span>
              <span class="text-sm text-gray-800">{canalizacion.departamento}</span>
            </div>
            <div class="flex justify-between py-1 border-b border-gray-100">
              <span class="text-xs text-gray-500">Persona que recibe</span>
              <span class="text-sm text-gray-800">{canalizacion.personaRecibe}</span>
            </div>
          </div>
        </section>

        <!-- ESTUDIANTE -->
        <section class="rounded-xl border border-gray-200 bg-white shadow-sm p-6">
          <div class="flex items-center gap-4 mb-5">
            <UserCircle class="size-5 text-primary" />
            <h3 class="text-primary font-semibold text-sm">Estudiante involucrado</h3>
            <div class="flex-1 border-b border-gray-200"></div>
          </div>
          <div class="flex items-center gap-4">
            <div class="flex items-center justify-center size-12 rounded-full bg-primary/10 text-primary font-bold">
              {canalizacion.estudianteNombre?.[0] ?? '?'}
            </div>
            <div class="flex-1 min-w-0">
              <p class="text-base font-semibold text-primary truncate">
                {canalizacion.estudianteNombre}
              </p>
              <p class="text-xs font-mono text-muted-foreground">{canalizacion.estudianteCurp}</p>
            </div>
            <Button
              variant="outline"
              size="sm"
              class="border-primary text-primary hover:bg-red-50"
              href="/estudiantes/informacion/{canalizacion.estudianteCurp}"
            >
              Ver estudiante
            </Button>
          </div>
        </section>

        <!-- TIMELINE -->
        <section class="rounded-xl border border-gray-200 bg-white shadow-sm p-6">
          <div class="flex items-center gap-4 mb-5">
            <Clock class="size-5 text-primary" />
            <h3 class="text-primary font-semibold text-sm">
              Historial de actividades ({canalizacion.timeline?.length ?? 0})
            </h3>
            <div class="flex-1 border-b border-gray-200"></div>
          </div>

          {#if !canalizacion.timeline || canalizacion.timeline.length === 0}
            <div class="rounded-md border border-dashed py-6 text-center text-sm text-muted-foreground">
              Aún no hay eventos registrados en esta canalización.
            </div>
          {:else}
            <div class="flex flex-col gap-0 max-h-105 overflow-y-auto pr-2">
              {#each canalizacion.timeline as ev, i (ev.id)}
                <div class="flex gap-3 relative pb-4">
                  <!-- Línea vertical -->
                  {#if i !== canalizacion.timeline.length - 1}
                    <div class="absolute left-2.75 top-6 bottom-0 w-0.5 bg-slate-100"></div>
                  {/if}

                  <!-- Dot -->
                  <div class="shrink-0 mt-1 z-10">
                    <div class="size-6 rounded-full bg-white border-2 border-slate-200
                                flex items-center justify-center">
                      <span class="size-2.5 rounded-full {colorEvento(ev.tipo)}"></span>
                    </div>
                  </div>

                  <!-- Contenido -->
                  <div class="flex-1 min-w-0 rounded-lg border border-gray-100 bg-gray-50/50 px-4 py-3">
                    <div class="flex items-center justify-between gap-3 mb-1 flex-wrap">
                      <h4 class="text-sm font-semibold text-slate-800">{ev.titulo}</h4>
                      <span class="text-[10px] text-slate-500 flex items-center gap-1 shrink-0">
                        <Calendar class="size-3" />
                        {formatearFechaHora(ev.fecha)}
                      </span>
                    </div>
                    {#if ev.descripcion}
                      <p class="text-xs text-slate-600 leading-relaxed">{ev.descripcion}</p>
                    {/if}
                  </div>
                </div>
              {/each}
            </div>
          {/if}
        </section>

        <!-- acuerdo -->
        <section class="rounded-xl border border-gray-200 bg-white shadow-sm p-6">
          <div class="flex items-center gap-4 mb-5">
            <MessageSquare class="size-5 text-primary" />
            <h3 class="text-primary font-semibold text-sm">
              Acuerdos relacionados ({canalizacion.acuerdos?.length ?? 0})
            </h3>
            <div class="flex-1 border-b border-gray-200"></div>
          </div>

          {#if !canalizacion.acuerdos || canalizacion.acuerdos.length === 0}
            <div class="rounded-md border border-dashed py-6 text-center text-sm text-muted-foreground">
              Aún no hay acuerdos asociados a esta canalización.
            </div>
          {:else}
            <div class="flex flex-col gap-2">
              {#each canalizacion.acuerdos as ac (ac.id)}
                <div class="rounded-md border border-gray-200 bg-white px-4 py-3">
                  <div class="flex items-start gap-3">
                    <div class="mt-0.5 size-5 rounded-full bg-gray-100 flex items-center justify-center shrink-0">
                      <span class="size-2 rounded-full bg-secondary"></span>
                    </div>
                    <div class="flex-1">
                      <p class="text-sm text-gray-700">{ac.descripcion}</p>
                      <p class="text-xs text-muted-foreground mt-1">
                        {ac.estatus} · {formatearFecha(ac.fechaCreacion)}
                      </p>
                    </div>
                  </div>
                </div>
              {/each}
            </div>
          {/if}
        </section>
      </div>

      <!-- ASIDE -->
      <aside class="flex flex-col gap-4 lg:sticky lg:top-4 self-start">

        <!-- FICHA RÁPIDA -->
        <div class="rounded-xl border border-gray-200 bg-white shadow-sm p-5">
          <span class="text-[10px] font-semibold tracking-wider uppercase
                       text-primary/70 bg-primary/10 px-2 py-0.5 rounded-full">
            Canalización
          </span>
          <h3 class="text-base font-bold text-primary mt-3">{canalizacion.motivo}</h3>

          <div class="mt-4 flex flex-col gap-2 text-sm">
            <div class="flex justify-between items-center gap-2">
              <span class="text-gray-500 flex items-center gap-1">
                <Building2 class="size-3" /> Departamento
              </span>
              <span class="text-xs text-right">{canalizacion.departamento}</span>
            </div>
            <div class="flex justify-between items-center gap-2">
              <span class="text-gray-500 flex items-center gap-1">
                <User class="size-3" /> Recibe
              </span>
              <span class="text-xs text-right">{canalizacion.personaRecibe}</span>
            </div>
            <div class="flex justify-between items-center gap-2">
              <span class="text-gray-500 flex items-center gap-1">
                <Calendar class="size-3" /> Creada
              </span>
              <span class="text-xs text-right">{formatearFecha(canalizacion.fechaCreacion)}</span>
            </div>
            <div class="flex justify-between items-center gap-2">
              <span class="text-gray-500 flex items-center gap-1">
                <Clock class="size-3" /> Actualizada
              </span>
              <span class="text-xs text-right">{formatearFecha(canalizacion.fechaUltimaActualizacion)}</span>
            </div>
          </div>
        </div>

        <!-- RESUMEN -->
        <div class="rounded-xl border border-gray-200 bg-white shadow-sm p-5">
          <div class="flex items-center gap-2 mb-3">
            <AlertCircle class="size-4 text-primary" />
            <h3 class="text-sm font-bold text-primary">Resumen</h3>
          </div>

          <div class="grid grid-cols-2 gap-3">
            <div class="rounded-lg bg-primary/5 p-3 text-center">
              <p class="text-2xl font-bold text-primary">
                {canalizacion.timeline?.length ?? 0}
              </p>
              <p class="text-[10px] uppercase tracking-wide text-muted-foreground mt-0.5">
                Eventos
              </p>
            </div>
            <div class="rounded-lg bg-emerald-50 p-3 text-center">
              <p class="text-2xl font-bold text-emerald-700">
                {canalizacion.acuerdos?.length ?? 0}
              </p>
              <p class="text-[10px] uppercase tracking-wide text-muted-foreground mt-0.5">
                Acuerdos
              </p>
            </div>
          </div>
        </div>

        <!-- ACCIONES -->
        <div class="flex flex-col gap-2">
          <Button
            class="gap-2 w-full"
            href="/canalizaciones/seguimiento/{canalizacion.folio}"
          >
            <ArrowRight class="size-4" /> Ver seguimiento
          </Button>
          <Button
            variant="outline"
            class="border-primary text-primary hover:bg-red-50 w-full gap-2"
            href="/canalizaciones/actualizar/{canalizacion.folio}"
          >
            <Pencil class="size-4" /> Actualizar
          </Button>
          <Button
            variant="outline"
            class="border-primary text-primary hover:bg-red-50 w-full gap-2"
            onclick={descargar}
            disabled={descargando}
          >
            {#if descargando}
              <Loader2 class="size-4 animate-spin" /> Generando…
            {:else}
              <FileDown class="size-4" /> Exportar PDF
            {/if}
          </Button>
        </div>
      </aside>
    </div>
  {/if}

  <!-- REGRESAR -->
  <div class="flex justify-end mt-4 border-t pt-4">
    <Button
      variant="outline"
      class="border-primary text-primary hover:bg-red-50 px-6"
      href="/canalizaciones"
    >
      Regresar
    </Button>
  </div>
</div>