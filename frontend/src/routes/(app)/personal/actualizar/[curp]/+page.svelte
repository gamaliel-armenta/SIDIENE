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
    ShieldCheck, FileText, BellRing, UserCircle, Fingerprint, IdCard,
    Phone, Mail, UserCog,
  } from '@lucide/svelte/icons';
  import { personalApi } from '../../../../../lib/api/endpoints.ts';
  import { ApiError } from '../../../../../lib/api/errors.ts';
  import { FUNCIONES_POR_ROL, ROL_LABELS } from '../../../../../lib/utils/personal.ts';
  import type { RolPersonal, EstadoPersonal } from '../../../../../lib/types/api.ts';

  const curp = $derived($page.params.curp);

  // ============================================================
  // Estado del formulario
  // ============================================================
  let nombres = $state('');
  let apellidoPaterno = $state('');
  let apellidoMaterno = $state('');
  let telefono = $state('');
  let correo = $state('');
  let rol = $state<RolPersonal>('DIRECTIVO');
  let estado = $state<EstadoPersonal>('ACTIVO');

  // ============================================================
  // Estado de carga y envío
  // ============================================================
  let cargando = $state(true);
  let enviando = $state(false);

  // ============================================================
  // Errores y dialogs
  // ============================================================
  let errorCarga = $state('');
  let errorValidacion = $state('');
  let erroresCampo = $state<Record<string, string[]>>({});
  let dialogConfirm = $state(false);
  let dialogSuccess = $state(false);
  let dialogError = $state(false);
  let mensajeError = $state('');

  let original = $state({
    nombres: '',
    apellidoPaterno: '',
    apellidoMaterno: '',
    telefono: '',
    correo: '',
    rol: 'DIRECTIVO' as RolPersonal,
    estado: 'ACTIVO' as EstadoPersonal,
  });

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

  const cambioRol = $derived(rol !== original.rol);
  const cambioEstado = $derived(estado !== original.estado);
  const cambioContacto = $derived(
    telefono !== original.telefono || correo !== original.correo
  );
  const cambioNombre = $derived(
    nombres !== original.nombres ||
    apellidoPaterno !== original.apellidoPaterno ||
    apellidoMaterno !== original.apellidoMaterno
  );

  const hayCambios = $derived(
    cambioRol || cambioEstado || cambioContacto || cambioNombre
  );

  const esDesactivacion = $derived(
    (estado === 'INACTIVO' || estado === 'JUBILADO') && original.estado === 'ACTIVO'
  );
  const esReactivacion = $derived(
    estado === 'ACTIVO' && original.estado !== 'ACTIVO'
  );

  const funciones = $derived(FUNCIONES_POR_ROL[rol]);

  const etiquetasEstado: Record<EstadoPersonal, string> = {
    ACTIVO: 'Activo',
    INACTIVO: 'Inactivo',
    JUBILADO: 'Jubilado',
  };

  // ============================================================
  // Carga inicial
  // ============================================================
  $effect(() => {
    if (!curp) return;
    cargando = true;
    errorCarga = '';

    personalApi.obtener(curp)
      .then((res) => {
        const p = res.data;
        nombres = p.nombres;
        apellidoPaterno = p.apellidoPaterno;
        apellidoMaterno = p.apellidoMaterno ?? '';
        telefono = p.telefono;
        correo = p.correo;
        rol = p.rol;
        estado = p.estado;

        original = {
          nombres: p.nombres,
          apellidoPaterno: p.apellidoPaterno,
          apellidoMaterno: p.apellidoMaterno ?? '',
          telefono: p.telefono,
          correo: p.correo,
          rol: p.rol,
          estado: p.estado,
        };
      })
      .catch((err) => {
        errorCarga = err instanceof ApiError ? err.message : 'Error al cargar';
      })
      .finally(() => (cargando = false));
  });

  // ============================================================
  // Submit
  // ============================================================
  function handleSubmit(e: SubmitEvent) {
    e.preventDefault();
    errorValidacion = '';
    erroresCampo = {};

    if (!nombres.trim()) return (errorValidacion = 'Los nombres son obligatorios');
    if (!apellidoPaterno.trim())
      return (errorValidacion = 'El apellido paterno es obligatorio');
    if (!/^\d{10}$/.test(telefono))
      return (errorValidacion = 'El teléfono debe tener 10 dígitos');
    if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(correo))
      return (errorValidacion = 'Correo inválido');

    datosPendientes = {
      nombres,
      apellidoPaterno,
      apellidoMaterno: apellidoMaterno || undefined,
      telefono,
      correo,
      rol,
      estado,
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
      await personalApi.actualizar(String(curp), datosPendientes);
      dialogConfirm = false;
      dialogSuccess = true;
      setTimeout(() => goto('/personal'), 2500);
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
</script>

<div class="w-full max-w-7xl mx-auto p-2 flex flex-col gap-5">

  <!-- HEADER -->
  <div class="flex items-center gap-3">
    <div class="flex items-center justify-center size-9 rounded-xl bg-primary/10">
      <UserCog class="size-5 text-primary" />
    </div>
    <div>
      <h2 class="text-xl font-bold text-primary">Actualizar Miembro del Personal</h2>
      <p class="text-xs text-slate-500 dark:text-slate-400">
        Edita la información, rol y estado del usuario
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

  {#if cargando}
    <div class="flex items-center justify-center gap-2 py-16 text-sm text-muted-foreground">
      <Loader2 class="size-4 animate-spin" /> Cargando información…
    </div>
  {:else}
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
          <Alert.Title class="text-blue-800 dark:text-blue-300">Editando datos del personal</Alert.Title>
          <Alert.Description class="text-blue-700 dark:text-blue-400/90 text-xs">
            Los cambios en el <strong>rol</strong> y <strong>estado</strong> afectan los
            permisos de acceso. Se aplicarán en el próximo inicio de sesión del usuario.
          </Alert.Description>
        </Alert.Root>

        <!-- WARNING DESACTIVACIÓN -->
        {#if esDesactivacion}
          <Alert.Root class="border-amber-200 bg-amber-50/60 dark:border-amber-900 dark:bg-amber-950/40">
            <AlertTriangle class="size-4 text-amber-600 dark:text-amber-400" />
            <Alert.Title class="text-amber-800 dark:text-amber-300">Estás desactivando al usuario</Alert.Title>
            <Alert.Description class="text-amber-700 dark:text-amber-400/90 text-xs">
              Al cambiar el estado a <strong>{etiquetasEstado[estado]}</strong>, el usuario
              <strong>no podrá iniciar sesión</strong>. Podés revertirlo cambiando el estado a Activo.
            </Alert.Description>
          </Alert.Root>
        {/if}

        <!-- WARNING REACTIVACIÓN -->
        {#if esReactivacion}
          <Alert.Root class="border-emerald-200 bg-emerald-50/60 dark:border-emerald-900 dark:bg-emerald-950/40">
            <AlertTriangle class="size-4 text-emerald-600 dark:text-emerald-400" />
            <Alert.Title class="text-emerald-800 dark:text-emerald-300">Estás reactivando al usuario</Alert.Title>
            <Alert.Description class="text-emerald-700 dark:text-emerald-400/90 text-xs">
              El usuario pasará de <strong>{etiquetasEstado[original.estado]}</strong> a
              <strong>Activo</strong> y podrá volver a iniciar sesión.
            </Alert.Description>
          </Alert.Root>
        {/if}

        <!-- WARNING CAMBIO DE ROL -->
        {#if cambioRol}
          <Alert.Root class="border-amber-200 bg-amber-50/60 dark:border-amber-900 dark:bg-amber-950/40">
            <AlertTriangle class="size-4 text-amber-600 dark:text-amber-400" />
            <Alert.Title class="text-amber-800 dark:text-amber-300">Vas a cambiar el rol</Alert.Title>
            <Alert.Description class="text-amber-700 dark:text-amber-400/90 text-xs">
              De <strong>{ROL_LABELS[original.rol]}</strong> a <strong>{ROL_LABELS[rol]}</strong>.
              Esto cambia qué secciones y acciones puede ver y ejecutar el usuario.
            </Alert.Description>
          </Alert.Root>
        {/if}

        <!-- ============================================================
             CARD: DATOS DEL PERSONAL
             ============================================================ -->
        <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
            <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
              <UserCircle class="size-4 text-primary" />
            </div>
            <div class="flex-1">
              <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100">Datos del personal</h3>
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
                <Label class="text-xs font-medium text-slate-600 dark:text-slate-400 flex items-center gap-1.5">
                  <IdCard class="size-3" /> CURP (no editable)
                </Label>
                <Input value={curp} disabled
                  class="w-full bg-slate-50 dark:bg-slate-800 border-slate-200 dark:border-slate-800 font-mono" />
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
                  <Input id="nombres" bind:value={nombres} required
                    class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 focus-visible:border-primary" />
                  {#if erroresCampo.Nombres}
                    <p class="text-xs text-destructive">{erroresCampo.Nombres[0]}</p>
                  {/if}
                </div>
                <div class="grid gap-1.5">
                  <Label for="paterno" class="text-xs font-medium text-slate-600 dark:text-slate-400">
                    Apellido Paterno <span class="text-rose-500">*</span>
                  </Label>
                  <Input id="paterno" bind:value={apellidoPaterno} required
                    class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 focus-visible:border-primary" />
                  {#if erroresCampo.ApellidoPaterno}
                    <p class="text-xs text-destructive">{erroresCampo.ApellidoPaterno[0]}</p>
                  {/if}
                </div>
                <div class="grid gap-1.5">
                  <Label for="materno" class="text-xs font-medium text-slate-600 dark:text-slate-400">
                    Apellido Materno
                  </Label>
                  <Input id="materno" bind:value={apellidoMaterno}
                    class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 focus-visible:border-primary" />
                </div>
              </div>
            </div>

            <!-- Contacto -->
            <div class="flex flex-col gap-3">
              <div class="flex items-center gap-2">
                <Phone class="size-3.5 text-slate-400" />
                <span class="text-[10px] font-bold uppercase tracking-widest text-slate-400 dark:text-slate-500">
                  Contacto
                </span>
                <div class="flex-1 border-b border-slate-100 dark:border-slate-800"></div>
              </div>

              <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div class="grid gap-1.5">
                  <Label for="telefono" class="text-xs font-medium text-slate-600 dark:text-slate-400 flex items-center gap-1.5">
                    <Phone class="size-3" /> Teléfono
                  </Label>
                  <Input id="telefono" bind:value={telefono} maxlength={10}
                    class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 focus-visible:border-primary" />
                  {#if erroresCampo.Telefono}
                    <p class="text-xs text-destructive">{erroresCampo.Telefono[0]}</p>
                  {/if}
                </div>
                <div class="grid gap-1.5">
                  <Label for="correo" class="text-xs font-medium text-slate-600 dark:text-slate-400 flex items-center gap-1.5">
                    <Mail class="size-3" /> Correo institucional
                  </Label>
                  <Input id="correo" type="email" bind:value={correo}
                    class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 focus-visible:border-primary" />
                  {#if erroresCampo.Correo}
                    <p class="text-xs text-destructive">{erroresCampo.Correo[0]}</p>
                  {/if}
                </div>
              </div>
            </div>

          </div>
        </div>

        <!-- ============================================================
             CARD: ROL Y ESTADO
             ============================================================ -->
        <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
            <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
              <ShieldCheck class="size-4 text-primary" />
            </div>
            <div class="flex-1">
              <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100">Rol institucional y estado</h3>
              <p class="text-[11px] text-slate-500 dark:text-slate-400">
                Permisos de acceso y situación del usuario
              </p>
            </div>
          </div>

          <div class="p-6">
            <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div class="grid gap-1.5">
                <Label class="text-xs font-medium text-slate-600 dark:text-slate-400">Rol</Label>
                <Select.Root type="single" bind:value={rol}>
                  <Select.Trigger class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 w-full">
                    {ROL_LABELS[rol]}
                  </Select.Trigger>
                  <Select.Content>
                    <Select.Item value="DIRECTIVO">Directivo</Select.Item>
                    <Select.Item value="PREFECTO">Prefecto</Select.Item>
                    <Select.Item value="DOCENTE">Docente</Select.Item>
                    <Select.Item value="TRABAJADOR_SOCIAL">Trabajador Social</Select.Item>
                  </Select.Content>
                </Select.Root>
              </div>

              <div class="grid gap-1.5">
                <Label class="text-xs font-medium text-slate-600 dark:text-slate-400">Estado</Label>
                <Select.Root type="single" bind:value={estado}>
                  <Select.Trigger class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 w-full">
                    {etiquetasEstado[estado]}
                  </Select.Trigger>
                  <Select.Content>
                    <Select.Item value="ACTIVO">Activo</Select.Item>
                    <Select.Item value="INACTIVO">Inactivo</Select.Item>
                    <Select.Item value="JUBILADO">Jubilado</Select.Item>
                  </Select.Content>
                </Select.Root>
              </div>
            </div>
          </div>
        </div>

        <!-- ACCIONES -->
        <div class="flex justify-end gap-3 pt-2">
          <Button
            type="button"
            variant="outline"
            class="border-slate-200 dark:border-slate-800 hover:bg-slate-50 dark:hover:bg-slate-800 px-6"
            href="/personal"
          >
            Regresar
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
                <Save class="size-4" /> Actualizar personal
              {/if}
            </Button>

            <Dialog.Content class="sm:max-w-120">
              <form onsubmit={confirmarActualizacion}>
                <Dialog.Header>
                  <div class="flex items-center justify-center size-12 rounded-full bg-primary/10 text-primary mx-auto mb-2">
                    <Save class="size-6" />
                  </div>
                  <Dialog.Title class="font-bold text-center">¿Confirmar actualización?</Dialog.Title>
                  <Dialog.Description class="text-center">
                    Vas a actualizar la información de <strong>{nombreCompleto}</strong>.
                  </Dialog.Description>
                </Dialog.Header>

                <div class="rounded-lg border border-slate-200 dark:border-slate-800 bg-slate-50/60 dark:bg-slate-800/50 px-4 py-3 text-xs space-y-2 mb-4">
                  {#if cambioRol}
                    <div class="flex items-center gap-2">
                      <span class="text-slate-500 dark:text-slate-400 w-20 shrink-0">Rol:</span>
                      <span class="line-through text-slate-400">{ROL_LABELS[original.rol]}</span>
                      <span class="text-slate-400">→</span>
                      <span class="font-semibold text-primary">{ROL_LABELS[rol]}</span>
                    </div>
                  {/if}
                  {#if cambioEstado}
                    <div class="flex items-center gap-2">
                      <span class="text-slate-500 dark:text-slate-400 w-20 shrink-0">Estado:</span>
                      <span class="line-through text-slate-400">{etiquetasEstado[original.estado]}</span>
                      <span class="text-slate-400">→</span>
                      <span class="font-semibold text-primary">{etiquetasEstado[estado]}</span>
                    </div>
                  {/if}
                  {#if cambioContacto}
                    <div class="flex items-center gap-2">
                      <span class="text-slate-500 dark:text-slate-400 w-20 shrink-0">Contacto:</span>
                      <span class="text-slate-700 dark:text-slate-200">Se actualizarán los datos de contacto.</span>
                    </div>
                  {/if}
                  {#if cambioNombre}
                    <div class="flex items-center gap-2">
                      <span class="text-slate-500 dark:text-slate-400 w-20 shrink-0">Nombre:</span>
                      <span class="text-slate-700 dark:text-slate-200">Se actualizará el nombre del usuario.</span>
                    </div>
                  {/if}
                  {#if !hayCambios}
                    <span class="text-slate-500">No hay cambios detectados.</span>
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
                      <CheckCircle2 class="size-4" /> Sí, actualizar
                    {/if}
                  </Button>
                </Dialog.Footer>
              </form>
            </Dialog.Content>
          </Dialog.Root>
        </div>
      </div>

      <!-- ============================================================
           CARD LATERAL: RESUMEN + FUNCIONES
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
                {curp}
              </p>
            </div>
          </div>

          <!-- Datos -->
          <div class="flex flex-col gap-2.5 text-sm pt-3 border-t border-slate-100 dark:border-slate-800">
            <span class="text-[10px] font-semibold tracking-wider uppercase text-primary/70">
              Información
            </span>

            <div class="flex justify-between items-center">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <ShieldCheck class="size-3" /> Rol
              </span>
              <span class="text-xs font-medium text-slate-700 dark:text-slate-200 text-right max-w-40">
                {ROL_LABELS[rol]}
                {#if cambioRol}<span class="text-[10px] text-amber-600 ml-1">(cambió)</span>{/if}
              </span>
            </div>

            <div class="flex justify-between items-center">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <UserCircle class="size-3" /> Estado
              </span>
              <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                {etiquetasEstado[estado]}
                {#if cambioEstado}<span class="text-[10px] text-amber-600 ml-1">(cambió)</span>{/if}
              </span>
            </div>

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
                {correo || '—'}
              </span>
            </div>
          </div>

          <!-- Funciones del rol -->
          <div class="pt-3 border-t border-slate-100 dark:border-slate-800">
            <p class="text-[10px] font-semibold uppercase tracking-wider text-primary/70 mb-3">
              Funciones del rol {ROL_LABELS[rol]}
            </p>
            <div class="grid grid-cols-1 gap-3">
              {#each funciones as f}
                <div class="border border-slate-200 dark:border-slate-800 rounded-lg p-3 text-xs flex flex-col gap-1.5 bg-slate-50/50 dark:bg-slate-800/30">
                  <div class="flex items-center gap-2">
                    {#if f.icono === 'bell'}<BellRing class="size-4 text-primary" />
                    {:else if f.icono === 'file'}<FileText class="size-4 text-primary" />
                    {:else}<ShieldCheck class="size-4 text-primary" />{/if}
                    <p class="font-semibold text-slate-800 dark:text-slate-200">{f.titulo}</p>
                  </div>
                  <p class="text-[11px] text-muted-foreground leading-relaxed">{f.descripcion}</p>
                </div>
              {/each}
            </div>
          </div>
        </div>
      </div>
    </form>
  {/if}
</div>

<!-- DIALOG: ÉXITO -->
<Dialog.Root bind:open={dialogSuccess}>
  <Dialog.Content class="sm:max-w-106.25" showCloseButton={false}>
    <div class="flex flex-col items-center text-center gap-4 py-2">
      <div class="rounded-full bg-emerald-100 dark:bg-emerald-950 p-3">
        <CheckCircle2 class="size-10 text-emerald-600 dark:text-emerald-400" />
      </div>
      <Dialog.Header class="items-center text-center">
        <Dialog.Title class="text-lg font-bold">Personal actualizado</Dialog.Title>
        <Dialog.Description class="text-sm text-muted-foreground">
          Los datos de <strong>{nombreCompleto}</strong> se guardaron correctamente.
          {#if cambioEstado}
            <br />El nuevo estado es <strong>{etiquetasEstado[estado]}</strong>.
          {/if}
        </Dialog.Description>
      </Dialog.Header>
      <Dialog.Footer class="w-full flex-col-reverse sm:flex-row sm:justify-center gap-2">
        <Button variant="outline" onclick={() => goto('/personal')} class="w-full sm:w-auto px-6">
          Ver listado
        </Button>
        <Button
          onclick={() => goto('/personal/informacion/' + curp)}
          class="w-full sm:w-auto px-6 gap-2 bg-primary hover:bg-primary/90 text-white"
        >
          Ver información
        </Button>
      </Dialog.Footer>
    </div>
  </Dialog.Content>
</Dialog.Root>

<!-- DIALOG: ERROR -->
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
        <Button onclick={reintentar} class="w-full sm:w-auto px-6">
          Reintentar
        </Button>
      </Dialog.Footer>
    </div>
  </Dialog.Content>
</Dialog.Root>