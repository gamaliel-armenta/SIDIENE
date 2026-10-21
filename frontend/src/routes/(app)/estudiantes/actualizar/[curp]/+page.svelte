<script lang="ts">
  import { page } from '$app/stores';
  import { goto } from '$app/navigation';
  import { Button, buttonVariants } from '$lib/components/ui/button/index.js';
  import { Input } from '$lib/components/ui/input/index.js';
  import { Label } from '$lib/components/ui/label/index.js';
  import * as Select from '$lib/components/ui/select/index.js';
  import * as Dialog from '$lib/components/ui/dialog/index.js';
  import * as Alert from '$lib/components/ui/alert/index.js';
  import {
    Loader2, CheckCircle2, XCircle, AlertTriangle, Info, Save,
    UserCircle, Fingerprint, IdCard, GraduationCap, BookOpen,
    Calendar, UserCog, AlertCircle,
  } from '@lucide/svelte/icons';
  import { estudiantesApi } from '../../../../../lib/api/endpoints.ts';
  import { ApiError } from '../../../../../lib/api/errors.ts';
  import type { Estudiante } from '../../../../../lib/types/api.ts';

  const curp = $derived($page.params.curp);

  let nombres = $state('');
  let apellidoPaterno = $state('');
  let apellidoMaterno = $state('');
  let grado = $state('');
  let grupo = $state('');
  let tecnologia = $state('');
  let estado = $state('ACTIVO');

  let cargando = $state(true);
  let enviando = $state(false);

  let errorCarga = $state('');
  let errorValidacion = $state('');
  let erroresCampo = $state<Record<string, string[]>>({});
  let dialogConfirm = $state(false);
  let dialogSuccess = $state(false);
  let dialogError = $state(false);
  let mensajeError = $state('');

  let original = $state({
    nombres: '', apellidoPaterno: '', apellidoMaterno: '',
    grado: '', grupo: '', tecnologia: '', estado: 'ACTIVO',
  });

  let datosPendientes = $state<any>(null);

  const nombreCompleto = $derived(
    `${nombres} ${apellidoPaterno} ${apellidoMaterno ?? ''}`.trim() || 'Sin nombre'
  );

  const iniciales = $derived(
    `${nombres[0] ?? ''}${apellidoPaterno[0] ?? ''}`.toUpperCase() || '?'
  );

  const cambioEstado = $derived(estado !== original.estado);
  const cambioGradoGrupo = $derived(grado !== original.grado || grupo !== original.grupo);
  const cambioTecnologia = $derived(tecnologia !== original.tecnologia);

  const hayCambios = $derived(
    nombres !== original.nombres ||
    apellidoPaterno !== original.apellidoPaterno ||
    apellidoMaterno !== original.apellidoMaterno ||
    cambioGradoGrupo ||
    cambioTecnologia ||
    cambioEstado
  );

  const esEgreso = $derived(estado === 'EGRESADO' && original.estado !== 'EGRESADO');
  const esBaja = $derived(estado === 'BAJA_ADMINISTRATIVA' && original.estado !== 'BAJA_ADMINISTRATIVA');

  const etiquetasEstado: Record<string, string> = {
    ACTIVO: 'Activo', EGRESADO: 'Egresado', BAJA_ADMINISTRATIVA: 'Baja Administrativa',
  };

  type EstudianteActualizable = Estudiante & {
    tecnologia: string;
  };

  $effect(() => {
    if (!curp) return;
    cargando = true;
    errorCarga = '';

    estudiantesApi.obtener(curp)
      .then((res) => {
        const e = res.data as EstudianteActualizable;
        nombres = e.nombres;
        apellidoPaterno = e.apellidoPaterno;
        apellidoMaterno = e.apellidoMaterno ?? '';
        grado = e.grado;
        grupo = e.grupo;
        tecnologia = e.tecnologia;
        estado = e.estado;

        original = {
          nombres: e.nombres, apellidoPaterno: e.apellidoPaterno,
          apellidoMaterno: e.apellidoMaterno ?? '', grado: e.grado,
          grupo: e.grupo, tecnologia: e.tecnologia, estado: e.estado,
        };
      })
      .catch((err) => {
        errorCarga = err instanceof ApiError ? err.message : 'Error al cargar';
      })
      .finally(() => (cargando = false));
  });

  function handleSubmit(e: SubmitEvent) {
    e.preventDefault();
    errorValidacion = '';
    erroresCampo = {};

    if (!nombres.trim()) return (errorValidacion = 'Los nombres son obligatorios');
    if (!apellidoPaterno.trim()) return (errorValidacion = 'El apellido paterno es obligatorio');
    if (!grado) return (errorValidacion = 'Selecciona el grado');
    if (!grupo) return (errorValidacion = 'Selecciona el grupo');
    if (!tecnologia) return (errorValidacion = 'Selecciona la tecnología');
    if (!hayCambios) return (errorValidacion = 'No hay cambios que guardar');

    datosPendientes = {
      nombres, apellidoPaterno,
      apellidoMaterno: apellidoMaterno || undefined,
      grado, grupo, tecnologia, estado,
    };

    dialogConfirm = true;
  }

  async function confirmarActualizacion(e: SubmitEvent) {
    e.preventDefault();
    if (!datosPendientes || enviando) return;

    enviando = true;
    errorValidacion = '';
    mensajeError = '';

    try {
      await estudiantesApi.actualizar(String(curp), datosPendientes);
      dialogConfirm = false;
      dialogSuccess = true;
      setTimeout(() => goto('/estudiantes'), 2500);
    } catch (err) {
      dialogConfirm = false;
      if (err instanceof ApiError) {
        mensajeError = err.message;
        if (err.errors) {
          erroresCampo = err.errors;
          errorValidacion = Object.values(err.errors).flat().join(' · ');
        }
      } else {
        mensajeError = 'Error inesperado al actualizar';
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

  function descartarCambios() {
    nombres = original.nombres;
    apellidoPaterno = original.apellidoPaterno;
    apellidoMaterno = original.apellidoMaterno;
    grado = original.grado;
    grupo = original.grupo;
    tecnologia = original.tecnologia;
    estado = original.estado;
    errorValidacion = '';
  }
</script>

<div class="w-full max-w-7xl mx-auto p-2 flex flex-col gap-5">

  <!-- HEADER -->
  <div class="flex items-center gap-3">
    <div class="flex items-center justify-center size-9 rounded-xl bg-primary/10">
      <UserCog class="size-5 text-primary" />
    </div>
    <div>
      <h2 class="text-xl font-bold text-primary">Actualizar Estudiante</h2>
      <p class="text-xs text-slate-500 dark:text-slate-400">
        Edita los datos personales e institucionales del alumno
      </p>
    </div>
  </div>

  {#if errorCarga}
    <Alert.Root variant="destructive">
      <AlertTriangle class="size-4" />
      <Alert.Title>No se pudo cargar</Alert.Title>
      <Alert.Description>{errorCarga}</Alert.Description>
    </Alert.Root>
  {/if}

  {#if cargando}
    <div class="flex items-center justify-center gap-2 py-20 text-sm text-muted-foreground">
      <Loader2 class="size-4 animate-spin" /> Cargando estudiante…
    </div>
  {:else}
    <form onsubmit={handleSubmit} class="flex flex-col lg:flex-row gap-6 items-start w-full">
      <div class="flex-1 w-full flex flex-col gap-5 lg:w-2/3">

        {#if errorValidacion}
          <Alert.Root variant="destructive">
            <AlertTriangle class="size-4" />
            <Alert.Title>Revisa los datos</Alert.Title>
            <Alert.Description>{errorValidacion}</Alert.Description>
          </Alert.Root>
        {/if}

        <!-- INFO BANNER -->
        <Alert.Root class="border-blue-200 bg-blue-50/60 dark:border-blue-900 dark:bg-blue-950/40">
          <Info class="size-4 text-blue-600 dark:text-blue-400" />
          <Alert.Title class="text-blue-800 dark:text-blue-300">Editando datos del estudiante</Alert.Title>
          <Alert.Description class="text-blue-700 dark:text-blue-400/90 text-xs">
            El <strong>grado</strong>, <strong>grupo</strong> y <strong>tecnología</strong> afectan
            la generación de su expediente. Los cambios se aplican inmediatamente.
          </Alert.Description>
        </Alert.Root>

        <!-- WARNINGS -->
        {#if esEgreso}
          <Alert.Root class="border-amber-200 bg-amber-50/60 dark:border-amber-900 dark:bg-amber-950/40">
            <AlertTriangle class="size-4 text-amber-600 dark:text-amber-400" />
            <Alert.Title class="text-amber-800 dark:text-amber-300">El estudiante egresará</Alert.Title>
            <Alert.Description class="text-amber-700 dark:text-amber-400/90 text-xs">
              Al marcarlo como <strong>Egresado</strong>, ya no aparecerá en las listas activas.
              Su expediente histórico se mantiene intacto.
            </Alert.Description>
          </Alert.Root>
        {/if}

        {#if esBaja}
          <Alert.Root class="border-red-200 bg-red-50/60 dark:border-red-900 dark:bg-red-950/40">
            <AlertTriangle class="size-4 text-red-600 dark:text-red-400" />
            <Alert.Title class="text-red-800 dark:text-red-300">Estás dando de baja al estudiante</Alert.Title>
            <Alert.Description class="text-red-700 dark:text-red-400/90 text-xs">
              La <strong>Baja Administrativa</strong> es un estado definitivo. Si fue un error,
              contacta al administrador para revertirlo.
            </Alert.Description>
          </Alert.Root>
        {/if}

        <!-- ============================================================
             CARD: DATOS DEL ESTUDIANTE
             ============================================================ -->
        <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
            <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
              <UserCircle class="size-4 text-primary" />
            </div>
            <div class="flex-1">
              <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100">Datos del estudiante</h3>
              <p class="text-[11px] text-slate-500 dark:text-slate-400">
                CURP y nombre completo
              </p>
            </div>
            {#if hayCambios}
              <span class="text-[10px] font-semibold uppercase tracking-wider
                           px-2.5 py-1 rounded-full bg-amber-100 text-amber-700
                           dark:bg-amber-950 dark:text-amber-400
                           flex items-center gap-1.5">
                <span class="size-1.5 rounded-full bg-amber-500 animate-pulse"></span>
                Sin guardar
              </span>
            {/if}
          </div>

          <div class="p-6 flex flex-col gap-6">

            <!-- Sección: Identidad -->
            <div class="flex flex-col gap-3">
              <div class="flex items-center gap-2">
                <Fingerprint class="size-3.5 text-slate-400" />
                <span class="text-[10px] font-bold uppercase tracking-widest text-slate-400 dark:text-slate-500">
                  Identidad
                </span>
                <div class="flex-1 border-b border-slate-100 dark:border-slate-800"></div>
              </div>

              <div class="grid gap-1.5">
                <Label class="text-xs font-medium text-slate-600 dark:text-slate-400 flex items-center gap-1.5">
                  <IdCard class="size-3" /> CURP
                  <span class="text-[10px] text-slate-400 font-normal">(no editable)</span>
                </Label>
                <Input
                  value={curp}
                  disabled
                  class="bg-slate-50 dark:bg-slate-800 border-slate-200 dark:border-slate-800 font-mono text-xs"
                />
              </div>
            </div>

            <!-- Sección: Nombre -->
            <div class="flex flex-col gap-3">
              <div class="flex items-center gap-2">
                <UserCircle class="size-3.5 text-slate-400" />
                <span class="text-[10px] font-bold uppercase tracking-widest text-slate-400 dark:text-slate-500">
                  Nombre completo
                </span>
                <div class="flex-1 border-b border-slate-100 dark:border-slate-800"></div>
              </div>

              <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
                <div class="grid gap-1.5">
                  <Label for="nombres" class="text-xs font-medium text-slate-600 dark:text-slate-400">
                    Nombres <span class="text-rose-500">*</span>
                  </Label>
                  <Input
                    id="nombres"
                    bind:value={nombres}
                    required
                    class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 focus-visible:border-primary"
                  />
                  {#if erroresCampo.Nombres}
                    <p class="text-xs text-destructive">{erroresCampo.Nombres[0]}</p>
                  {/if}
                </div>
                <div class="grid gap-1.5">
                  <Label for="paterno" class="text-xs font-medium text-slate-600 dark:text-slate-400">
                    Apellido Paterno <span class="text-rose-500">*</span>
                  </Label>
                  <Input
                    id="paterno"
                    bind:value={apellidoPaterno}
                    required
                    class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 focus-visible:border-primary"
                  />
                  {#if erroresCampo.ApellidoPaterno}
                    <p class="text-xs text-destructive">{erroresCampo.ApellidoPaterno[0]}</p>
                  {/if}
                </div>
                <div class="grid gap-1.5">
                  <Label for="materno" class="text-xs font-medium text-slate-600 dark:text-slate-400">
                    Apellido Materno
                  </Label>
                  <Input
                    id="materno"
                    bind:value={apellidoMaterno}
                    class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 focus-visible:border-primary"
                  />
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- ============================================================
             CARD: DATOS INSTITUCIONALES
             ============================================================ -->
        <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
            <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
              <GraduationCap class="size-4 text-primary" />
            </div>
            <div class="flex-1">
              <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100">Datos institucionales</h3>
              <p class="text-[11px] text-slate-500 dark:text-slate-400">
                Asignación académica y estado del alumno
              </p>
            </div>
          </div>

          <div class="p-6 flex flex-col gap-6">

            <!-- Sección: Asignación -->
            <div class="flex flex-col gap-3">
              <div class="flex items-center gap-2">
                <BookOpen class="size-3.5 text-slate-400" />
                <span class="text-[10px] font-bold uppercase tracking-widest text-slate-400 dark:text-slate-500">
                  Asignación académica
                </span>
                <div class="flex-1 border-b border-slate-100 dark:border-slate-800"></div>
              </div>

              <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
                <div class="grid gap-1.5">
                  <Label class="text-xs font-medium text-slate-600 dark:text-slate-400">Grado</Label>
                  <Select.Root type="single" bind:value={grado}>
                    <Select.Trigger class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 w-full">
                      {grado ? `${grado}° Año` : 'Seleccione'}
                    </Select.Trigger>
                    <Select.Content>
                      <Select.Item value="1">1° Año</Select.Item>
                      <Select.Item value="2">2° Año</Select.Item>
                      <Select.Item value="3">3° Año</Select.Item>
                    </Select.Content>
                  </Select.Root>
                </div>

                <div class="grid gap-1.5">
                  <Label class="text-xs font-medium text-slate-600 dark:text-slate-400">Grupo</Label>
                  <Select.Root type="single" bind:value={grupo}>
                    <Select.Trigger class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 w-full">
                      {grupo || 'Seleccione'}
                    </Select.Trigger>
                    <Select.Content>
                      {#each 'ABCDEF'.split('') as g}
                        <Select.Item value={g}>Grupo {g}</Select.Item>
                      {/each}
                    </Select.Content>
                  </Select.Root>
                </div>

                <div class="grid gap-1.5">
                  <Label class="text-xs font-medium text-slate-600 dark:text-slate-400">Tecnología</Label>
                  <Select.Root type="single" bind:value={tecnologia}>
                    <Select.Trigger class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 w-full">
                      {tecnologia || 'Seleccione'}
                    </Select.Trigger>
                    <Select.Content>
                      <Select.Item value="Informática">Informática</Select.Item>
                      <Select.Item value="Industria del Vestido">Industria del Vestido</Select.Item>
                      <Select.Item value="Electrónica">Electrónica</Select.Item>
                      <Select.Item value="Carpintería">Carpintería</Select.Item>
                      <Select.Item value="Soldadura">Soldadura</Select.Item>
                      <Select.Item value="Ofimática">Ofimática</Select.Item>
                    </Select.Content>
                  </Select.Root>
                </div>
              </div>

              {#if cambioGradoGrupo || cambioTecnologia}
                <div class="rounded-lg border border-amber-200 dark:border-amber-900 bg-amber-50/60 dark:bg-amber-950/40 px-4 py-3 text-xs flex items-start gap-2.5">
                  <AlertCircle class="size-4 text-amber-600 dark:text-amber-400 shrink-0 mt-0.5" />
                  <div class="text-amber-700 dark:text-amber-400/90 leading-relaxed">
                    Vas a modificar datos institucionales. Los filtros y listados por grado/grupo
                    se actualizarán automáticamente.
                  </div>
                </div>
              {/if}
            </div>

            <!-- Sección: Estado -->
            <div class="flex flex-col gap-3">
              <div class="flex items-center gap-2">
                <AlertCircle class="size-3.5 text-slate-400" />
                <span class="text-[10px] font-bold uppercase tracking-widest text-slate-400 dark:text-slate-500">
                  Estado del estudiante
                </span>
                <div class="flex-1 border-b border-slate-100 dark:border-slate-800"></div>
              </div>

              <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
                <div class="grid gap-1.5">
                  <Label class="text-xs font-medium text-slate-600 dark:text-slate-400">Estado actual</Label>
                  <Select.Root type="single" bind:value={estado}>
                    <Select.Trigger class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 w-full">
                      {etiquetasEstado[estado] ?? estado}
                    </Select.Trigger>
                    <Select.Content>
                      <Select.Item value="ACTIVO">Activo</Select.Item>
                      <Select.Item value="EGRESADO">Egresado</Select.Item>
                      <Select.Item value="BAJA_ADMINISTRATIVA">Baja Administrativa</Select.Item>
                    </Select.Content>
                  </Select.Root>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- ACCIONES -->
        <div class="flex flex-wrap justify-end gap-3 pt-2">
          <Button
            type="button"
            variant="outline"
            class="border-slate-200 dark:border-slate-800 hover:bg-slate-50 dark:hover:bg-slate-800 px-6"
            href="/estudiantes"
          >
            Regresar
          </Button>

          <Button
            type="button"
            variant="outline"
            disabled={!hayCambios}
            onclick={descartarCambios}
            class="border-slate-200 dark:border-slate-800 hover:bg-slate-50 dark:hover:bg-slate-800 px-6"
          >
            Descartar cambios
          </Button>

          <Dialog.Root bind:open={dialogConfirm}>
            <Button
              type="submit"
              disabled={enviando || !hayCambios}
              class="gap-2 bg-primary hover:bg-primary/90 text-white shadow-sm px-6"
            >
              {#if enviando}
                <Loader2 class="size-4 animate-spin" /> Actualizando…
              {:else}
                <Save class="size-4" /> Guardar cambios
              {/if}
            </Button>

            <Dialog.Content class="sm:max-w-115">
              <form onsubmit={confirmarActualizacion}>
                <Dialog.Header>
                  <div class="flex items-center justify-center size-12 rounded-full bg-primary/10 text-primary mx-auto mb-2">
                    <UserCog class="size-6" />
                  </div>
                  <Dialog.Title class="font-bold text-center">¿Confirmar actualización?</Dialog.Title>
                  <Dialog.Description class="text-center">
                    Vas a actualizar la información de <strong>{nombreCompleto}</strong>.
                  </Dialog.Description>
                </Dialog.Header>

                <div class="rounded-lg border border-slate-200 dark:border-slate-800 bg-slate-50/60 dark:bg-slate-800/50 px-4 py-3 text-xs space-y-2 mb-4">
                  {#if cambioGradoGrupo}
                    <div class="flex items-center justify-between gap-3">
                      <span class="text-slate-500 dark:text-slate-400">Grupo:</span>
                      <span class="flex items-center gap-2">
                        <span class="line-through text-slate-400">{original.grado}° {original.grupo}</span>
                        <span class="text-slate-400">→</span>
                        <span class="font-semibold text-primary">{grado}° {grupo}</span>
                      </span>
                    </div>
                  {/if}
                  {#if cambioTecnologia}
                    <div class="flex items-center justify-between gap-3">
                      <span class="text-slate-500 dark:text-slate-400">Tecnología:</span>
                      <span class="flex items-center gap-2">
                        <span class="line-through text-slate-400">{original.tecnologia}</span>
                        <span class="text-slate-400">→</span>
                        <span class="font-semibold text-primary">{tecnologia}</span>
                      </span>
                    </div>
                  {/if}
                  {#if cambioEstado}
                    <div class="flex items-center justify-between gap-3">
                      <span class="text-slate-500 dark:text-slate-400">Estado:</span>
                      <span class="flex items-center gap-2">
                        <span class="line-through text-slate-400">{etiquetasEstado[original.estado]}</span>
                        <span class="text-slate-400">→</span>
                        <span class="font-semibold text-primary">{etiquetasEstado[estado]}</span>
                      </span>
                    </div>
                  {/if}
                  {#if !cambioGradoGrupo && !cambioTecnologia && !cambioEstado}
                    <span class="text-slate-500 dark:text-slate-400">Solo se actualizan datos personales.</span>
                  {/if}
                </div>

                <Dialog.Footer>
                  <Dialog.Close type="button" class={buttonVariants({ variant: 'outline' })}>
                    Cancelar
                  </Dialog.Close>
                  <Button type="submit" disabled={enviando} class="gap-2">
                    {#if enviando}
                      <Loader2 class="size-4 animate-spin" /> Guardando…
                    {:else}
                      <Save class="size-4" /> Sí, actualizar
                    {/if}
                  </Button>
                </Dialog.Footer>
              </form>
            </Dialog.Content>
          </Dialog.Root>
        </div>
      </div>

      <!-- ============================================================
           CARD LATERAL: RESUMEN
           ============================================================ -->
      <div class="w-full lg:w-1/3 rounded-2xl border border-slate-200 dark:border-slate-800
                  bg-white dark:bg-slate-900 shadow-sm mt-4 lg:mt-0 lg:sticky lg:top-4 self-start overflow-hidden">

        <div class="px-5 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30 flex items-center gap-2.5">
          <div class="flex items-center justify-center size-7 rounded-lg bg-primary/10">
            <UserCircle class="size-3.5 text-primary" />
          </div>
          <h3 class="text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider">
            Resumen
          </h3>
        </div>

        <div class="p-5 flex flex-col gap-4">
          <!-- Avatar -->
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
              <p class="text-[10px] font-mono text-muted-foreground truncate">{curp}</p>
            </div>
          </div>

          <!-- Datos -->
          <div class="flex flex-col gap-2.5 text-sm pt-3 border-t border-slate-100 dark:border-slate-800">
            <span class="text-[10px] font-semibold tracking-wider uppercase text-primary/70">
              Académico
            </span>

            <div class="flex justify-between items-center">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <GraduationCap class="size-3" /> Grado
              </span>
              <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                {grado ? `${grado}° Año` : '—'}
                {#if grado !== original.grado}
                  <span class="text-[10px] text-amber-600 dark:text-amber-400 ml-1">(cambió)</span>
                {/if}
              </span>
            </div>

            <div class="flex justify-between items-center">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <UserCircle class="size-3" /> Grupo
              </span>
              <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                {grupo || '—'}
                {#if grupo !== original.grupo}
                  <span class="text-[10px] text-amber-600 dark:text-amber-400 ml-1">(cambió)</span>
                {/if}
              </span>
            </div>

            <div class="flex justify-between items-center">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <BookOpen class="size-3" /> Tecnología
              </span>
              <span class="text-[11px] font-medium text-slate-700 dark:text-slate-200 truncate max-w-35 text-right">
                {tecnologia || '—'}
                {#if cambioTecnologia}
                  <span class="text-[10px] text-amber-600 dark:text-amber-400 ml-1">(cambió)</span>
                {/if}
              </span>
            </div>

            <div class="flex justify-between items-center pt-1.5 border-t border-slate-100 dark:border-slate-800">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <AlertCircle class="size-3" /> Estado
              </span>
              <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                {etiquetasEstado[estado]}
                {#if cambioEstado}
                  <span class="text-[10px] text-amber-600 dark:text-amber-400 ml-1">(cambió)</span>
                {/if}
              </span>
            </div>
          </div>

          <!-- Estado de cambios -->
          <div class="pt-3 border-t border-slate-100 dark:border-slate-800">
            <div class="flex items-center justify-between mb-2">
              <span class="text-[10px] font-semibold uppercase tracking-wider text-slate-400 dark:text-slate-500">
                Estado
              </span>
              {#if hayCambios}
                <span class="text-[10px] font-bold text-amber-600 dark:text-amber-400 flex items-center gap-1">
                  <span class="size-1.5 rounded-full bg-amber-500 animate-pulse"></span>
                  Sin guardar
                </span>
              {:else}
                <span class="text-[10px] font-bold text-emerald-600 dark:text-emerald-400 flex items-center gap-1">
                  <CheckCircle2 class="size-3" />
                  Al día
                </span>
              {/if}
            </div>
            <p class="text-[10px] text-slate-400 leading-relaxed">
              {#if hayCambios}
                Hay cambios pendientes. Presiona <strong>Guardar cambios</strong> para aplicarlos.
              {:else}
                Todos los datos están sincronizados con el servidor.
              {/if}
            </p>
          </div>
        </div>
      </div>
    </form>
  {/if}
</div>

<!-- DIALOG ÉXITO -->
<Dialog.Root bind:open={dialogSuccess}>
  <Dialog.Content class="sm:max-w-106.25" showCloseButton={false}>
    <div class="flex flex-col items-center text-center gap-4 py-2">
      <div class="rounded-full bg-emerald-100 dark:bg-emerald-950 p-3">
        <CheckCircle2 class="size-10 text-emerald-600 dark:text-emerald-400" />
      </div>
      <Dialog.Header class="items-center text-center">
        <Dialog.Title class="text-lg font-bold">Estudiante actualizado</Dialog.Title>
        <Dialog.Description class="text-sm text-muted-foreground">
          Los datos de <strong>{nombreCompleto}</strong> se guardaron correctamente.
          {#if cambioEstado}
            <br />El nuevo estado es <strong>{etiquetasEstado[estado]}</strong>.
          {/if}
        </Dialog.Description>
      </Dialog.Header>
      <Dialog.Footer class="w-full flex-col-reverse sm:flex-row sm:justify-center gap-2">
        <Button variant="outline" onclick={() => goto('/estudiantes')} class="w-full sm:w-auto px-6">
          Ver listado
        </Button>
        <Button
          onclick={() => goto('/estudiantes/informacion/' + curp)}
          class="w-full sm:w-auto px-6 gap-2 bg-primary hover:bg-primary/90 text-white"
        >
          Ver información
        </Button>
      </Dialog.Footer>
    </div>
  </Dialog.Content>
</Dialog.Root>

<!-- DIALOG ERROR -->
<Dialog.Root bind:open={dialogError}>
  <Dialog.Content class="sm:max-w-106.25" showCloseButton={false}>
    <div class="flex flex-col items-center text-center gap-4 py-2">
      <div class="rounded-full bg-destructive/10 p-3">
        <XCircle class="size-10 text-destructive" />
      </div>
      <Dialog.Header class="items-center text-center">
        <Dialog.Title class="text-lg font-bold">No se pudo actualizar</Dialog.Title>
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