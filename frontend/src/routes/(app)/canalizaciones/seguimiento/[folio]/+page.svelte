<script lang="ts">
  import { page } from '$app/stores';
  import { Button } from '$lib/components/ui/button/index.js';
  import { Input } from '$lib/components/ui/input/index.js';
  import { Label } from '$lib/components/ui/label/index.js';
  import { Textarea } from '$lib/components/ui/textarea/index.js';
  import { Badge } from '$lib/components/ui/badge/index.js';
  import * as Select from '$lib/components/ui/select/index.js';
  import Loader2 from '@lucide/svelte/icons/loader-2';
  import {
    Save, MessageSquarePlus, ArrowRight, Calendar, Clock,
    UserCircle, Building2, User, FileText, AlertCircle,
  } from '@lucide/svelte/icons';
  import EmptyState from '$lib/components/EmptyState.svelte';
  import CanalizacionStepper from '$lib/components/ui/custom/canalizacion-stepper.svelte';
  import { canalizacionesApi } from '../../../../../lib/api/endpoints.ts';
  import { ApiError } from '../../../../../lib/api/errors.ts';
  import { ESTADO_CANALIZACION, ESTADOS_ORDEN } from '../../../../../lib/utils/canalizaciones.ts';
  import type { Canalizacion, EstadoCanalizacion } from '../../../../../lib/types/api.ts';

  const folio = $derived($page.params.folio);

  let canalizacion = $state<Canalizacion | null>(null);
  let cargando = $state(true);
  let error = $state('');

  // Cambiar estado
  let nuevoEstado = $state<EstadoCanalizacion | ''>('');
  let guardandoEstado = $state(false);
  let alertEstado = $state<{ message: string; type: 'success' | 'error' } | null>(null);

  // Agregar evento
  let eventoTitulo = $state('');
  let eventoDescripcion = $state('');
  let eventoTipo = $state<'info' | 'success' | 'warning' | 'danger'>('info');
  let guardandoEvento = $state(false);
  let alertEvento = $state<{ message: string; type: 'success' | 'error' } | null>(null);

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
    if (folio) cargar();
  });

  async function guardarEstado(e: SubmitEvent) {
    e.preventDefault();
    if (!nuevoEstado || !canalizacion) return;

    guardandoEstado = true;
    alertEstado = null;
    try {
      const res = await canalizacionesApi.avanzarEstado(
        canalizacion.folio,
        nuevoEstado as EstadoCanalizacion
      );
      canalizacion = res.data;
      alertEstado = { message: 'Estado actualizado correctamente', type: 'success' };
    } catch (err) {
      alertEstado = {
        message: err instanceof ApiError ? err.message : 'Error al actualizar',
        type: 'error',
      };
    } finally {
      guardandoEstado = false;
    }
  }

  async function agregarEvento(e: SubmitEvent) {
    e.preventDefault();
    if (!canalizacion || !eventoTitulo.trim()) return;

    guardandoEvento = true;
    alertEvento = null;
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
      alertEvento = { message: 'Evento agregado al timeline', type: 'success' };
    } catch (err) {
      alertEvento = {
        message: err instanceof ApiError ? err.message : 'Error al agregar',
        type: 'error',
      };
    } finally {
      guardandoEvento = false;
    }
  }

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
  <h2 class="text-2xl font-bold text-primary">Seguimiento de Canalización</h2>

  {#if cargando}
    <div class="flex items-center justify-center gap-2 py-16 text-sm text-muted-foreground">
      <Loader2 class="size-4 animate-spin" /> Cargando canalización…
    </div>

  {:else if error || !canalizacion}
    <EmptyState
      icono="documento"
      variante="error"
      titulo="No pudimos cargar la canalización"
      descripcion={error || 'Canalización no encontrada'}
      accionLabel="Regresar al seguimiento"
      accionHref="/canalizaciones/seguimiento"
    />

  {:else}
    <!-- ENCABEZADO + STEPPER -->
    <div class="flex flex-col gap-6 border-b pb-6">
      <div class="flex-1 min-w-0">
        <span class="inline-flex items-center font-mono text-[11px] font-medium
                     text-primary bg-primary/5 px-2 py-1 rounded-md
                     ring-1 ring-primary/10">
          {canalizacion.folio}
        </span>
        <h3 class="text-xl font-bold text-primary mt-2 truncate">{canalizacion.motivo}</h3>
        <p class="text-sm text-gray-600 mt-0.5 truncate">{canalizacion.estudianteNombre}</p>
      </div>

      <div class="max-w-2xl">
        <CanalizacionStepper estado={canalizacion.estado} />
      </div>
    </div>

    <div class="grid grid-cols-1 lg:grid-cols-3 gap-6">
      <div class="lg:col-span-2 flex flex-col gap-6">

        <!-- CAMBIAR ESTADO -->
        <section class="rounded-xl border border-gray-200 bg-white shadow-sm p-6">
          <div class="flex items-center gap-4 mb-5">
            <ArrowRight class="size-5 text-primary" />
            <h3 class="text-primary font-semibold text-sm">Cambiar estado</h3>
            <div class="flex-1 border-b border-gray-200"></div>
          </div>

          {#if alertEstado}
            <div
              class="rounded-md px-4 py-2 text-sm mb-4
                     {alertEstado.type === 'success'
                       ? 'bg-emerald-50 text-emerald-700 border border-emerald-200'
                       : 'bg-destructive/10 text-destructive border border-destructive/30'}"
            >
              {alertEstado.message}
            </div>
          {/if}

          <form onsubmit={guardarEstado} class="flex flex-col gap-4">
            <div class="grid gap-1.5">
              <Label class="text-xs text-gray-600">Nuevo estado</Label>
              <Select.Root type="single" bind:value={nuevoEstado}>
                <Select.Trigger class="bg-white">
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
              <Button
                type="submit"
                disabled={guardandoEstado || nuevoEstado === canalizacion.estado}
                class="gap-2"
              >
                {#if guardandoEstado}
                  <Loader2 class="size-4 animate-spin" /> Guardando…
                {:else}
                  <Save class="size-4" /> Guardar cambio
                {/if}
              </Button>
            </div>
          </form>
        </section>

        <!-- AGREGAR EVENTO -->
        <section class="rounded-xl border border-gray-200 bg-white shadow-sm p-6">
          <div class="flex items-center gap-4 mb-5">
            <MessageSquarePlus class="size-5 text-primary" />
            <h3 class="text-primary font-semibold text-sm">Agregar evento al timeline</h3>
            <div class="flex-1 border-b border-gray-200"></div>
          </div>

          {#if alertEvento}
            <div
              class="rounded-md px-4 py-2 text-sm mb-4
                     {alertEvento.type === 'success'
                       ? 'bg-emerald-50 text-emerald-700 border border-emerald-200'
                       : 'bg-destructive/10 text-destructive border border-destructive/30'}"
            >
              {alertEvento.message}
            </div>
          {/if}

          <form onsubmit={agregarEvento} class="flex flex-col gap-4">
            <div class="grid gap-1.5">
              <Label for="titulo" class="text-xs text-gray-600">Título del evento</Label>
              <Input
                id="titulo"
                bind:value={eventoTitulo}
                required
                placeholder="Ej. Entrevista con tutor"
                class="bg-white"
              />
            </div>

            <div class="grid gap-1.5">
              <Label for="desc" class="text-xs text-gray-600">Descripción</Label>
              <Textarea
                id="desc"
                bind:value={eventoDescripcion}
                rows={3}
                class="bg-white"
                placeholder="Describe el evento…"
              />
            </div>

            <div class="grid gap-1.5 max-w-xs">
              <Label class="text-xs text-gray-600">Tipo</Label>
              <Select.Root type="single" bind:value={eventoTipo}>
                <Select.Trigger class="bg-white">
                  {eventoTipo === 'info'
                    ? 'Información'
                    : eventoTipo === 'success'
                      ? 'Éxito'
                      : eventoTipo === 'warning'
                        ? 'Advertencia'
                        : 'Crítico'}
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
              <Button
                type="submit"
                disabled={guardandoEvento || !eventoTitulo.trim()}
                class="gap-2"
              >
                {#if guardandoEvento}
                  <Loader2 class="size-4 animate-spin" /> Agregando…
                {:else}
                  <MessageSquarePlus class="size-4" /> Agregar evento
                {/if}
              </Button>
            </div>
          </form>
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
              Aún no hay eventos registrados.
            </div>
          {:else}
            <div class="flex flex-col gap-0 max-h-125 overflow-y-auto pr-2">
              {#each [...canalizacion.timeline].sort((a, b) =>
                new Date(b.fecha).getTime() - new Date(a.fecha).getTime()
              ) as ev, i (ev.id)}
                <div class="flex gap-3 relative pb-4">
                  {#if i !== canalizacion.timeline.length - 1}
                    <div class="absolute left-2.75 top-6 bottom-0 w-0.5 bg-slate-100"></div>
                  {/if}

                  <div class="shrink-0 mt-1 z-10">
                    <div class="size-6 rounded-full bg-white border-2 border-slate-200
                                flex items-center justify-center">
                      <span class="size-2.5 rounded-full {colorEvento(ev.tipo)}"></span>
                    </div>
                  </div>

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
      </div>

      <!-- ASIDE -->
      <aside class="flex flex-col gap-4 lg:sticky lg:top-4 self-start">

        <!-- DETALLES -->
        <div class="rounded-xl border border-gray-200 bg-white shadow-sm p-5">
          <span class="text-[10px] font-semibold tracking-wider uppercase
                       text-primary/70 bg-primary/10 px-2 py-0.5 rounded-full">
            Detalles
          </span>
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

        <!-- ESTUDIANTE -->
        <div class="rounded-xl border border-gray-200 bg-white shadow-sm p-5">
          <span class="text-[10px] font-semibold tracking-wider uppercase
                       text-primary/70 bg-primary/10 px-2 py-0.5 rounded-full">
            Estudiante
          </span>
          <div class="mt-3 flex items-center gap-3">
            <div class="flex items-center justify-center size-10 rounded-full bg-primary/10 text-primary font-bold">
              {canalizacion.estudianteNombre?.[0] ?? '?'}
            </div>
            <div class="flex-1 min-w-0">
              <p class="text-sm font-semibold text-slate-800 truncate">
                {canalizacion.estudianteNombre}
              </p>
              <p class="text-[10px] font-mono text-muted-foreground truncate">
                {canalizacion.estudianteCurp}
              </p>
            </div>
          </div>
          <Button
            variant="outline"
            size="sm"
            class="w-full mt-3 border-primary text-primary hover:bg-primary/5 gap-2"
            href="/estudiantes/informacion/{canalizacion.estudianteCurp}"
          >
            <UserCircle class="size-3.5" /> Ver estudiante
          </Button>
        </div>

        <!-- ACCIONES -->
        <div class="flex flex-col gap-2">
          <Button class="gap-2 w-full" href="/canalizaciones/informacion/{canalizacion.folio}">
            <FileText class="size-4" /> Ver información
          </Button>
          <Button
            variant="outline"
            class="border-primary text-primary hover:bg-red-50 w-full gap-2"
            href="/canalizaciones/seguimiento"
          >
            Regresar
          </Button>
        </div>
      </aside>
    </div>
  {/if}
</div>