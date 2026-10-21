<script lang="ts">
  import { page } from '$app/stores';
  import { goto } from '$app/navigation';
  import { Button, buttonVariants } from '$lib/components/ui/button/index.js';
  import { Input } from '$lib/components/ui/input/index.js';
  import { Label } from '$lib/components/ui/label/index.js';
  import * as Select from '$lib/components/ui/select/index.js';
  import * as Dialog from '$lib/components/ui/dialog/index.js';
  import * as Alert from '$lib/components/ui/alert/index.js';
  import { Badge } from '$lib/components/ui/badge/index.js';
  import {
    Loader2, CheckCircle2, XCircle, AlertTriangle, Info,
    FileText, UserCircle, Search, ClipboardList, GraduationCap,
    Fingerprint, IdCard, FileCheck, Hash, Calendar, Clock,
    ClipboardCheck, Tag, AlertCircle,
  } from '@lucide/svelte/icons';
  import EmptyState from '$lib/components/EmptyState.svelte';
  import AgreementForm, { type AgreementInput } from '$lib/components/expedientes/AgreementForm.svelte';
  import { estudiantesApi, incidenciasApi } from '../../../../lib/api/endpoints.ts';
  import { ApiError } from '../../../../lib/api/errors.ts';
  import { SEVERIDAD_BADGE } from '../../../../lib/utils/incidencias.ts';
  import type { Estudiante, Incidencia } from '../../../../lib/types/api.ts';

  // ============================================================
  // Query param (para precarga desde el listado de expedientes)
  // ============================================================
  const curpParam = $derived($page.url.searchParams.get('curp'));

  // ============================================================
  // Estado
  // ============================================================
  let grado = $state('');
  let grupo = $state('');
  let curp = $state('');
  let idIncidencia = $state('');

  let estudiantes = $state<Estudiante[]>([]);
  let incidencias = $state<Incidencia[]>([]);
  let cargandoEstudiantes = $state(false);
  let cargandoIncidencias = $state(false);
  let precargando = $state(false);
  let enviando = $state(false);
  let errorCarga = $state('');
  let errorValidacion = $state('');

  let dialogConfirm = $state(false);
  let dialogSuccess = $state(false);
  let dialogError = $state(false);
  let mensajeError = $state('');
  let datosPendientes = $state<AgreementInput | null>(null);

  // ============================================================
  // Derivados
  // ============================================================
  const estudianteSeleccionado = $derived(
    estudiantes.find((e) => e.curp === curp) ?? null
  );

  const incidenciaSeleccionada = $derived(
    incidencias.find((i) => String(i.id) === idIncidencia) ?? null
  );

  const iniciales = $derived(
    estudianteSeleccionado
      ? `${estudianteSeleccionado.nombres[0] ?? ''}${estudianteSeleccionado.apellidoPaterno[0] ?? ''}`.toUpperCase()
      : '?'
  );

  const nombreCompleto = $derived(
    estudianteSeleccionado
      ? `${estudianteSeleccionado.nombres} ${estudianteSeleccionado.apellidoPaterno} ${estudianteSeleccionado.apellidoMaterno ?? ''}`.trim()
      : ''
  );

  const totalAcuerdos = $derived(
    incidenciaSeleccionada?.acuerdos?.length ?? 0
  );

  const pasosCompletados = $derived.by(() => {
    let c = 0;
    if (curp) c++;
    if (idIncidencia) c++;
    if (incidenciaSeleccionada) c++;
    return c;
  });

  // ============================================================
  // Precarga desde ?curp=XXXX
  // ============================================================
  $effect(() => {
    const param = curpParam;
    if (!param) return;
    if (curp === param) return;

    precargando = true;
    errorCarga = '';

    (async () => {
      try {
        const res = await estudiantesApi.obtener(param);
        const est = res.data;

        grado = est.grado;
        grupo = est.grupo;
        estudiantes = [est];

        setTimeout(() => {
          curp = est.curp;
          precargando = false;
        }, 50);
      } catch (err) {
        errorCarga = err instanceof ApiError
          ? err.message
          : 'No se pudo cargar el estudiante del enlace';
        precargando = false;
      }
    })();
  });

  // ============================================================
  // Cargar estudiantes al elegir grado/grupo
  // ============================================================
  $effect(() => {
    const g = grado;
    const gr = grupo;
    const curpPrecargada = curpParam;

    if (curpPrecargada && curp === curpPrecargada) return;

    if (g && gr) {
      cargandoEstudiantes = true;
      curp = '';
      idIncidencia = '';
      incidencias = [];
      errorCarga = '';

      estudiantesApi.listar({ grado: g, grupo: gr })
        .then((r) => (estudiantes = r.data))
        .catch((err) => {
          errorCarga = err instanceof ApiError ? err.message : 'Error al cargar estudiantes';
        })
        .finally(() => (cargandoEstudiantes = false));
    } else {
      estudiantes = [];
      curp = '';
      incidencias = [];
    }
  });

  // ============================================================
  // Cargar incidencias al elegir estudiante
  // ============================================================
  $effect(() => {
    if (curp) {
      cargandoIncidencias = true;
      idIncidencia = '';
      incidencias = [];

      incidenciasApi.porEstudiante(curp)
        .then((r) => (incidencias = r.data))
        .catch((err) => {
          errorCarga = err instanceof ApiError ? err.message : 'Error al cargar incidencias';
        })
        .finally(() => (cargandoIncidencias = false));
    } else {
      incidencias = [];
      idIncidencia = '';
    }
  });

  // ============================================================
  // Form submit
  // ============================================================
  function handleAgreementSubmit(data: AgreementInput) {
    errorValidacion = '';
    if (!idIncidencia) return;
    datosPendientes = data;
    dialogConfirm = true;
  }

  // ============================================================
  // Confirmar creación
  // ============================================================
  async function confirmarCreacion(e: SubmitEvent) {
    e.preventDefault();
    if (!datosPendientes || !idIncidencia || enviando) return;

    enviando = true;
    errorValidacion = '';
    mensajeError = '';

    try {
      await incidenciasApi.agregarAcuerdo(Number(idIncidencia), {
        descripcion: datosPendientes.descripcion,
        estatus: datosPendientes.estatus,
      });
      dialogConfirm = false;
      dialogSuccess = true;
    } catch (err) {
      dialogConfirm = false;
      mensajeError = err instanceof ApiError ? err.message : 'Error al crear acuerdo';
      dialogError = true;
    } finally {
      enviando = false;
    }
  }

  function reintentar() {
    dialogError = false;
    setTimeout(() => (dialogConfirm = true), 150);
  }

  function irAExpedientes() {
    dialogSuccess = false;
    goto('/expedientes');
  }

  function formatearFecha(iso: string | undefined) {
    if (!iso) return '—';
    return new Date(iso).toLocaleDateString('es-MX', {
      day: '2-digit',
      month: 'short',
      year: 'numeric',
    });
  }
