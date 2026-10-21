<script lang="ts">
  import { page } from '$app/stores';
  import { goto } from '$app/navigation';
  import { Button } from '$lib/components/ui/button/index.js';
  import { Badge } from '$lib/components/ui/badge/index.js';
  import {
    Eye, Pencil, Users, Phone, Mail, UserCircle, GraduationCap, Loader2,
    IdCard, HeartHandshake, Fingerprint,
  } from '@lucide/svelte/icons';
  import EmptyState from '$lib/components/EmptyState.svelte';
  import { tutoresApi, estudiantesApi } from '../../../../../lib/api/endpoints.ts';
  import { ApiError } from '../../../../../lib/api/errors.ts';
  import type { Tutor, Estudiante } from '../../../../../lib/types/api.ts';

  const curp = $derived($page.params.curp);

  let tutor = $state<Tutor | null>(null);
  let estudiantesAsociados = $state<Estudiante[]>([]);
  let cargando = $state(true);
  let error = $state('');

  const nombreCompleto = $derived(
    tutor ? `${tutor.nombres} ${tutor.apellidoPaterno} ${tutor.apellidoMaterno ?? ''}`.trim() : ''
  );
  const iniciales = $derived(
    tutor ? `${tutor.nombres[0] ?? ''}${tutor.apellidoPaterno[0] ?? ''}`.toUpperCase() : '?'
  );

  $effect(() => {
    if (!curp) return;
    cargando = true;
    error = '';

    tutoresApi.obtener(curp)
      .then(async (res) => {
        tutor = res.data;
        const estudiantes: Estudiante[] = [];
        for (const estCurp of res.data.estudiantes) {
          try {
            const estRes = await estudiantesApi.obtener(estCurp);
            estudiantes.push(estRes.data);
          } catch { /* opcional */ }
        }
        estudiantesAsociados = estudiantes;
      })
      .catch((err) => {
        error = err instanceof ApiError ? err.message : 'Error al cargar';
      })
      .finally(() => (cargando = false));
  });
</script>

