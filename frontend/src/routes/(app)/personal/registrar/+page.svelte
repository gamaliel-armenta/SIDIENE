<script lang="ts">
  import { goto } from '$app/navigation';
  import { Button, buttonVariants } from '$lib/components/ui/button/index.js';
  import { Input } from '$lib/components/ui/input/index.js';
  import { Label } from '$lib/components/ui/label/index.js';
  import * as Select from '$lib/components/ui/select/index.js';
  import * as Dialog from '$lib/components/ui/dialog/index.js';
  import * as Alert from '$lib/components/ui/alert/index.js';
  import {
    Info, Loader2, CheckCircle2, XCircle, AlertTriangle, UserPlus,
    UserCircle, Fingerprint, IdCard, ShieldCheck, Lock, Eye, EyeOff,
    FileText, BellRing, Phone, Mail, KeyRound,
  } from '@lucide/svelte/icons';
  import { personalApi } from '../../../../lib/api/endpoints.ts';
  import { ApiError } from '../../../../lib/api/errors.ts';
  import { FUNCIONES_POR_ROL, ROL_LABELS } from '../../../../lib/utils/personal.ts';
  import type { RolPersonal } from '../../../../lib/types/api.ts';

  // ============================================================
  // Formulario
  // ============================================================
  let curp = $state('');
  let nombres = $state('');
  let apellidoPaterno = $state('');
  let apellidoMaterno = $state('');
  let telefono = $state('');
  let correo = $state('');
  let rol = $state<RolPersonal | ''>('');
  let password = $state('');
  let confirmar = $state('');
  let mostrarPassword = $state(false);

  // ============================================================
  // Estado de envío
  // ============================================================
  let enviando = $state(false);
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
  const funciones = $derived(rol ? FUNCIONES_POR_ROL[rol as RolPersonal] : null);

  const nombreCompleto = $derived(
    `${nombres} ${apellidoPaterno} ${apellidoMaterno ?? ''}`.trim() || 'Sin nombre'
  );

  const iniciales = $derived(
    `${nombres[0] ?? ''}${apellidoPaterno[0] ?? ''}`.toUpperCase() || '?'
  );

  const emailValido = $derived(/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(correo));
  const telValido = $derived(/^\d{10}$/.test(telefono));
  const passwordsCoinciden = $derived(password.length > 0 && password === confirmar);
  const passwordValida = $derived(
    password.length >= 8 && /[A-Z]/.test(password) && /[a-z]/.test(password) && /\d/.test(password)
  );

  const pasosCompletados = $derived.by(() => {
    let count = 0;
    if (curp.length === 18) count++;
    if (nombres.trim() && apellidoPaterno.trim()) count++;
    if (telValido && emailValido) count++;
    if (passwordValida && passwordsCoinciden && rol) count++;
    return count;
  });

  // ============================================================
  // Submit
  // ============================================================
  function handleSubmit(e: SubmitEvent) {
    e.preventDefault();
    errorValidacion = '';
    erroresCampo = {};

    if (!curp.trim() || curp.length !== 18)
      return (errorValidacion = 'La CURP debe tener 18 caracteres');
    if (!nombres.trim()) return (errorValidacion = 'Los nombres son obligatorios');
    if (!apellidoPaterno.trim())
      return (errorValidacion = 'El apellido paterno es obligatorio');
    if (!telValido) return (errorValidacion = 'El teléfono debe tener 10 dígitos');
    if (!emailValido) return (errorValidacion = 'Correo institucional inválido');
    if (password.length < 8)
      return (errorValidacion = 'La contraseña debe tener al menos 8 caracteres');
    if (!passwordValida)
      return (errorValidacion =
        'La contraseña debe incluir mayúscula, minúscula y número');
    if (password !== confirmar)
      return (errorValidacion = 'Las contraseñas no coinciden');
    if (!rol) return (errorValidacion = 'Selecciona un rol institucional');

    datosPendientes = {
      curp: curp.toUpperCase().trim(),
      nombres,
      apellidoPaterno,
      apellidoMaterno: apellidoMaterno || undefined,
      telefono,
      correo: correo.toLowerCase().trim(),
      rol: rol as RolPersonal,
      password,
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
      await personalApi.crear(datosPendientes);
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
        mensajeError = 'Error inesperado al registrar';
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
      <h2 class="text-xl font-bold text-primary">Registrar Personal</h2>
      <p class="text-xs text-slate-500 dark:text-slate-400">
        Da de alta a un nuevo miembro del personal en el sistema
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
        <Alert.Title class="text-blue-800 dark:text-blue-300">Registrando un nuevo miembro del personal</Alert.Title>
        <Alert.Description class="text-blue-700 dark:text-blue-400/90 text-xs">
          Completa los datos personales y credenciales de acceso. El rol asignado
          determina los permisos y secciones visibles para el usuario.
        </Alert.Description>
      </Alert.Root>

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
              <Label for="curp" class="text-xs font-medium text-slate-600 dark:text-slate-400 flex items-center gap-1.5">
                <IdCard class="size-3" /> CURP <span class="text-rose-500">*</span>
              </Label>
              <Input
                id="curp"
                bind:value={curp}
                placeholder="Ej: MEYT181023MSRRETS2"
                maxlength={18}
                required
                disabled={enviando}
                class="w-full bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 font-mono uppercase focus-visible:border-primary"
              />
              {#if erroresCampo.Curp}
                <p class="text-xs text-destructive">{erroresCampo.Curp[0]}</p>
              {/if}
              <p class="text-[10px] text-slate-400">{curp.length}/18 caracteres</p>
            </div>
          </div>

          <!-- Nombre completo -->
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
                Contacto
              </span>
              <div class="flex-1 border-b border-slate-100 dark:border-slate-800"></div>
            </div>

            <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div class="grid gap-1.5">
                <Label for="telefono" class="text-xs font-medium text-slate-600 dark:text-slate-400 flex items-center gap-1.5">
                  <Phone class="size-3" /> Número telefónico <span class="text-rose-500">*</span>
                </Label>
                <Input id="telefono" bind:value={telefono} maxlength={10} type="tel" required disabled={enviando}
                  class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 focus-visible:border-primary" />
              </div>
              <div class="grid gap-1.5">
                <Label for="correo" class="text-xs font-medium text-slate-600 dark:text-slate-400 flex items-center gap-1.5">
                  <Mail class="size-3" /> Correo institucional <span class="text-rose-500">*</span>
                </Label>
                <Input id="correo" type="email" bind:value={correo} required disabled={enviando}
                  class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 focus-visible:border-primary" />
              </div>
            </div>
          </div>

        </div>
      </div>

      <!-- ============================================================
           CARD: CREDENCIALES DE ACCESO
           ============================================================ -->
      <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

        <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
          <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
            <KeyRound class="size-4 text-primary" />
          </div>
          <div class="flex-1">
            <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100">Credenciales de acceso</h3>
            <p class="text-[11px] text-slate-500 dark:text-slate-400">
              Contraseña inicial para el primer inicio de sesión
            </p>
          </div>
        </div>

        <div class="p-6 flex flex-col gap-6">

          <div class="flex flex-col gap-3">
            <div class="flex items-center gap-2">
              <Lock class="size-3.5 text-slate-400" />
              <span class="text-[10px] font-bold uppercase tracking-widest text-slate-400 dark:text-slate-500">
                Contraseña
              </span>
              <div class="flex-1 border-b border-slate-100 dark:border-slate-800"></div>
            </div>

            <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div class="grid gap-1.5">
                <Label for="password" class="text-xs font-medium text-slate-600 dark:text-slate-400">
                  Contraseña <span class="text-rose-500">*</span>
                </Label>
                <div class="relative">
                  <Input
                    id="password"
                    type={mostrarPassword ? 'text' : 'password'}
                    bind:value={password}
                    required
                    disabled={enviando}
                    class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 focus-visible:border-primary pr-10"
                  />
                  <button
                    type="button"
                    onclick={() => (mostrarPassword = !mostrarPassword)}
                    class="absolute right-2 top-1/2 -translate-y-1/2 text-slate-400 hover:text-slate-600 dark:hover:text-slate-300"
                    aria-label={mostrarPassword ? 'Ocultar' : 'Mostrar'}
                  >
                    {#if mostrarPassword}<EyeOff class="size-4" />{:else}<Eye class="size-4" />{/if}
                  </button>
                </div>
              </div>
              <div class="grid gap-1.5">
                <Label for="confirmar" class="text-xs font-medium text-slate-600 dark:text-slate-400">
                  Confirmar contraseña <span class="text-rose-500">*</span>
                </Label>
                <Input
                  id="confirmar"
                  type={mostrarPassword ? 'text' : 'password'}
                  bind:value={confirmar}
                  required
                  disabled={enviando}
                  class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 focus-visible:border-primary"
                />
                {#if confirmar && password !== confirmar}
                  <p class="text-[10px] text-destructive">Las contraseñas no coinciden</p>
                {/if}
              </div>
            </div>

            <p class="text-[10px] text-slate-400 leading-relaxed">
              Mínimo 8 caracteres, con al menos una mayúscula, una minúscula y un número.
            </p>
          </div>

        </div>
      </div>

      <!-- ============================================================
           CARD: ROL INSTITUCIONAL
           ============================================================ -->
      <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

        <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
          <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
            <ShieldCheck class="size-4 text-primary" />
          </div>
          <div class="flex-1">
            <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100">Rol institucional</h3>
            <p class="text-[11px] text-slate-500 dark:text-slate-400">
              Define los permisos y funciones del usuario
            </p>
          </div>
        </div>

        <div class="p-6">
          <div class="grid gap-1.5">
            <Label class="text-xs font-medium text-slate-600 dark:text-slate-400">
              Rol <span class="text-rose-500">*</span>
            </Label>
            <Select.Root type="single" bind:value={rol}>
              <Select.Trigger class="bg-white dark:bg-slate-900 border-slate-200 dark:border-slate-800 w-full">
                {rol ? ROL_LABELS[rol as RolPersonal] : 'Seleccione un rol'}
              </Select.Trigger>
              <Select.Content>
                <Select.Item value="DIRECTIVO">Directivo</Select.Item>
                <Select.Item value="PREFECTO">Prefecto</Select.Item>
                <Select.Item value="DOCENTE">Docente</Select.Item>
                <Select.Item value="TRABAJADOR_SOCIAL">Trabajador Social</Select.Item>
              </Select.Content>
            </Select.Root>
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
            disabled={enviando}
            class="gap-2 bg-primary hover:bg-primary/90 text-white shadow-sm px-6"
          >
            {#if enviando}
              <Loader2 class="size-4 animate-spin" /> Registrando…
            {:else}
              <UserPlus class="size-4" /> Registrar personal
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
                  Vas a registrar a <strong>{nombreCompleto}</strong> en el sistema.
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
                  <span class="text-slate-500 dark:text-slate-400">Correo:</span>
                  <span class="text-slate-700 dark:text-slate-200">{correo.toLowerCase()}</span>
                </div>
                <div class="flex items-center justify-between gap-3 pt-1.5 border-t border-slate-200 dark:border-slate-700">
                  <span class="text-slate-500 dark:text-slate-400">Rol:</span>
                  <span class="font-semibold text-primary">{rol ? ROL_LABELS[rol as RolPersonal] : '—'}</span>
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
              {curp || 'Sin CURP'}
            </p>
          </div>
        </div>

        <!-- Datos -->
        <div class="flex flex-col gap-2.5 text-sm pt-3 border-t border-slate-100 dark:border-slate-800">
          <span class="text-[10px] font-semibold tracking-wider uppercase text-primary/70">
            Contacto y rol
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
              {correo || '—'}
            </span>
          </div>

          <div class="flex justify-between items-center pt-1.5 border-t border-slate-100 dark:border-slate-800">
            <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
              <ShieldCheck class="size-3" /> Rol
            </span>
            <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
              {rol ? ROL_LABELS[rol as RolPersonal] : '—'}
            </span>
          </div>
        </div>

        <!-- Funciones del rol -->
        {#if funciones}
          <div class="pt-3 border-t border-slate-100 dark:border-slate-800">
            <p class="text-[10px] font-semibold uppercase tracking-wider text-primary/70 mb-3">
              Funciones del rol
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
        {:else if rol}
          <div class="pt-3 border-t border-slate-100 dark:border-slate-800 text-center py-6 text-muted-foreground">
            <p class="font-semibold text-xs">{ROL_LABELS[rol as RolPersonal]}</p>
            <p class="text-[11px] mt-1">Las funciones para este rol se mostrarán aquí.</p>
          </div>
        {:else}
          <div class="pt-3 border-t border-slate-100 dark:border-slate-800 text-center py-6 text-muted-foreground text-[11px]">
            Selecciona un rol para ver sus funciones.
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

<!-- DIALOG ÉXITO -->
<Dialog.Root bind:open={dialogSuccess}>
  <Dialog.Content class="sm:max-w-106.25" showCloseButton={false}>
    <div class="flex flex-col items-center text-center gap-4 py-2">
      <div class="rounded-full bg-emerald-100 dark:bg-emerald-950 p-3">
        <CheckCircle2 class="size-10 text-emerald-600 dark:text-emerald-400" />
      </div>
      <Dialog.Header class="items-center text-center">
        <Dialog.Title class="text-lg font-bold">Personal registrado</Dialog.Title>
        <Dialog.Description class="text-sm text-muted-foreground">
          <strong>{nombreCompleto}</strong> fue agregado al sistema correctamente.
          <br /><br />
          Ya puede iniciar sesión con las credenciales asignadas.
        </Dialog.Description>
      </Dialog.Header>
      <Dialog.Footer class="w-full flex-col-reverse sm:flex-row sm:justify-center gap-2">
        <Button variant="outline" onclick={() => goto('/personal')} class="w-full sm:w-auto px-6">
          Ver listado
        </Button>
        <Button
          onclick={() => goto('/personal/registrar')}
          class="w-full sm:w-auto px-6 gap-2 bg-primary hover:bg-primary/90 text-white"
        >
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