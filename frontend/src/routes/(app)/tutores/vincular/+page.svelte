<script lang="ts">
  import { onMount } from 'svelte';
  import { goto } from '$app/navigation';
  import { Button, buttonVariants } from '$lib/components/ui/button/index.js';
  import { Input } from '$lib/components/ui/input/index.js';
  import { Label } from '$lib/components/ui/label/index.js';
  import * as Select from '$lib/components/ui/select/index.js';
  import * as Dialog from '$lib/components/ui/dialog/index.js';
  import * as Alert from '$lib/components/ui/alert/index.js';
  import StudentSearchModal from '$lib/components/tutores/StudentSearchModal.svelte';
  import {
    Loader2, X, CheckCircle2, XCircle, AlertTriangle, Info,
    UserPlus, Users, GraduationCap, UserCircle, Fingerprint, IdCard,
    Phone, Mail, HeartHandshake, BookOpen,
  } from '@lucide/svelte/icons';
  import { tutoresApi, estudiantesApi } from '../../../../lib/api/endpoints.ts';
  import { ApiError } from '../../../../lib/api/errors.ts';
  import type { Estudiante, Parentesco } from '../../../../lib/types/api.ts';

  // ============================================================
  // Formulario
  // ============================================================
  let curp = $state('');
  let nombres = $state('');
  let apellidoPaterno = $state('');
  let apellidoMaterno = $state('');
  let telefono = $state('');
  let email = $state('');
  let parentescoId = $state('1');

  // ============================================================
  // Estado
  // ============================================================
  let parentescos = $state<Parentesco[]>([]);
  let selectedStudents = $state<Estudiante[]>([]);
  let modalAbierto = $state(false);
  let cargandoParentescos = $state(true);
  let enviando = $state(false);

  // ============================================================
  // Errores y dialogs
  // ============================================================
  let errorValidacion = $state('');
  let erroresCampo = $state<Record<string, string[]>>({});
  let dialogConfirm = $state(false);
  let dialogSuccess = $state(false);
  let dialogError = $state(false);
  let mensajeError = $state('');
  let datosPendientes = $state<any>(null);

  // ============================================================
  // Derivados
  // ============================================================
  const nombreCompleto = $derived(
    `${nombres} ${apellidoPaterno} ${apellidoMaterno ?? ''}`.trim() || 'Sin nombre'
  );

  const iniciales = $derived(
    `${nombres[0] ?? ''}${apellidoPaterno[0] ?? ''}`.toUpperCase() || '?'
  );

  const parentescoLabel = $derived(
    parentescos.find((p) => String(p.id) === parentescoId)?.tipo ?? ''
  );

  const emailValido = $derived(!email || /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email));
  const telValido = $derived(/^\d{10}$/.test(telefono));

  const pasosCompletados = $derived.by(() => {
    let count = 0;
    if (curp.length === 18) count++;
    if (nombres.trim() && apellidoPaterno.trim()) count++;
    if (telValido && emailValido) count++;
    if (selectedStudents.length > 0) count++;
    return count;
  });

  // Agrupar estudiantes seleccionados por grado-grupo
  const estudiantesAgrupados = $derived.by(() => {
    const map = new Map<string, Estudiante[]>();
    for (const e of selectedStudents) {
      const key = `${e.grado}° ${e.grupo}`;
      if (!map.has(key)) map.set(key, []);
      map.get(key)!.push(e);
    }
    return Array.from(map.entries()).sort();
  });

  // ============================================================
  // Carga inicial
  // ============================================================
  onMount(async () => {
    try {
      const res = await tutoresApi.parentescos();
      parentescos = res.data;
      if (parentescos.length > 0) parentescoId = String(parentescos[0].id);
    } finally {
      cargandoParentescos = false;
    }
  });

  // ============================================================
  // Handlers
  // ============================================================
  function onStudentToggle(s: Estudiante) {
    const exists = selectedStudents.some((x) => x.curp === s.curp);
    if (exists) selectedStudents = selectedStudents.filter((x) => x.curp !== s.curp);
    else selectedStudents = [...selectedStudents, s];
  }

  function removerEstudiante(c: string) {
    selectedStudents = selectedStudents.filter((s) => s.curp !== c);
  }

  function handleSubmit(e: SubmitEvent) {
    e.preventDefault();
    errorValidacion = '';
    erroresCampo = {};

    const curpRegex = /^[A-Z]{4}\d{6}[A-Z]{6}[\dA-Z]{2}$/;
    if (!curpRegex.test(curp.toUpperCase())) {
      return (errorValidacion = 'CURP inválida. Ej: MARA850101HDFRRL01');
    }
    if (!nombres.trim()) return (errorValidacion = 'Los nombres son obligatorios');
    if (!apellidoPaterno.trim()) return (errorValidacion = 'El apellido paterno es obligatorio');
    if (!telValido) return (errorValidacion = 'El teléfono debe tener 10 dígitos');
    if (!emailValido) return (errorValidacion = 'Correo inválido');
    if (selectedStudents.length === 0) {
      return (errorValidacion = 'Vincula al menos un estudiante');
    }

    datosPendientes = {
      curp: curp.toUpperCase().trim(),
      nombres,
      apellidoPaterno,
      apellidoMaterno: apellidoMaterno || undefined,
      telefono,
      email: email || undefined,
      parentescoId: parseInt(parentescoId, 10),
      estudiantes: selectedStudents.map((s) => s.curp),
    };

    dialogConfirm = true;
  }

  async function confirmarRegistro(e: SubmitEvent) {
    e.preventDefault();
    if (!datosPendientes || enviando) return;

    enviando = true;
    errorValidacion = '';
    mensajeError = '';

    try {
      await tutoresApi.crear(datosPendientes);
      dialogConfirm = false;
      dialogSuccess = true;
      setTimeout(() => goto('/tutores'), 2500);
    } catch (err) {
      dialogConfirm = false;
      if (err instanceof ApiError) {
        mensajeError = err.message;
        if (err.errors) {
          erroresCampo = err.errors;
          errorValidacion = Object.values(err.errors).flat().join(' · ');
        }
      } else {
        mensajeError = 'Error inesperado al registrar tutor';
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
</script>

<div class="w-full max-w-7xl mx-auto p-2 flex flex-col gap-5">

  <!-- HEADER -->
  <div class="flex items-center gap-3">
    <div class="flex items-center justify-center size-9 rounded-xl bg-primary/10">
      <UserPlus class="size-5 text-primary" />
    </div>
    <div>
      <h2 class="text-xl font-bold text-primary">Registrar Tutor</h2>
      <p class="text-xs text-slate-500 dark:text-slate-400">
        Da de alta a un tutor y vincúlalo con sus estudiantes
      </p>
    </div>
  </div>

  <!-- ERROR VALIDACIÓN -->
  {#if errorValidacion}
    <Alert.Root variant="destructive">
      <AlertTriangle class="size-4" />
      <Alert.Title>Revisa los datos</Alert.Title>
      <Alert.Description>{errorValidacion}</Alert.Description>
    </Alert.Root>
  {/if}

  <form onsubmit={handleSubmit} class="flex flex-col lg:flex-row gap-6 items-start w-full">
    <div class="flex-1 w-full flex flex-col gap-5 lg:w-2/3">

      <!-- INFO BANNER -->
      <Alert.Root class="border-blue-200 bg-blue-50/60 dark:border-blue-900 dark:bg-blue-950/40">
        <Info class="size-4 text-blue-600 dark:text-blue-400" />
        <Alert.Title class="text-blue-800 dark:text-blue-300">Vinculando tutor y estudiantes</Alert.Title>
        <Alert.Description class="text-blue-700 dark:text-blue-400/90 text-xs">
          Un tutor puede tener varios estudiantes a cargo. Completa sus datos y luego
          busca y selecciona los estudiantes asociados.
        </Alert.Description>
      </Alert.Root>

      <!-- ============================================================
           CARD: DATOS DEL TUTOR
           ============================================================ -->
      <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

        <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
          <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
            <UserCircle class="size-4 text-primary" />
          </div>
          <div class="flex-1">
            <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100">Datos del tutor</h3>
            <p class="text-[11px] text-slate-500 dark:text-slate-400">
              Información personal e identidad oficial
            </p>
          </div>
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

            <div class="grid gap-1.5">
              <Label for="curp" class="text-xs font-medium text-slate-600 dark:text-slate-400 flex items-center gap-1.5">
                <IdCard class="size-3" /> CURP <span class="text-rose-500">*</span>
              </Label>
              <Input id="curp" bind:value={curp} placeholder="Ej: MARA850101HDFRRL01"
                maxlength={18} required disabled={enviando}
                class="w-full bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 font-mono uppercase focus-visible:border-primary" />
              {#if erroresCampo.Curp}
                <p class="text-xs text-destructive">{erroresCampo.Curp[0]}</p>
              {/if}
              <p class="text-[10px] text-slate-400">{curp.length}/18 caracteres</p>
            </div>
          </div>

          <!-- Nombre -->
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
                <Input id="nombres" bind:value={nombres} required disabled={enviando}
                  class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 focus-visible:border-primary" />
              </div>
              <div class="grid gap-1.5">
                <Label for="paterno" class="text-xs font-medium text-slate-600 dark:text-slate-400">
                  Apellido Paterno <span class="text-rose-500">*</span>
                </Label>
                <Input id="paterno" bind:value={apellidoPaterno} required disabled={enviando}
                  class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 focus-visible:border-primary" />
              </div>
              <div class="grid gap-1.5">
                <Label for="materno" class="text-xs font-medium text-slate-600 dark:text-slate-400">
                  Apellido Materno
                </Label>
                <Input id="materno" bind:value={apellidoMaterno} disabled={enviando}
                  class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 focus-visible:border-primary" />
              </div>
            </div>
          </div>

          <!-- Contacto -->
          <div class="flex flex-col gap-3">
            <div class="flex items-center gap-2">
              <Phone class="size-3.5 text-slate-400" />
              <span class="text-[10px] font-bold uppercase tracking-widest text-slate-400 dark:text-slate-500">
                Contacto y parentesco
              </span>
              <div class="flex-1 border-b border-slate-100 dark:border-slate-800"></div>
            </div>

            <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div class="grid gap-1.5">
                <Label for="telefono" class="text-xs font-medium text-slate-600 dark:text-slate-400 flex items-center gap-1.5">
                  <Phone class="size-3" /> Teléfono <span class="text-rose-500">*</span>
                </Label>
                <Input id="telefono" bind:value={telefono} maxlength={10} type="tel" required disabled={enviando}
                  class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 focus-visible:border-primary" />
                {#if erroresCampo.Telefono}
                  <p class="text-xs text-destructive">{erroresCampo.Telefono[0]}</p>
                {/if}
              </div>
              <div class="grid gap-1.5">
                <Label for="email" class="text-xs font-medium text-slate-600 dark:text-slate-400 flex items-center gap-1.5">
                  <Mail class="size-3" /> Correo electrónico
                </Label>
                <Input id="email" bind:value={email} type="email" placeholder="ejemplo@dominio.com" disabled={enviando}
                  class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 focus-visible:border-primary" />
              </div>
            </div>

            <div class="grid gap-1.5">
              <Label class="text-xs font-medium text-slate-600 dark:text-slate-400 flex items-center gap-1.5">
                <HeartHandshake class="size-3" /> Parentesco <span class="text-rose-500">*</span>
              </Label>
              {#if cargandoParentescos}
                <div class="flex items-center gap-2 py-2 text-sm text-muted-foreground">
                  <Loader2 class="size-4 animate-spin" /> Cargando…
                </div>
              {:else}
                <Select.Root type="single" bind:value={parentescoId}>
                  <Select.Trigger class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 w-full">
                    {parentescoLabel || 'Selecciona un parentesco'}
                  </Select.Trigger>
                  <Select.Content>
                    {#each parentescos as p}
                      <Select.Item value={String(p.id)}>{p.tipo}</Select.Item>
                    {/each}
                  </Select.Content>
                </Select.Root>
              {/if}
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
            <GraduationCap class="size-4 text-primary" />
          </div>
          <div class="flex-1">
            <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100 flex items-center gap-2">
              Estudiantes a cargo
              {#if selectedStudents.length > 0}
                <span class="inline-flex items-center gap-1 px-2 py-0.5 rounded-full
                             bg-primary/10 text-primary text-[10px] font-bold">
                  <Users class="size-2.5" /> {selectedStudents.length}
                </span>
              {/if}
            </h3>
            <p class="text-[11px] text-slate-500 dark:text-slate-400">
              Busca y vincula los estudiantes asociados al tutor
            </p>
          </div>
          <Button type="button" onclick={() => (modalAbierto = true)} class="gap-2 shrink-0">
            <UserPlus class="size-4" />
            {selectedStudents.length === 0 ? 'Vincular' : 'Agregar o quitar'}
          </Button>
        </div>

        <div class="p-6">
          {#if selectedStudents.length === 0}
            <Alert.Root class="border-amber-200 bg-amber-50/60 dark:border-amber-900 dark:bg-amber-950/40">
              <AlertTriangle class="size-4 text-amber-600 dark:text-amber-400" />
              <Alert.Title class="text-amber-800 dark:text-amber-300">Sin estudiantes vinculados</Alert.Title>
              <Alert.Description class="text-amber-700 dark:text-amber-400/90 text-xs">
                Para registrar un tutor, necesitas vincularlo al menos a un estudiante.
                Presiona <strong>Vincular</strong> para buscar por grado y grupo.
              </Alert.Description>
            </Alert.Root>
          {:else}
            <div class="flex flex-col gap-3">
              {#each estudiantesAgrupados as [grupoLabel, estudiantes] (grupoLabel)}
                <div class="rounded-lg border border-slate-200 dark:border-slate-800 bg-slate-50/40 dark:bg-slate-800/30 p-3">
                  <div class="flex items-center gap-2 mb-2 pb-2 border-b border-slate-200 dark:border-slate-700">
                    <GraduationCap class="size-4 text-primary" />
                    <span class="text-xs font-semibold text-slate-700 dark:text-slate-200">{grupoLabel}</span>
                    <span class="text-[10px] text-slate-500 dark:text-slate-400">
                      {estudiantes.length} {estudiantes.length === 1 ? 'alumno' : 'alumnos'}
                    </span>
                  </div>

                  <ul class="flex flex-col gap-1">
                    {#each estudiantes as s (s.curp)}
                      <li class="flex items-center justify-between gap-3 rounded-md bg-white dark:bg-slate-900 px-3 py-2
                                 hover:bg-primary/5 transition-colors">
                        <div class="flex items-center gap-3 min-w-0">
                          <div class="flex items-center justify-center size-8 shrink-0 rounded-full
                                      bg-linear-to-br from-primary/20 to-secondary/20
                                      text-primary text-xs font-bold ring-1 ring-primary/15">
                            {s.nombres[0]}{s.apellidoPaterno[0]}
                          </div>
                          <div class="flex flex-col min-w-0">
                            <span class="text-sm font-medium text-slate-800 dark:text-slate-100 truncate">
                              {s.nombres} {s.apellidoPaterno} {s.apellidoMaterno ?? ''}
                            </span>
                            <span class="text-[10px] font-mono text-muted-foreground">{s.curp}</span>
                          </div>
                        </div>
                        <button type="button" onclick={() => removerEstudiante(s.curp)}
                                class="rounded-full p-1.5 hover:bg-destructive/10 text-destructive shrink-0"
                                aria-label="Remover">
                          <X class="size-4" />
                        </button>
                      </li>
                    {/each}
                  </ul>
                </div>
              {/each}
            </div>
          {/if}
        </div>
      </div>

      <!-- ACCIONES -->
      <div class="flex justify-end gap-3 pt-2">
        <Button type="button" variant="outline"
          class="border-slate-200 dark:border-slate-800 hover:bg-slate-50 dark:hover:bg-slate-800 px-6"
          href="/tutores/consultar">
          Regresar
        </Button>

        <Dialog.Root bind:open={dialogConfirm}>
          <Button type="submit" disabled={enviando}
            class="gap-2 bg-primary hover:bg-primary/90 text-white shadow-sm px-6">
            {#if enviando}
              <Loader2 class="size-4 animate-spin" /> Registrando…
            {:else}
              <UserPlus class="size-4" /> Registrar tutor
            {/if}
          </Button>

          <Dialog.Content class="sm:max-w-120">
            <form onsubmit={confirmarRegistro}>
              <Dialog.Header>
                <div class="flex items-center justify-center size-12 rounded-full bg-primary/10 text-primary mx-auto mb-2">
                  <UserPlus class="size-6" />
                </div>
                <Dialog.Title class="font-bold text-center">¿Confirmar registro?</Dialog.Title>
                <Dialog.Description class="text-center">
                  Vas a registrar a <strong>{nombreCompleto}</strong> y vincularlo a
                  <strong>{selectedStudents.length}</strong>
                  {selectedStudents.length === 1 ? 'estudiante' : 'estudiantes'}.
                </Dialog.Description>
              </Dialog.Header>

              <div class="rounded-lg border border-slate-200 dark:border-slate-800 bg-slate-50/60 dark:bg-slate-800/50 px-4 py-3 text-xs space-y-2 mb-4">
                <div class="flex items-center justify-between gap-3">
                  <span class="text-slate-500 dark:text-slate-400">CURP:</span>
                  <span class="font-mono text-slate-700 dark:text-slate-200">{curp.toUpperCase()}</span>
                </div>
                <div class="flex items-center justify-between gap-3">
                  <span class="text-slate-500 dark:text-slate-400">Nombre:</span>
                  <span class="font-medium text-slate-700 dark:text-slate-200 text-right">{nombreCompleto}</span>
                </div>
                <div class="flex items-center justify-between gap-3">
                  <span class="text-slate-500 dark:text-slate-400">Teléfono:</span>
                  <span class="text-slate-700 dark:text-slate-200">{telefono}</span>
                </div>
                <div class="flex items-center justify-between gap-3">
                  <span class="text-slate-500 dark:text-slate-400">Parentesco:</span>
                  <span class="font-semibold text-primary">{parentescoLabel}</span>
                </div>
                <div class="flex items-center justify-between gap-3 pt-1.5 border-t border-slate-200 dark:border-slate-700">
                  <span class="text-slate-500 dark:text-slate-400">Estudiantes:</span>
                  <span class="font-semibold text-primary">{selectedStudents.length} vinculados</span>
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
                    <CheckCircle2 class="size-4" /> Sí, registrar
                  {/if}
                </Button>
              </Dialog.Footer>
            </form>
          </Dialog.Content>
        </Dialog.Root>
      </div>
    </div>

    <!-- ============================================================
         CARD LATERAL: RESUMEN EN VIVO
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
        <!-- Avatar + nombre -->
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
              {curp || 'Sin CURP'}
            </p>
          </div>
        </div>

        {#if parentescoLabel}
          <span class="inline-block text-center text-[10px] font-semibold uppercase tracking-wider
                       text-primary/80 bg-primary/10 px-3 py-1 rounded-full">
            {parentescoLabel}
          </span>
        {/if}

        <!-- Datos -->
        <div class="flex flex-col gap-2.5 text-sm pt-3 border-t border-slate-100 dark:border-slate-800">
          <span class="text-[10px] font-semibold tracking-wider uppercase text-primary/70">
            Contacto
          </span>

          <div class="flex justify-between items-center">
            <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
              <Phone class="size-3" /> Teléfono
            </span>
            <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
              {telefono || '—'}
            </span>
          </div>

          <div class="flex justify-between items-center">
            <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
              <Mail class="size-3" /> Correo
            </span>
            <span class="text-[11px] font-medium text-slate-700 dark:text-slate-200 truncate max-w-35 text-right">
              {email || '—'}
            </span>
          </div>

          <div class="flex justify-between items-center pt-1.5 border-t border-slate-100 dark:border-slate-800">
            <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
              <Users class="size-3" /> Estudiantes
            </span>
            <span class="text-xs font-bold text-primary">
              {selectedStudents.length}
            </span>
          </div>
        </div>

        <!-- Lista de estudiantes -->
        {#if selectedStudents.length > 0}
          <div class="pt-3 border-t border-slate-100 dark:border-slate-800">
            <p class="text-[10px] font-semibold tracking-wider uppercase text-primary/70 mb-2.5">
              Vinculados
            </p>
            <div class="flex flex-col gap-1.5 max-h-55 overflow-y-auto pr-1">
              {#each selectedStudents.slice(0, 5) as s (s.curp)}
                <div class="flex items-center gap-2 text-xs">
                  <span class="size-1.5 rounded-full bg-primary shrink-0"></span>
                  <span class="truncate text-slate-700 dark:text-slate-200">
                    {s.nombres} {s.apellidoPaterno}
                  </span>
                </div>
              {/each}
              {#if selectedStudents.length > 5}
                <span class="text-[10px] text-muted-foreground ml-3.5">
                  +{selectedStudents.length - 5} más…
                </span>
              {/if}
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
              {pasosCompletados}/4
            </span>
          </div>
          <div class="flex gap-1">
            {#each [0, 1, 2, 3] as i}
              <div
                class="h-1.5 flex-1 rounded-full transition-colors duration-300
                       {i < pasosCompletados ? 'bg-primary' : 'bg-slate-200 dark:bg-slate-800'}"
              ></div>
            {/each}
          </div>
          <p class="text-[10px] text-slate-400 mt-2 leading-relaxed">
            {#if pasosCompletados === 4}
              Formulario completo. Listo para registrar.
            {:else}
              Completa los campos marcados con <span class="text-rose-500">*</span>.
            {/if}
          </p>
        </div>
      </div>
    </div>
  </form>
</div>

<StudentSearchModal
  bind:isOpen={modalAbierto}
  multiple
  selectedCurps={selectedStudents.map((s) => s.curp)}
  onSelect={onStudentToggle}
/>

<!-- DIALOG ÉXITO -->
<Dialog.Root bind:open={dialogSuccess}>
  <Dialog.Content class="sm:max-w-106.25" showCloseButton={false}>
    <div class="flex flex-col items-center text-center gap-4 py-2">
      <div class="rounded-full bg-emerald-100 dark:bg-emerald-950 p-3">
        <CheckCircle2 class="size-10 text-emerald-600 dark:text-emerald-400" />
      </div>
      <Dialog.Header class="items-center text-center">
        <Dialog.Title class="text-lg font-bold">Tutor registrado</Dialog.Title>
        <Dialog.Description class="text-sm text-muted-foreground">
          <strong>{nombreCompleto}</strong> fue registrado y vinculado a
          {selectedStudents.length} {selectedStudents.length === 1 ? 'estudiante' : 'estudiantes'}.
        </Dialog.Description>
      </Dialog.Header>
      <Dialog.Footer class="w-full flex-col-reverse sm:flex-row sm:justify-center gap-2">
        <Button variant="outline" onclick={() => goto('/tutores/consultar')} class="w-full sm:w-auto px-6">
          Ver listado
        </Button>
        <Button onclick={() => goto('/tutores/RegisterTutor')}
          class="w-full sm:w-auto px-6 gap-2 bg-primary hover:bg-primary/90 text-white">
          <UserPlus class="size-4" /> Registrar otro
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
        <Dialog.Title class="text-lg font-bold">No se pudo registrar</Dialog.Title>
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