<div class="w-full max-w-7xl mx-auto p-2 flex flex-col gap-5">

  <!-- HEADER -->
  <div class="flex items-center gap-3">
    <div class="flex items-center justify-center size-9 rounded-xl bg-primary/10">
      <HeartHandshake class="size-5 text-primary" />
    </div>
    <div>
      <h2 class="text-xl font-bold text-primary">Información del Tutor</h2>
      <p class="text-xs text-slate-500 dark:text-slate-400">
        Consulta los datos de contacto y estudiantes vinculados
      </p>
    </div>
  </div>

  {#if cargando}
    <div class="flex items-center justify-center gap-2 py-16 text-sm text-muted-foreground">
      <Loader2 class="size-4 animate-spin" /> Cargando tutor…
    </div>
  {:else if error || !tutor}
    <EmptyState icono="documento" variante="error"
      titulo="No pudimos cargar el tutor"
      descripcion={error || 'Tutor no encontrado'}
      accionLabel="Regresar" accionHref="/tutores/consultar" />
  {:else}
    <div class="flex flex-col lg:flex-row gap-6 items-start w-full">
      <div class="flex-1 w-full flex flex-col gap-5 lg:w-2/3">

        <!-- ============================================================
             CARD: DATOS PERSONALES
             ============================================================ -->
        <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
            <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
              <UserCircle class="size-4 text-primary" />
            </div>
            <div class="flex-1">
              <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100">Datos personales</h3>
              <p class="text-[11px] text-slate-500 dark:text-slate-400">
                Información de identidad del tutor
              </p>
            </div>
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
                    {nombreCompleto}
                  </p>
                  <p class="text-[10px] font-mono text-muted-foreground truncate">
                    {tutor.curp}
                  </p>
                </div>
                <span class="inline-block text-[10px] font-semibold uppercase tracking-wider
                             text-primary/80 bg-primary/10 px-3 py-1 rounded-full shrink-0">
                  {tutor.parentesco}
                </span>
              </div>
            </div>

            <div class="flex flex-col gap-3">
              <div class="flex items-center gap-2">
                <Fingerprint class="size-3.5 text-slate-400" />
                <span class="text-[10px] font-bold uppercase tracking-widest text-slate-400 dark:text-slate-500">
                  Identidad
                </span>
                <div class="flex-1 border-b border-slate-100 dark:border-slate-800"></div>
              </div>

              <div class="grid grid-cols-1 md:grid-cols-2 gap-x-8 gap-y-1">
                <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                  <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                    <IdCard class="size-3" /> CURP
                  </span>
                  <span class="text-xs font-mono font-medium text-slate-700 dark:text-slate-200">
                    {tutor.curp}
                  </span>
                </div>
                <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                  <span class="text-xs text-slate-500 dark:text-slate-400">Nombres</span>
                  <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                    {tutor.nombres}
                  </span>
                </div>
                <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                  <span class="text-xs text-slate-500 dark:text-slate-400">Apellido Paterno</span>
                  <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                    {tutor.apellidoPaterno}
                  </span>
                </div>
                <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                  <span class="text-xs text-slate-500 dark:text-slate-400">Apellido Materno</span>
                  <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                    {tutor.apellidoMaterno || '—'}
                  </span>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- ============================================================
             CARD: CONTACTO
             ============================================================ -->
        <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
            <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
              <Phone class="size-4 text-primary" />
            </div>
            <div class="flex-1">
              <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100">Contacto</h3>
              <p class="text-[11px] text-slate-500 dark:text-slate-400">
                Medios para comunicarse con el tutor
              </p>
            </div>
          </div>

          <div class="p-6">
            <div class="grid grid-cols-1 md:grid-cols-2 gap-x-8 gap-y-1">
              <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                  <Phone class="size-3" /> Teléfono
                </span>
                <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                  {tutor.telefono || '—'}
                </span>
              </div>
              <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                  <Mail class="size-3" /> Email
                </span>
                <span class="text-xs font-medium text-slate-700 dark:text-slate-200 truncate max-w-55">
                  {tutor.email || '—'}
                </span>
              </div>
              <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800 md:col-span-2">
                <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                  <HeartHandshake class="size-3" /> Parentesco
                </span>
                <span class="text-[10px] font-semibold uppercase tracking-wider text-primary/80 bg-primary/10 px-3 py-1 rounded-full">
                  {tutor.parentesco}
                </span>
              </div>
            </div>
          </div>
        </div>

        <!-- ============================================================
             CARD: ESTUDIANTES A CARGO
             ============================================================ -->
        <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
            <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
              <Users class="size-4 text-primary" />
            </div>
            <div class="flex-1">
              <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100 flex items-center gap-2">
                Estudiantes a cargo
                {#if estudiantesAsociados.length > 0}
                  <span class="inline-flex items-center gap-1 px-2 py-0.5 rounded-full
                               bg-primary/10 text-primary text-[10px] font-bold">
                    {estudiantesAsociados.length}
                  </span>
                {/if}
              </h3>
              <p class="text-[11px] text-slate-500 dark:text-slate-400">
                Alumnos vinculados al tutor
              </p>
            </div>
          </div>

          <div class="p-6">
            {#if estudiantesAsociados.length === 0}
              <div class="rounded-xl border border-dashed border-slate-200 dark:border-slate-800 py-8 text-center text-sm text-muted-foreground">
                Sin estudiantes asociados.
              </div>
            {:else}
              <div class="grid grid-cols-1 md:grid-cols-2 gap-3">
                {#each estudiantesAsociados as s (s.curp)}
                  <a href="/estudiantes/informacion/{s.curp}"
                     class="rounded-xl border border-slate-200 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30 p-4
                            hover:border-primary hover:bg-primary/5 transition-colors">
                    <div class="flex items-start gap-3">
                      <div class="flex items-center justify-center size-10 rounded-full shrink-0
                                  bg-linear-to-br from-primary/20 to-secondary/20
                                  text-primary text-xs font-bold ring-1 ring-primary/15">
                        {s.nombres[0]}{s.apellidoPaterno[0]}
                      </div>
                      <div class="flex-1 min-w-0">
                        <p class="text-sm font-semibold text-primary truncate">
                          {s.nombres} {s.apellidoPaterno} {s.apellidoMaterno ?? ''}
                        </p>
                        <p class="text-[10px] font-mono text-muted-foreground truncate">{s.curp}</p>
                        <div class="flex items-center gap-1 mt-1.5 text-xs text-slate-600 dark:text-slate-400">
                          <GraduationCap class="size-3" />
                          <span>{s.grado}° {s.grupo}</span>
                        </div>
                      </div>
                    </div>
                  </a>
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
            <HeartHandshake class="size-3.5 text-primary" />
          </div>
          <h3 class="text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider">
            Ficha rápida
          </h3>
        </div>

        <div class="p-5 flex flex-col gap-4">
          <div class="flex items-center gap-3">
            <div class="flex items-center justify-center size-12 rounded-full shrink-0
                        bg-linear-to-br from-primary to-primary/70
                        text-white font-bold ring-2 ring-slate-100 dark:ring-slate-800">
              {iniciales}
            </div>
            <div class="flex-1 min-w-0">
              <p class="text-sm font-semibold text-slate-800 dark:text-slate-100 truncate">
                {nombreCompleto}
              </p>
              <p class="text-[10px] font-mono text-muted-foreground truncate">
                {tutor.curp}
              </p>
            </div>
          </div>

          <span class="inline-block w-fit text-[10px] font-semibold uppercase tracking-wider
                       text-primary/80 bg-primary/10 px-3 py-1 rounded-full">
            {tutor.parentesco}
          </span>

          <div class="flex flex-col gap-2.5 text-sm pt-3 border-t border-slate-100 dark:border-slate-800">
            <div class="flex justify-between items-center">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <Phone class="size-3" /> Teléfono
              </span>
              <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                {tutor.telefono || '—'}
              </span>
            </div>
            <div class="flex justify-between items-center">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <Mail class="size-3" /> Email
              </span>
              <span class="text-[11px] font-medium text-slate-700 dark:text-slate-200 truncate max-w-37.5 text-right">
                {tutor.email || '—'}
              </span>
            </div>
            <div class="flex justify-between items-center pt-1.5 border-t border-slate-100 dark:border-slate-800">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <Users class="size-3" /> Estudiantes
              </span>
              <span class="text-xs font-bold text-primary">{estudiantesAsociados.length}</span>
            </div>
          </div>

          <div class="flex flex-col gap-2 pt-3 border-t border-slate-100 dark:border-slate-800">
            <Button class="gap-2 w-full bg-primary hover:bg-primary/90 text-white"
              href="/tutores/actualizar/{tutor.curp}">
              <Pencil class="size-4" /> Editar tutor
            </Button>
            <Button variant="outline"
              class="border-slate-200 dark:border-slate-800 hover:bg-slate-50 dark:hover:bg-slate-800 w-full gap-2"
              href="/tutores/consultar">
              <Eye class="size-4" /> Ver en listado
            </Button>
          </div>
        </div>
      </div>
    </div>

    <div class="flex justify-end pt-2">
      <Button variant="outline"
        class="border-slate-200 dark:border-slate-800 hover:bg-slate-50 dark:hover:bg-slate-800 px-6"
        href="/tutores/consultar">
        Regresar
      </Button>
    </div>
  {/if}
</div>