</script>

<div class="w-full max-w-7xl mx-auto p-2 flex flex-col gap-5">

  <!-- HEADER -->
  <div class="flex items-center gap-3">
    <div class="flex items-center justify-center size-9 rounded-xl bg-primary/10">
      <ClipboardCheck class="size-5 text-primary" />
    </div>
    <div>
      <h2 class="text-xl font-bold text-primary">Actualizar Expediente</h2>
      <p class="text-xs text-slate-500 dark:text-slate-400">
        Anexa un acuerdo a una incidencia del expediente
      </p>
    </div>
  </div>

  <!-- ERROR DE CARGA -->
  {#if errorCarga}
    <Alert.Root variant="destructive">
      <AlertTriangle class="size-4" />
      <Alert.Title>No se pudo cargar</Alert.Title>
      <Alert.Description>{errorCarga}</Alert.Description>
    </Alert.Root>
  {/if}

  <!-- ERROR VALIDACIÓN -->
  {#if errorValidacion}
    <Alert.Root variant="destructive">
      <AlertTriangle class="size-4" />
      <Alert.Title>Revisa los datos</Alert.Title>
      <Alert.Description>{errorValidacion}</Alert.Description>
    </Alert.Root>
  {/if}

  <div class="flex flex-col lg:flex-row gap-6 items-start w-full">
    <div class="flex-1 w-full flex flex-col gap-5 lg:w-2/3">

      <!-- INFO BANNER -->
      {#if curpParam}
        <Alert.Root class="border-amber-200 bg-amber-50/60 dark:border-amber-900 dark:bg-amber-950/40">
          <Info class="size-4 text-amber-600 dark:text-amber-400" />
          <Alert.Title class="text-amber-800 dark:text-amber-300">Modo actualización</Alert.Title>
          <Alert.Description class="text-amber-700 dark:text-amber-400/90 text-xs">
            Estás actualizando el expediente del estudiante con CURP
            <code class="font-mono text-amber-900 dark:text-amber-300 bg-amber-100/60 dark:bg-amber-900/40 px-1.5 py-0.5 rounded">
              {curpParam}
            </code>.
            Selecciona la incidencia y captura el acuerdo.
          </Alert.Description>
        </Alert.Root>
      {:else}
        <Alert.Root class="border-blue-200 bg-blue-50/60 dark:border-blue-900 dark:bg-blue-950/40">
          <Info class="size-4 text-blue-600 dark:text-blue-400" />
          <Alert.Title class="text-blue-800 dark:text-blue-300">Registrando acuerdo</Alert.Title>
          <Alert.Description class="text-blue-700 dark:text-blue-400/90 text-xs">
            Selecciona al estudiante y la incidencia a la que quieres agregar un acuerdo.
            Al guardar, se anexará al expediente del alumno.
          </Alert.Description>
        </Alert.Root>
      {/if}

      <!-- ============================================================
           CARD: ESTUDIANTE
           ============================================================ -->
      <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

        <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
          <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
            <UserCircle class="size-4 text-primary" />
          </div>
          <div class="flex-1">
            <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100">Estudiante</h3>
            <p class="text-[11px] text-slate-500 dark:text-slate-400">
              Selecciona al estudiante cuyo expediente vas a actualizar
            </p>
          </div>
          {#if estudianteSeleccionado}
            <span class="text-[10px] font-semibold uppercase tracking-wider
                         px-2.5 py-1 rounded-full bg-emerald-100 text-emerald-700
                         flex items-center gap-1.5 dark:bg-emerald-950 dark:text-emerald-300">
              <span class="size-1.5 rounded-full bg-emerald-500"></span>
              Seleccionado
            </span>
          {/if}
        </div>

        <div class="p-6 flex flex-col gap-4">

          <!-- PRECARGANDO -->
          {#if precargando}
            <div class="flex items-center justify-center gap-2 py-6 text-sm text-muted-foreground">
              <Loader2 class="size-4 animate-spin" /> Cargando datos del expediente…
            </div>
          {:else if !estudianteSeleccionado}
            <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
              <div class="grid gap-1.5">
                <Label class="text-xs font-medium text-slate-600 dark:text-slate-400">Grado</Label>
                <Select.Root type="single" bind:value={grado}>
                  <Select.Trigger class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 w-full">
                    {grado ? `${grado}°` : 'Seleccione Grado'}
                  </Select.Trigger>
                  <Select.Content>
                    <Select.Item value="1">1°</Select.Item>
                    <Select.Item value="2">2°</Select.Item>
                    <Select.Item value="3">3°</Select.Item>
                  </Select.Content>
                </Select.Root>
              </div>

              <div class="grid gap-1.5">
                <Label class="text-xs font-medium text-slate-600 dark:text-slate-400">Grupo</Label>
                <Select.Root type="single" bind:value={grupo}>
                  <Select.Trigger class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 w-full">
                    {grupo || 'Seleccione Grupo'}
                  </Select.Trigger>
                  <Select.Content>
                    {#each 'ABCDEF'.split('') as g}
                      <Select.Item value={g}>Grupo {g}</Select.Item>
                    {/each}
                  </Select.Content>
                </Select.Root>
              </div>

              <div class="grid gap-1.5">
                <Label class="text-xs font-medium text-slate-600 dark:text-slate-400">Estudiante</Label>
                <Select.Root type="single" bind:value={curp}>
                  <Select.Trigger class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 w-full">
                    {estudiantes.length === 0 ? 'Sin estudiantes' : 'Seleccionar estudiante'}
                  </Select.Trigger>
                  <Select.Content>
                    {#each estudiantes as e (e.curp)}
                      <Select.Item value={e.curp}>
                        {e.nombres} {e.apellidoPaterno} {e.apellidoMaterno ?? ''}
                      </Select.Item>
                    {/each}
                  </Select.Content>
                </Select.Root>
              </div>
            </div>

            {#if cargandoEstudiantes}
              <div class="flex items-center gap-2 py-2 text-sm text-muted-foreground">
                <Loader2 class="size-4 animate-spin" /> Cargando estudiantes…
              </div>
            {/if}
          {:else}
            <!-- ESTUDIANTE SELECCIONADO -->
            <div class="rounded-xl border border-primary/20 bg-primary/5 p-4">
              <div class="flex items-center gap-3 mb-4">
                <div class="flex items-center justify-center size-12 rounded-full
                            bg-linear-to-br from-primary to-primary/70
                            text-white font-bold ring-2 ring-white dark:ring-slate-900 shrink-0">
                  {iniciales}
                </div>
                <div class="flex-1 min-w-0">
                  <p class="text-sm font-semibold text-slate-800 dark:text-slate-100 truncate">
                    {nombreCompleto}
                  </p>
                  <p class="text-[10px] font-mono text-muted-foreground truncate">
                    {estudianteSeleccionado.curp}
                  </p>
                </div>
                <button
                  type="button"
                  onclick={() => {
                    curp = '';
                    if (curpParam) goto('/expedientes/actualizar');
                  }}
                  class="text-xs font-medium text-primary hover:underline shrink-0"
                >
                  Cambiar
                </button>
              </div>

              <div class="grid grid-cols-1 md:grid-cols-3 gap-3">
                <div class="grid gap-1.5">
                  <Label class="text-xs font-medium text-slate-600 dark:text-slate-400 flex items-center gap-1.5">
                    <IdCard class="size-3" /> CURP
                  </Label>
                  <Input value={estudianteSeleccionado.curp} disabled class="bg-white dark:bg-slate-900 font-mono text-xs" />
                </div>
                <div class="grid gap-1.5">
                  <Label class="text-xs font-medium text-slate-600 dark:text-slate-400">Grado</Label>
                  <Input value={`${estudianteSeleccionado.grado}°`} disabled class="bg-white dark:bg-slate-900" />
                </div>
                <div class="grid gap-1.5">
                  <Label class="text-xs font-medium text-slate-600 dark:text-slate-400">Grupo</Label>
                  <Input value={estudianteSeleccionado.grupo} disabled class="bg-white dark:bg-slate-900" />
                </div>
              </div>
            </div>
          {/if}
        </div>
      </div>

      <!-- ============================================================
           CARD: INCIDENCIA MOTIVANTE
           ============================================================ -->
      {#if curp}
        <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
            <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
              <FileText class="size-4 text-primary" />
            </div>
            <div class="flex-1">
              <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100 flex items-center gap-2">
                Incidencia a la que se anexará el acuerdo
                {#if incidencias.length > 0}
                  <span class="inline-flex items-center gap-1 px-2 py-0.5 rounded-full
                               bg-primary/10 text-primary text-[10px] font-bold">
                    {incidencias.length}
                  </span>
                {/if}
              </h3>
              <p class="text-[11px] text-slate-500 dark:text-slate-400">
                Selecciona la incidencia donde se registrará el acuerdo
              </p>
            </div>
            {#if incidenciaSeleccionada}
              <span class="text-[10px] font-semibold uppercase tracking-wider
                           px-2.5 py-1 rounded-full bg-emerald-100 text-emerald-700
                           flex items-center gap-1.5 dark:bg-emerald-950 dark:text-emerald-300">
                <span class="size-1.5 rounded-full bg-emerald-500"></span>
                Seleccionada
              </span>
            {/if}
          </div>

          <div class="p-6">
            {#if cargandoIncidencias}
              <div class="flex items-center justify-center gap-2 py-8 text-sm text-muted-foreground">
                <Loader2 class="size-4 animate-spin" /> Cargando incidencias…
              </div>
            {:else if incidencias.length === 0}
              <Alert.Root class="border-amber-200 bg-amber-50/60 dark:border-amber-900 dark:bg-amber-950/40">
                <AlertTriangle class="size-4 text-amber-600 dark:text-amber-400" />
                <Alert.Title class="text-amber-800 dark:text-amber-300">Sin incidencias registradas</Alert.Title>
                <Alert.Description class="text-amber-700 dark:text-amber-400/90 text-xs">
                  Este estudiante no tiene incidencias. Registra primero una incidencia
                  antes de agregar un acuerdo.
                </Alert.Description>
              </Alert.Root>
            {:else}
              <div class="w-full overflow-hidden rounded-xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900">
                <table class="w-full text-left text-sm">
                  <thead class="bg-secondary">
                    <tr>
                      <th class="w-12 px-3 py-3"></th>
                      <th class="px-3 py-3 text-xs font-semibold uppercase tracking-wider text-white">Folio</th>
                      <th class="px-3 py-3 text-xs font-semibold uppercase tracking-wider text-white">Motivo</th>
                      <th class="px-3 py-3 text-xs font-semibold uppercase tracking-wider text-white text-center">Severidad</th>
                      <th class="px-3 py-3 text-xs font-semibold uppercase tracking-wider text-white text-right">Fecha</th>
                    </tr>
                  </thead>
                  <tbody class="divide-y divide-slate-100 dark:divide-slate-800">
                    {#each incidencias as i (i.id)}
                      {@const sel = idIncidencia === String(i.id)}
                      <tr
                        class="cursor-pointer transition-colors
                               {sel
                                 ? 'bg-primary/5 border-l-4 border-l-primary'
                                 : 'hover:bg-slate-50 dark:hover:bg-slate-800/50 border-l-4 border-l-transparent'}"
                        onclick={() => (idIncidencia = String(i.id))}
                      >
                        <td class="px-3 py-3 align-middle">
                          <input
                            type="radio"
                            name="incidencia"
                            value={String(i.id)}
                            checked={sel}
                            onchange={() => (idIncidencia = String(i.id))}
                            aria-label={`Seleccionar incidencia ${i.folio}`}
                            class="size-4 accent-primary cursor-pointer"
                          />
                        </td>
                        <td class="px-3 py-3 align-middle">
                          <span class="inline-flex items-center font-mono text-xs font-medium
                                       text-primary bg-primary/5 px-2 py-1 rounded-md
                                       ring-1 ring-primary/10">
                            {i.folio}
                          </span>
                        </td>
                        <td class="px-3 py-3 align-middle">
                          <div class="flex flex-col">
                            <span class="text-sm text-slate-800 dark:text-slate-100 font-medium leading-tight">
                              {i.motivoDescripcion}
                            </span>
                            {#if i.motivoCategoria}
                              <span class="text-[10px] text-slate-400 leading-tight mt-0.5 uppercase tracking-wide">
                                {i.motivoCategoria}
                              </span>
                            {/if}
                          </div>
                        </td>
                        <td class="px-3 py-3 align-middle text-center">
                          <Badge class="{SEVERIDAD_BADGE[i.nivelSeveridad]} inline-flex items-center gap-1.5">
                            <span class="size-1.5 rounded-full bg-current opacity-80"></span>
                            {i.nivelSeveridad}
                          </Badge>
                        </td>
                        <td class="px-3 py-3 align-middle text-right">
                          <span class="text-xs text-slate-500 dark:text-slate-400 font-medium">
                            {formatearFecha(i.fecha)}
                          </span>
                        </td>
                      </tr>
                    {/each}
                  </tbody>
                </table>
              </div>
            {/if}
          </div>
        </div>
      {/if}

      <!-- ============================================================
           CARD: DATOS DEL ACUERDO
           ============================================================ -->
      {#if incidenciaSeleccionada}
        <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
            <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
              <ClipboardList class="size-4 text-primary" />
            </div>
            <div class="flex-1">
              <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100">Datos del acuerdo</h3>
              <p class="text-[11px] text-slate-500 dark:text-slate-400">
                Captura la descripción y el estatus del acuerdo
              </p>
            </div>
          </div>

          <div class="p-6 flex flex-col gap-6">

            <!-- SECCIÓN: Incidencia destino -->
            <div class="flex flex-col gap-3">
              <div class="flex items-center gap-2">
                <FileCheck class="size-3.5 text-slate-400" />
                <span class="text-[10px] font-bold uppercase tracking-widest text-slate-400 dark:text-slate-500">
                  Anexando a
                </span>
                <div class="flex-1 border-b border-slate-100 dark:border-slate-800"></div>
              </div>

              <div class="rounded-xl border border-primary/20 bg-primary/5 p-4">
                <div class="flex items-center gap-3 flex-wrap">
                  <div class="flex items-center justify-center size-10 rounded-lg bg-white dark:bg-slate-900 border border-primary/20 shrink-0">
                    <FileText class="size-4 text-primary" />
                  </div>
                  <div class="flex-1 min-w-0">
                    <div class="flex items-center gap-2 mb-0.5">
                      <span class="font-mono text-xs font-bold text-primary">
                        {incidenciaSeleccionada.folio}
                      </span>
                      <Badge class={SEVERIDAD_BADGE[incidenciaSeleccionada.nivelSeveridad]}>
                        {incidenciaSeleccionada.nivelSeveridad}
                      </Badge>
                    </div>
                    <p class="text-xs text-slate-700 dark:text-slate-300 truncate">
                      {incidenciaSeleccionada.motivoDescripcion}
                    </p>
                  </div>
                </div>
              </div>
            </div>

            <!-- SECCIÓN: Formulario -->
            <div class="flex flex-col gap-3">
              <div class="flex items-center gap-2">
                <ClipboardList class="size-3.5 text-slate-400" />
                <span class="text-[10px] font-bold uppercase tracking-widest text-slate-400 dark:text-slate-500">
                  Acuerdo
                </span>
                <div class="flex-1 border-b border-slate-100 dark:border-slate-800"></div>
              </div>

              <AgreementForm
                initialData={{
                  descripcion: '',
                  estatus: 'ABIERTO',
                  id_acuerdo: '',
                  fecha_creacion: new Date().toISOString(),
                  id_incidencia: idIncidencia,
                }}
                onSubmit={handleAgreementSubmit}
                {enviando}
              />
            </div>

          </div>
        </div>
      {/if}

      <!-- ============================================================
           EMPTY STATE: sin estudiante
           ============================================================ -->
      {#if !curp && !precargando}
        <div class="rounded-2xl border border-dashed border-slate-200 dark:border-slate-800 py-12 bg-white dark:bg-slate-900">
          <div class="flex flex-col items-center gap-3 text-center">
            <div class="rounded-full bg-primary/10 p-3">
              <Search class="size-6 text-primary" />
            </div>
            <div>
              <p class="text-sm font-medium text-slate-700 dark:text-slate-300">Sin estudiante</p>
              <p class="text-xs text-muted-foreground mt-1">
                Selecciona grado, grupo y estudiante para comenzar.
              </p>
            </div>
          </div>
        </div>
      {/if}
    </div>

    <!-- ============================================================
         CARD LATERAL: RESUMEN
         ============================================================ -->
    <div class="w-full lg:w-1/3 rounded-2xl border border-slate-200 dark:border-slate-800
                bg-white dark:bg-slate-900 shadow-sm mt-4 lg:mt-0 lg:sticky lg:top-4 self-start overflow-hidden">

      <div class="px-5 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30 flex items-center gap-2.5">
        <div class="flex items-center justify-center size-7 rounded-lg bg-primary/10">
          <ClipboardCheck class="size-3.5 text-primary" />
        </div>
        <h3 class="text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider">
          Resumen
        </h3>
      </div>

      <div class="p-5 flex flex-col gap-4">
        {#if estudianteSeleccionado}
          <!-- Estudiante -->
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
                {estudianteSeleccionado.curp}
              </p>
            </div>
          </div>

          <!-- Datos del estudiante -->
          <div class="flex flex-col gap-2.5 text-sm pt-3 border-t border-slate-100 dark:border-slate-800">
            <span class="text-[10px] font-semibold tracking-wider uppercase text-primary/70">
              Estudiante
            </span>

            <div class="flex justify-between items-center">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <GraduationCap class="size-3" /> Grupo
              </span>
              <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                {estudianteSeleccionado.grado}° {estudianteSeleccionado.grupo}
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
              <div class="flex justify-between items-center pt-1.5 border-t border-slate-100 dark:border-slate-800">
                <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                  <ClipboardList class="size-3" /> Acuerdos actuales
                </span>
                <span class="text-xs font-semibold text-slate-700 dark:text-slate-200">
                  {totalAcuerdos}
                </span>
              </div>
            </div>
          {/if}

          <!-- Progreso -->
          <div class="pt-3 border-t border-slate-100 dark:border-slate-800">
            <div class="flex items-center justify-between mb-2">
              <span class="text-[10px] font-semibold uppercase tracking-wider text-slate-400 dark:text-slate-500">
                Progreso
              </span>
              <span class="text-[10px] font-bold text-primary">
                {pasosCompletados}/3
              </span>
            </div>
            <div class="flex gap-1">
              {#each [0, 1, 2] as i}
                <div
                  class="h-1.5 flex-1 rounded-full transition-colors duration-300
                         {i < pasosCompletados ? 'bg-primary' : 'bg-slate-200 dark:bg-slate-800'}"
                ></div>
              {/each}
            </div>
            <p class="text-[10px] text-slate-400 mt-2 leading-relaxed">
              {#if pasosCompletados === 3}
                Listo para anexar el acuerdo.
              {:else}
                Selecciona estudiante e incidencia para continuar.
              {/if}
            </p>
          </div>

          <!-- Acciones -->
          <div class="pt-3 border-t border-slate-100 dark:border-slate-800">
            <Button
              variant="outline"
              class="border-slate-200 dark:border-slate-800 hover:bg-slate-50 dark:hover:bg-slate-800 w-full"
              href="/expedientes"
            >
              Regresar
            </Button>
          </div>
        {:else}
          <div class="flex flex-col items-center justify-center gap-3 py-8 text-center">
            <div class="rounded-full bg-primary/10 p-3">
              <UserCircle class="size-6 text-primary" />
            </div>
            <div>
              <p class="text-sm font-medium text-slate-700 dark:text-slate-300">Sin estudiante</p>
              <p class="text-xs text-muted-foreground mt-1">
                Selecciona un estudiante para ver el resumen.
              </p>
            </div>
          </div>
        {/if}
      </div>
    </div>
  </div>
</div>

<!-- ============================================================
     DIALOG CONFIRMACIÓN
     ============================================================ -->
<Dialog.Root bind:open={dialogConfirm}>
  <Dialog.Content class="sm:max-w-120">
    <form onsubmit={confirmarCreacion}>
      <Dialog.Header>
        <div class="flex items-center justify-center size-12 rounded-full bg-primary/10 text-primary mx-auto mb-2">
          <ClipboardList class="size-6" />
        </div>
        <Dialog.Title class="font-bold text-center">¿Confirmar acuerdo?</Dialog.Title>
        <Dialog.Description class="text-center">
          Se agregará un acuerdo a la incidencia seleccionada.
          Esta acción quedará registrada en el expediente del estudiante.
        </Dialog.Description>
      </Dialog.Header>

      <div class="rounded-lg border border-slate-200 dark:border-slate-800 bg-slate-50/60 dark:bg-slate-800/50 px-4 py-3 text-xs space-y-2 mb-4">
        <div class="flex items-start justify-between gap-3">
          <span class="text-slate-500 dark:text-slate-400 shrink-0">Estudiante:</span>
          <span class="font-medium text-slate-700 dark:text-slate-200 text-right truncate max-w-55">
            {nombreCompleto}
          </span>
        </div>
        <div class="flex items-center justify-between gap-3">
          <span class="text-slate-500 dark:text-slate-400">Incidencia:</span>
          <span class="font-mono text-primary font-medium">
            {incidenciaSeleccionada?.folio}
          </span>
        </div>
        <div class="flex items-center justify-between gap-3">
          <span class="text-slate-500 dark:text-slate-400">Estatus:</span>
          <span class="font-medium text-slate-700 dark:text-slate-200">
            {datosPendientes?.estatus ?? '—'}
          </span>
        </div>
        <div class="flex items-start justify-between gap-3 pt-1.5 border-t border-slate-200 dark:border-slate-700">
          <span class="text-slate-500 dark:text-slate-400 shrink-0">Descripción:</span>
          <span class="font-medium text-slate-700 dark:text-slate-200 text-right flex-1 line-clamp-2">
            {datosPendientes?.descripcion ?? '—'}
          </span>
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
        <Dialog.Title class="text-lg font-bold">Acuerdo creado</Dialog.Title>
        <Dialog.Description class="text-sm text-muted-foreground">
          El acuerdo se registró correctamente y se anexó al expediente de
          <strong> {nombreCompleto}</strong>.
        </Dialog.Description>
      </Dialog.Header>
      <Dialog.Footer class="w-full flex-col-reverse sm:flex-row sm:justify-center gap-2">
        <Button
          variant="outline"
          onclick={() => {
            dialogSuccess = false;
            idIncidencia = '';
          }}
          class="w-full sm:w-auto px-6"
        >
          Crear otro
        </Button>
        <Button onclick={irAExpedientes}
          class="w-full sm:w-auto px-6 gap-2 bg-primary hover:bg-primary/90 text-white">
          <FileCheck class="size-4" /> Ver expedientes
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