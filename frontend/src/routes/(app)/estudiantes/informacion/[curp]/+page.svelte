<script lang="ts">
  import { page } from '$app/stores';
  import { goto } from '$app/navigation';
  import { Button } from '$lib/components/ui/button/index.js';
  import { Badge } from '$lib/components/ui/badge/index.js';
  import Loader2 from '@lucide/svelte/icons/loader-2';
  import {
    Eye, Pencil, Users, FileText, GraduationCap, Phone, Mail, Calendar,
    AlertCircle, UserCircle, IdCard, Fingerprint, BookOpen, ClipboardList,
    FileCheck, Hash, Info
  } from '@lucide/svelte/icons';
  import EmptyState from '$lib/components/EmptyState.svelte';
  import { estudiantesApi, incidenciasApi, tutoresApi } from '../../../../../lib/api/endpoints.ts';
  import { ApiError } from '../../../../../lib/api/errors.ts';
  import { SEVERIDAD_BADGE, ESTADO_BADGE, ESTADO_LABEL } from '../../../../../lib/utils/incidencias.ts';
  import type { Estudiante, Incidencia, Tutor } from '../../../../../lib/types/api.ts';
  import * as Alert from '$lib/components/ui/alert/index.js';

  const curp = $derived($page.params.curp);

  let estudiante = $state<Estudiante | null>(null);
  let tutores = $state<Tutor[]>([]);
  let incidencias = $state<Incidencia[]>([]);
  let cargando = $state(true);
  let error = $state('');

  // ============================================================
  // Derivados
  // ============================================================
  const nombreCompleto = $derived(
    estudiante
      ? `${estudiante.nombres} ${estudiante.apellidoPaterno} ${estudiante.apellidoMaterno ?? ''}`.trim()
      : ''
  );

  const iniciales = $derived(
    estudiante
      ? `${estudiante.nombres[0] ?? ''}${estudiante.apellidoPaterno[0] ?? ''}`.toUpperCase()
      : '?'
  );

  const totalIncidencias = $derived(incidencias.length);
  const incidenciasLeves = $derived(incidencias.filter((i) => i.nivelSeveridad === 'Leve').length);
  const incidenciasGraves = $derived(
    incidencias.filter((i) => i.nivelSeveridad === 'Grave' || i.nivelSeveridad === 'MuyGrave').length
  );
  const totalAcuerdos = $derived(
    incidencias.reduce((acc, i) => acc + (i.acuerdos?.length ?? 0), 0)
  );

  const estadoBadgeClase = $derived(
    estudiante?.estado === 'ACTIVO'
      ? 'bg-emerald-100 text-emerald-700 border border-emerald-200 dark:bg-emerald-950 dark:text-emerald-300 dark:border-emerald-900'
      : 'bg-amber-100 text-amber-700 border border-amber-200 dark:bg-amber-950 dark:text-amber-300 dark:border-amber-900'
  );

  function formatearFecha(iso: string | undefined) {
    if (!iso) return '—';
    return new Date(iso).toLocaleDateString('es-MX', {
      day: '2-digit', month: 'short', year: 'numeric'
    });
  }

  // ============================================================
  // Carga paralela
  // ============================================================
  $effect(() => {
    if (!curp) return;
    cargando = true;
    error = '';
    Promise.all([
      estudiantesApi.obtener(curp),
      tutoresApi.porEstudiante(curp),
      incidenciasApi.porEstudiante(curp),
    ])
      .then(([est, tut, inc]) => {
        estudiante = est.data;
        tutores = tut.data;
        incidencias = inc.data;
      })
      .catch((err) => {
        error = err instanceof ApiError ? err.message : 'Error al cargar la información';
      })
      .finally(() => (cargando = false));
  });
</script>

<div class="w-full max-w-7xl mx-auto p-2 flex flex-col gap-5">

  <!-- HEADER -->
  <div class="flex items-center gap-3">
    <div class="flex items-center justify-center size-9 rounded-xl bg-primary/10">
      <GraduationCap class="size-5 text-primary" />
    </div>
    <div>
      <h2 class="text-xl font-bold text-primary">Información del Estudiante</h2>
      <p class="text-xs text-slate-500 dark:text-slate-400">
        Consulta los datos personales, académicos y el historial del alumno
      </p>
    </div>
  </div>

  {#if cargando}
    <div class="flex items-center justify-center gap-2 py-16 text-sm text-muted-foreground">
      <Loader2 class="size-4 animate-spin" /> Cargando información del estudiante…
    </div>
  {:else if error}
    <EmptyState icono="documento" variante="error"
      titulo="No pudimos cargar la información"
      descripcion={error}
      accionLabel="Regresar al listado" accionHref="/estudiantes" />
  {:else if !estudiante}
    <EmptyState icono="buscar"
      titulo="Estudiante no encontrado"
      descripcion="El estudiante que buscas no existe o fue eliminado del sistema."
      accionLabel="Regresar al listado" accionHref="/estudiantes" />
  {:else}

    <!-- BANNER -->
    <Alert.Root class="border-blue-200 bg-blue-50/60 dark:border-blue-900 dark:bg-blue-950/40">
      <Info class="size-4 text-blue-600 dark:text-blue-400" />
      <Alert.Title class="text-blue-800 dark:text-blue-300">Información general del estudiante</Alert.Title>
      <Alert.Description class="text-blue-700 dark:text-blue-400/90 text-xs">
        Revisa los datos personales, académicos, tutores vinculados e incidencias registradas.
      </Alert.Description>
    </Alert.Root>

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
                Información de identidad del estudiante
              </p>
            </div>
          </div>

          <div class="p-6 flex flex-col gap-6">

            <!-- Avatar + nombre -->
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
                    {estudiante.curp}
                  </p>
                </div>
                <Badge class={estadoBadgeClase}>
                  {estudiante.estado}
                </Badge>
              </div>
            </div>

            <!-- Identidad -->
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
                    {estudiante.curp}
                  </span>
                </div>
                <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                  <span class="text-xs text-slate-500 dark:text-slate-400">Nombres</span>
                  <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                    {estudiante.nombres}
                  </span>
                </div>
                <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                  <span class="text-xs text-slate-500 dark:text-slate-400">Apellido Paterno</span>
                  <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                    {estudiante.apellidoPaterno}
                  </span>
                </div>
                <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                  <span class="text-xs text-slate-500 dark:text-slate-400">Apellido Materno</span>
                  <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                    {estudiante.apellidoMaterno || '—'}
                  </span>
                </div>
              </div>
            </div>

          </div>
        </div>

        <!-- ============================================================
             CARD: DATOS ACADÉMICOS
             ============================================================ -->
        <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
            <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
              <BookOpen class="size-4 text-primary" />
            </div>
            <div class="flex-1">
              <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100">Datos académicos</h3>
              <p class="text-[11px] text-slate-500 dark:text-slate-400">
                Grupo, especialidad y generación del alumno
              </p>
            </div>
          </div>

          <div class="p-6 flex flex-col gap-6">
            <div class="flex flex-col gap-3">
              <div class="flex items-center gap-2">
                <GraduationCap class="size-3.5 text-slate-400" />
                <span class="text-[10px] font-bold uppercase tracking-widest text-slate-400 dark:text-slate-500">
                  Asignación académica
                </span>
                <div class="flex-1 border-b border-slate-100 dark:border-slate-800"></div>
              </div>

              <div class="grid grid-cols-1 md:grid-cols-2 gap-x-8 gap-y-1">
                <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                  <span class="text-xs text-slate-500 dark:text-slate-400">Grado y Grupo</span>
                  <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                    {estudiante.grado}° {estudiante.grupo}
                  </span>
                </div>
                <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                  <span class="text-xs text-slate-500 dark:text-slate-400">Tecnología</span>
                  <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                    {'tecnologia' in estudiante ? estudiante.tecnologia || '—' : '—'}
                  </span>
                </div>
                <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                  <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                    <Calendar class="size-3" /> Generación
                  </span>
                  <span class="text-xs font-mono font-medium text-slate-700 dark:text-slate-200">
                    {estudiante.anioInicio}–{estudiante.anioFin}
                  </span>
                </div>
                <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                  <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                    <Calendar class="size-3" /> Ingreso
                  </span>
                  <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                    {formatearFecha(estudiante.fechaIngreso)}
                  </span>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- ============================================================
             CARD: TUTORES
             ============================================================ -->
        <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
            <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
              <Users class="size-4 text-primary" />
            </div>
            <div class="flex-1">
              <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100 flex items-center gap-2">
                Tutores registrados
                {#if tutores.length > 0}
                  <span class="inline-flex items-center gap-1 px-2 py-0.5 rounded-full
                               bg-primary/10 text-primary text-[10px] font-bold">
                    {tutores.length}
                  </span>
                {/if}
              </h3>
              <p class="text-[11px] text-slate-500 dark:text-slate-400">
                Personas vinculadas como responsables del alumno
              </p>
            </div>
          </div>

          <div class="p-6">
            {#if tutores.length === 0}
              <div class="rounded-xl border border-dashed border-slate-200 dark:border-slate-800 py-8 text-center text-sm text-muted-foreground">
                Este estudiante no tiene tutores registrados.
              </div>
            {:else}
              <div class="grid grid-cols-1 md:grid-cols-2 gap-3">
                {#each tutores as t (t.curp)}
                  <a href="/tutores/informacion/{t.curp}"
                     class="rounded-xl border border-slate-200 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30 p-4
                            hover:border-primary hover:bg-primary/5 transition-colors">
                    <div class="flex items-start justify-between gap-3 mb-3">
                      <div class="flex-1 min-w-0">
                        <p class="text-sm font-semibold text-primary truncate">
                          {t.nombres} {t.apellidoPaterno} {t.apellidoMaterno ?? ''}
                        </p>
                        <p class="text-[10px] font-mono text-muted-foreground">{t.curp}</p>
                      </div>
                      <span class="text-[10px] font-semibold uppercase tracking-wider text-primary/80 bg-primary/10 px-2 py-0.5 rounded-full shrink-0">
                        {t.parentesco}
                      </span>
                    </div>
                    <div class="flex flex-col gap-1.5 text-xs">
                      <div class="flex items-center gap-2 text-slate-600 dark:text-slate-400">
                        <Phone class="size-3 shrink-0" />
                        <span>{t.telefono || 'Sin teléfono'}</span>
                      </div>
                      <div class="flex items-center gap-2 text-slate-600 dark:text-slate-400">
                        <Mail class="size-3 shrink-0" />
                        <span class="truncate">{t.email || 'Sin correo'}</span>
                      </div>
                    </div>
                  </a>
                {/each}
              </div>
            {/if}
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
                {#if incidencias.length > 0}
                  <span class="inline-flex items-center gap-1 px-2 py-0.5 rounded-full
                               bg-primary/10 text-primary text-[10px] font-bold">
                    {incidencias.length}
                  </span>
                {/if}
              </h3>
              <p class="text-[11px] text-slate-500 dark:text-slate-400">
                Historial completo de incidencias del alumno
              </p>
            </div>
          </div>

          <div class="p-6">
            {#if incidencias.length === 0}
              <div class="rounded-xl border border-dashed border-slate-200 dark:border-slate-800 py-8 text-center text-sm text-muted-foreground">
                Este estudiante no tiene incidencias registradas.
              </div>
            {:else}
              <div class="flex flex-col gap-3 max-h-130 overflow-y-auto pr-1">
                {#each incidencias as inc (inc.id)}
                  <div class="rounded-xl border border-slate-200 dark:border-slate-800 p-4">
                    <div class="flex items-center justify-between mb-2 flex-wrap gap-2">
                      <div class="flex items-center gap-2 flex-wrap">
                        <span class="inline-flex items-center font-mono text-[10px] font-medium
                                     text-primary bg-primary/5 px-2 py-0.5 rounded-md
                                     ring-1 ring-primary/10">
                          #{inc.id}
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
                        {formatearFecha(inc.fecha)}
                      </span>
                    </div>

                    <h4 class="font-semibold text-primary text-sm">{inc.motivoDescripcion}</h4>
                    <p class="text-sm text-slate-700 dark:text-slate-300 mt-1 leading-relaxed">
                      {inc.descripcion}
                    </p>

                    {#if inc.acuerdos && inc.acuerdos.length > 0}
                      <div class="mt-3 pl-3 border-l-2 border-secondary/40">
                        <div class="flex items-center gap-1.5 mb-2">
                          <ClipboardList class="size-3 text-secondary" />
                          <p class="text-xs font-semibold text-secondary">
                            Acuerdos ({inc.acuerdos.length})
                          </p>
                        </div>
                        <div class="flex flex-col gap-1.5">
                          {#each inc.acuerdos as ac (ac.id)}
                            <div class="rounded-md border border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/50 px-3 py-2">
                              <span class="inline-block text-[10px] font-semibold px-2 py-0.5 rounded-full mb-1
                                           bg-slate-100 text-slate-700 dark:bg-slate-800 dark:text-slate-300">
                                {ac.estatus}
                              </span>
                              <p class="text-xs text-slate-700 dark:text-slate-300">{ac.descripcion}</p>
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
            <UserCircle class="size-3.5 text-primary" />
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
                {estudiante.curp}
              </p>
            </div>
          </div>

          <Badge class={estadoBadgeClase + ' w-fit'}>
            {estudiante.estado}
          </Badge>

          <div class="flex flex-col gap-2.5 text-sm pt-3 border-t border-slate-100 dark:border-slate-800">
            <div class="flex justify-between items-center">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <GraduationCap class="size-3" /> Grupo
              </span>
              <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                {estudiante.grado}° {estudiante.grupo}
              </span>
            </div>
            <div class="flex justify-between items-center">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <Calendar class="size-3" /> Generación
              </span>
              <span class="text-xs font-mono font-medium text-slate-700 dark:text-slate-200">
                {estudiante.anioInicio}–{estudiante.anioFin}
              </span>
            </div>
            <div class="flex justify-between items-center">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <BookOpen class="size-3" /> Tecnología
              </span>
              <span class="text-[11px] font-medium text-slate-700 dark:text-slate-200 truncate max-w-35 text-right">
                {'tecnologia' in estudiante ? estudiante.tecnologia || '—' : '—'}
              </span>
            </div>
          </div>

          <!-- Resumen -->
          <div class="pt-3 border-t border-slate-100 dark:border-slate-800">
            <span class="text-[10px] font-semibold tracking-wider uppercase text-primary/70">
              Resumen
            </span>
            <div class="grid grid-cols-2 gap-2 mt-3">
              <div class="rounded-lg bg-primary/5 p-2.5 text-center">
                <p class="text-lg font-bold text-primary">{totalIncidencias}</p>
                <p class="text-[9px] uppercase tracking-wide text-muted-foreground">Incidencias</p>
              </div>
              <div class="rounded-lg bg-amber-50 dark:bg-amber-950/40 p-2.5 text-center">
                <p class="text-lg font-bold text-amber-700 dark:text-amber-300">{incidenciasLeves}</p>
                <p class="text-[9px] uppercase tracking-wide text-muted-foreground">Leves</p>
              </div>
              <div class="rounded-lg bg-rose-50 dark:bg-rose-950/40 p-2.5 text-center">
                <p class="text-lg font-bold text-rose-700 dark:text-rose-300">{incidenciasGraves}</p>
                <p class="text-[9px] uppercase tracking-wide text-muted-foreground">Graves</p>
              </div>
              <div class="rounded-lg bg-emerald-50 dark:bg-emerald-950/40 p-2.5 text-center">
                <p class="text-lg font-bold text-emerald-700 dark:text-emerald-300">{totalAcuerdos}</p>
                <p class="text-[9px] uppercase tracking-wide text-muted-foreground">Acuerdos</p>
              </div>
            </div>
          </div>

          <!-- Acciones -->
          <div class="flex flex-col gap-2 pt-3 border-t border-slate-100 dark:border-slate-800">
            <Button class="gap-2 w-full bg-primary hover:bg-primary/90 text-white"
              href="/estudiantes/actualizar/{estudiante.curp}">
              <Pencil class="size-4" /> Editar estudiante
            </Button>
            <Button variant="outline"
              class="border-slate-200 dark:border-slate-800 hover:bg-slate-50 dark:hover:bg-slate-800 w-full gap-2"
              href="/expedientes">
              <Eye class="size-4" /> Ver expediente completo
            </Button>
          </div>
        </div>
      </div>
    </div>

    <!-- REGRESAR -->
    <div class="flex justify-end pt-2">
      <Button variant="outline"
        class="border-slate-200 dark:border-slate-800 hover:bg-slate-50 dark:hover:bg-slate-800 px-6"
        href="/estudiantes/consultar">
        Regresar
      </Button>
    </div>
  {/if}
</div>