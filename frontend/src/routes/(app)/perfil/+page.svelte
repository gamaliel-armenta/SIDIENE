<script lang="ts">
  import { page } from '$app/stores';
  import { goto } from '$app/navigation';
  import { Button, buttonVariants } from '$lib/components/ui/button/index.js';
  import { Input } from '$lib/components/ui/input/index.js';
  import { Label } from '$lib/components/ui/label/index.js';
  import { Badge } from '$lib/components/ui/badge/index.js';
  import * as Dialog from '$lib/components/ui/dialog/index.js';
  import * as Alert from '$lib/components/ui/alert/index.js';
  import {
    Loader2, Save, Lock, KeyRound, ShieldCheck, UserCircle,
    AlertTriangle, CheckCircle2, XCircle, Eye, EyeOff, Info,
    Phone, Mail, IdCard, Briefcase, Calendar, Camera, Upload,
    Activity, Fingerprint, Trash2,
  } from '@lucide/svelte/icons';
  import { authApi, personalApi } from '../../../lib/api/endpoints.ts';
  import { ApiError } from '../../../lib/api/errors.ts';
  import { auth } from '../../../lib/stores/auth.ts';
  import type { Personal, RolPersonal, EstadoPersonal } from '../../../lib/types/api.ts';

  // ============================================================
  // Tabs
  // ============================================================
  const tabParam = $derived($page.url.searchParams.get('tab') ?? 'datos');
  let tab = $state<'datos' | 'seguridad'>('datos');

  $effect(() => {
    tab = tabParam === 'seguridad' ? 'seguridad' : 'datos';
  });

  function cambiarTab(nuevo: 'datos' | 'seguridad') {
    tab = nuevo;
    goto(`/perfil?tab=${nuevo}`, { replaceState: true, noScroll: true });
  }

  // ============================================================
  // Datos del usuario (desde el store)
  // ============================================================
  const nombreStore = $derived($auth.nombre ?? 'Usuario');
  const rol = $derived($auth.rol ?? 'DOCENTE');
  const curp = $derived($auth.curp ?? '');

  const iniciales = $derived.by(() => {
    const partes = nombreStore.split(' ').filter(Boolean);
    if (partes.length === 0) return '?';
    if (partes.length === 1) return partes[0][0].toUpperCase();
    return (partes[0][0] + partes[1][0]).toUpperCase();
  });

  const rolLabel = $derived.by(() => {
    switch (rol) {
      case 'DIRECTIVO': return 'Directivo';
      case 'PREFECTO': return 'Prefecto';
      case 'DOCENTE': return 'Docente';
      case 'TRABAJADOR_SOCIAL': return 'Trabajador Social';
      default: return rol;
    }
  });

  const rolColor = $derived.by(() => {
    switch (rol) {
      case 'DIRECTIVO': return 'bg-primary/10 text-primary border-primary/20';
      case 'PREFECTO': return 'bg-amber-50 text-amber-700 border-amber-200';
      case 'DOCENTE': return 'bg-blue-50 text-blue-700 border-blue-200';
      case 'TRABAJADOR_SOCIAL': return 'bg-emerald-50 text-emerald-700 border-emerald-200';
      default: return 'bg-slate-100 text-slate-600 border-slate-200';
    }
  });

  // ============================================================
  // Foto de perfil (URL, opcional)
  // ============================================================
  let fotoPreview = $state<string | null>(null);
  let mostrarModalFoto = $state(false);
  let urlFotoInput = $state('');

  // ============================================================
  // Estado: datos personales
  // ============================================================
  let cargando = $state(true);
  let errorCarga = $state('');

  let nombres = $state('');
  let apellidoPaterno = $state('');
  let apellidoMaterno = $state('');
  let telefono = $state('');
  let correo = $state('');

  let original = $state({
    nombres: '',
    apellidoPaterno: '',
    apellidoMaterno: '',
    telefono: '',
    correo: '',
  });

  let enviandoDatos = $state(false);
  let errorValidacion = $state('');
  let dialogConfirmDatos = $state(false);
  let dialogSuccessDatos = $state(false);
  let dialogErrorDatos = $state(false);
  let mensajeErrorDatos = $state('');
  let passwordDatos = $state('');
  let mostrarPasswordDatos = $state(false);

  // ============================================================
  // Estado: cambio de contraseña
  // ============================================================
  let passwordActual = $state('');
  let passwordNueva = $state('');
  let passwordConfirmar = $state('');
  let mostrarActual = $state(false);
  let mostrarNueva = $state(false);
  let mostrarConfirmar = $state(false);

  let cambiandoPassword = $state(false);
  let errorPassword = $state('');
  let dialogSuccessPassword = $state(false);
  let dialogErrorPassword = $state(false);
  let mensajeErrorPassword = $state('');

  // ============================================================
  // Derivados
  // ============================================================
  const nombreCompleto = $derived(
    `${nombres} ${apellidoPaterno} ${apellidoMaterno}`.trim()
  );

  const cambioNombre = $derived(
    nombres !== original.nombres ||
    apellidoPaterno !== original.apellidoPaterno ||
    apellidoMaterno !== original.apellidoMaterno
  );

  const cambioContacto = $derived(
    telefono !== original.telefono ||
    correo !== original.correo
  );

  const hayCambios = $derived(cambioNombre || cambioContacto);

  // Requisitos de contraseña
  const reqLongitud = $derived(passwordNueva.length >= 8);
  const reqMayuscula = $derived(/[A-Z]/.test(passwordNueva));
  const reqMinuscula = $derived(/[a-z]/.test(passwordNueva));
  const reqNumero = $derived(/[0-9]/.test(passwordNueva));
  const reqCoincide = $derived(passwordNueva === passwordConfirmar);
  const passwordValido = $derived(
    reqLongitud && reqMayuscula && reqMinuscula && reqNumero && reqCoincide && passwordNueva.length > 0
  );

  const fortaleza = $derived.by(() => {
    let puntos = 0;
    if (reqLongitud) puntos++;
    if (reqMayuscula) puntos++;
    if (reqMinuscula) puntos++;
    if (reqNumero) puntos++;
    if (passwordNueva.length >= 12) puntos++;
    if (/[^A-Za-z0-9]/.test(passwordNueva)) puntos++;

    if (passwordNueva.length === 0) return { nivel: 0, label: '', color: '', barra: 'bg-slate-200' };
    if (puntos <= 2) return { nivel: 1, label: 'Débil', color: 'text-rose-600', barra: 'bg-rose-500' };
    if (puntos <= 4) return { nivel: 2, label: 'Regular', color: 'text-amber-600', barra: 'bg-amber-500' };
    if (puntos === 5) return { nivel: 3, label: 'Buena', color: 'text-blue-600', barra: 'bg-blue-500' };
    return { nivel: 4, label: 'Excelente', color: 'text-emerald-600', barra: 'bg-emerald-500' };
  });

  // ============================================================
  // Carga del perfil
  // ============================================================
  async function cargar() {
    if (!curp) return;
    cargando = true;
    errorCarga = '';
    try {
      const res = await personalApi.obtener(curp);
      const p = res.data;
      nombres = p.nombres;
      apellidoPaterno = p.apellidoPaterno;
      apellidoMaterno = p.apellidoMaterno ?? '';
      telefono = p.telefono ?? '';
      correo = p.correo ?? '';

      // Foto (si el backend la expone)
      // fotoPreview = (p as any).fotoUrl ?? null;

      original = {
        nombres: p.nombres,
        apellidoPaterno: p.apellidoPaterno,
        apellidoMaterno: p.apellidoMaterno ?? '',
        telefono: p.telefono ?? '',
        correo: p.correo ?? '',
      };
    } catch (err) {
      errorCarga = err instanceof ApiError ? err.message : 'Error al cargar el perfil';
    } finally {
      cargando = false;
    }
  }

  $effect(() => {
    if (curp) cargar();
  });

  // ============================================================
  // Guardar datos personales
  // ============================================================
  function handleGuardarDatos(e: SubmitEvent) {
    e.preventDefault();
    errorValidacion = '';

    if (!nombres.trim()) return (errorValidacion = 'Los nombres son obligatorios');
    if (!apellidoPaterno.trim()) return (errorValidacion = 'El apellido paterno es obligatorio');
    if (telefono && !/^\d{10}$/.test(telefono))
      return (errorValidacion = 'El teléfono debe tener 10 dígitos');
    if (correo && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(correo))
      return (errorValidacion = 'Correo electrónico inválido');

    if (!hayCambios) return (errorValidacion = 'No hay cambios que guardar');

    dialogConfirmDatos = true;
  }

  async function confirmarGuardarDatos(e: SubmitEvent) {
    e.preventDefault();
    if (enviandoDatos || !passwordDatos) return;

    enviandoDatos = true;
    mensajeErrorDatos = '';

    try {
      await personalApi.actualizar(curp, {
        nombres,
        apellidoPaterno,
        apellidoMaterno: apellidoMaterno || undefined,
        telefono,
        correo,
        rol: rol as RolPersonal,
        estado: 'ACTIVO' as EstadoPersonal,
      });

      const datosAuth = auth.obtener();
      auth.guardar({ ...datosAuth, nombre: nombreCompleto } as Parameters<typeof auth.guardar>[0]);
      original = { nombres, apellidoPaterno, apellidoMaterno, telefono, correo };

      dialogConfirmDatos = false;
      passwordDatos = '';
      dialogSuccessDatos = true;
    } catch (err) {
      dialogConfirmDatos = false;
      passwordDatos = '';
      mensajeErrorDatos = err instanceof ApiError ? err.message : 'No se pudieron guardar los cambios';
      dialogErrorDatos = true;
    } finally {
      enviandoDatos = false;
    }
  }

  function reintentarDatos() {
    dialogErrorDatos = false;
    setTimeout(() => (dialogConfirmDatos = true), 150);
  }

  // ============================================================
  // Cambiar contraseña
  // ============================================================
  async function handleCambiarPassword(e: SubmitEvent) {
    e.preventDefault();
    errorPassword = '';

    if (!passwordActual) return (errorPassword = 'Ingresa tu contraseña actual');
    if (!passwordValido) return (errorPassword = 'La nueva contraseña no cumple los requisitos');

    cambiandoPassword = true;
    mensajeErrorPassword = '';

    try {
      await authApi.cambiarPassword(passwordActual, passwordNueva);
      passwordActual = '';
      passwordNueva = '';
      passwordConfirmar = '';
      dialogSuccessPassword = true;
    } catch (err) {
      mensajeErrorPassword =
        err instanceof ApiError ? err.message : 'No se pudo cambiar la contraseña';
      dialogErrorPassword = true;
    } finally {
      cambiandoPassword = false;
    }
  }

  // ============================================================
  // Foto de perfil (UI)
  // ============================================================
  function aplicarFotoUrl() {
    if (urlFotoInput.trim()) {
      fotoPreview = urlFotoInput.trim();
    }
    mostrarModalFoto = false;
    urlFotoInput = '';
  }

  function quitarFoto() {
    fotoPreview = null;
    mostrarModalFoto = false;
  }
</script>

<div class="w-full max-w-5xl mx-auto p-2 flex flex-col gap-5">

  <!-- HEADER -->
  <div class="flex items-center gap-3">
    <div class="flex items-center justify-center size-9 rounded-xl bg-primary/10">
      <UserCircle class="size-5 text-primary" />
    </div>
    <div>
      <h2 class="text-xl font-bold text-primary">Mi Perfil</h2>
      <p class="text-xs text-slate-500">Gestiona tu información personal y seguridad</p>
    </div>
  </div>

  <!-- ============================================================
       TARJETA DE PERFIL
       ============================================================ -->
  <div class="rounded-2xl border border-slate-200 bg-white shadow-sm overflow-hidden">
    <!-- Banner con gradiente -->
    <div class="relative h-32 bg-linear-to-r from-primary via-primary to-secondary">
      <div class="absolute inset-0 opacity-20" style="background-image: radial-gradient(circle at 20% 50%, white 1px, transparent 1px), radial-gradient(circle at 80% 20%, white 1px, transparent 1px); background-size: 40px 40px;"></div>
    </div>

    <div class="px-6 pb-6">
      <div class="flex flex-col md:flex-row md:items-end gap-4 -mt-14 mb-5">

        <!-- Avatar con botón de cámara -->
        <div class="relative shrink-0">
          <div class="size-28 rounded-full bg-white p-1 shadow-lg">
            <div class="size-full rounded-full overflow-hidden
                        bg-linear-to-br from-primary to-primary/70
                        flex items-center justify-center
                        text-white font-bold text-3xl ring-2 ring-white">
              {#if fotoPreview}
                <img
                  src={fotoPreview}
                  alt="Foto de perfil"
                  class="size-full object-cover"
                  onerror={() => (fotoPreview = null)}
                />
              {:else}
                {iniciales}
              {/if}
            </div>
          </div>

          <!-- Botón flotante -->
          <button
            type="button"
            onclick={() => (mostrarModalFoto = true)}
            class="absolute bottom-1 right-1 size-9 rounded-full
                   bg-white border-2 border-slate-100 shadow-md
                   flex items-center justify-center
                   text-slate-500 hover:text-primary hover:border-primary/30
                   hover:scale-110 transition-all"
            title="Cambiar foto"
          >
            <Camera class="size-4" />
          </button>
        </div>

        <!-- Info -->
        <div class="flex-1 min-w-0 pb-1">
          <h3 class="text-2xl font-bold text-slate-800 truncate">
            {nombreCompleto || nombreStore}
          </h3>
          <div class="flex items-center gap-2 mt-1.5 flex-wrap">
            <Badge class="{rolColor} font-semibold">
              <Briefcase class="size-3 mr-1" />
              {rolLabel}
            </Badge>
            <span class="text-xs text-slate-400 flex items-center gap-1">
              <IdCard class="size-3" />
              <span class="font-mono">{curp}</span>
            </span>
          </div>
        </div>
      </div>

      <!-- Contacto rápido -->
      <div class="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 gap-2 pt-5 border-t border-slate-100">
        <div class="flex items-center gap-2.5 rounded-lg bg-slate-50 px-3 py-2.5">
          <div class="flex items-center justify-center size-8 rounded-md bg-primary/10 shrink-0">
            <Phone class="size-3.5 text-primary" />
          </div>
          <div class="min-w-0">
            <p class="text-[10px] uppercase tracking-wider text-slate-400 font-semibold">Teléfono</p>
            <p class="text-xs text-slate-700 truncate">{telefono || 'Sin registrar'}</p>
          </div>
        </div>

        <div class="flex items-center gap-2.5 rounded-lg bg-slate-50 px-3 py-2.5">
          <div class="flex items-center justify-center size-8 rounded-md bg-primary/10 shrink-0">
            <Mail class="size-3.5 text-primary" />
          </div>
          <div class="min-w-0">
            <p class="text-[10px] uppercase tracking-wider text-slate-400 font-semibold">Correo</p>
            <p class="text-xs text-slate-700 truncate">{correo || 'Sin registrar'}</p>
          </div>
        </div>

        <div class="flex items-center gap-2.5 rounded-lg bg-slate-50 px-3 py-2.5">
          <div class="flex items-center justify-center size-8 rounded-md bg-primary/10 shrink-0">
            <Activity class="size-3.5 text-primary" />
          </div>
          <div class="min-w-0">
            <p class="text-[10px] uppercase tracking-wider text-slate-400 font-semibold">Estado</p>
            <p class="text-xs text-emerald-600 font-medium flex items-center gap-1">
              <span class="size-1.5 rounded-full bg-emerald-500"></span>
              Activo
            </p>
          </div>
        </div>
      </div>
    </div>
  </div>

  <!-- ============================================================
       TABS (estilo pills)
       ============================================================ -->
  <div class="flex items-center gap-1.5 p-1 rounded-xl bg-slate-100 w-fit">
    <button
      type="button"
      onclick={() => cambiarTab('datos')}
      class="flex items-center gap-2 px-4 py-2 text-sm font-medium rounded-lg
             transition-all duration-150
             {tab === 'datos'
               ? 'bg-white text-primary shadow-sm'
               : 'text-slate-500 hover:text-slate-700'}"
    >
      <UserCircle class="size-4" />
      Datos personales
    </button>
    <button
      type="button"
      onclick={() => cambiarTab('seguridad')}
      class="flex items-center gap-2 px-4 py-2 text-sm font-medium rounded-lg
             transition-all duration-150
             {tab === 'seguridad'
               ? 'bg-white text-primary shadow-sm'
               : 'text-slate-500 hover:text-slate-700'}"
    >
      <ShieldCheck class="size-4" />
      Seguridad
    </button>
  </div>

  {#if errorCarga}
    <Alert.Root variant="destructive">
      <AlertTriangle class="size-4" />
      <Alert.Title>No se pudo cargar el perfil</Alert.Title>
      <Alert.Description>{errorCarga}</Alert.Description>
    </Alert.Root>
  {/if}

  {#if cargando}
    <div class="flex items-center justify-center gap-2 py-16 text-sm text-muted-foreground">
      <Loader2 class="size-4 animate-spin" /> Cargando perfil…
    </div>
  {:else}
    <!-- ============================================================
         TAB: DATOS PERSONALES
         ============================================================ -->
    {#if tab === 'datos'}
      <div class="rounded-2xl border border-slate-200 bg-white shadow-sm overflow-hidden">

        <!-- Header -->
        <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 bg-slate-50/50">
          <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
            <UserCircle class="size-4 text-primary" />
          </div>
          <div class="flex-1">
            <h3 class="text-sm font-bold text-slate-800">Información personal</h3>
            <p class="text-[11px] text-slate-500">Actualiza tus datos de contacto y perfil</p>
          </div>
          {#if hayCambios}
            <span class="text-[10px] font-semibold uppercase tracking-wider
                         px-2.5 py-1 rounded-full bg-amber-100 text-amber-700
                         flex items-center gap-1.5">
              <span class="size-1.5 rounded-full bg-amber-500 animate-pulse"></span>
              Sin guardar
            </span>
          {/if}
        </div>

        <div class="p-6 flex flex-col gap-5">
          {#if errorValidacion}
            <Alert.Root variant="destructive">
              <AlertTriangle class="size-4" />
              <Alert.Title>Revisa los datos</Alert.Title>
              <Alert.Description>{errorValidacion}</Alert.Description>
            </Alert.Root>
          {/if}

          <form onsubmit={handleGuardarDatos} class="flex flex-col gap-6">

            <!-- SECCIÓN: Identidad -->
            <div class="flex flex-col gap-3">
              <div class="flex items-center gap-2">
                <Fingerprint class="size-3.5 text-slate-400" />
                <span class="text-[10px] font-bold uppercase tracking-widest text-slate-400">
                  Identidad
                </span>
                <div class="flex-1 border-b border-slate-100"></div>
              </div>

              <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
                <div class="grid gap-1.5 md:col-span-3">
                  <Label class="text-xs font-medium text-slate-600 flex items-center gap-1.5">
                    <IdCard class="size-3" /> CURP
                    <span class="text-[10px] text-slate-400 font-normal">(no editable)</span>
                  </Label>
                  <Input
                    value={curp}
                    disabled
                    class="bg-slate-50 font-mono text-xs border-slate-200"
                  />
                </div>
              </div>

              <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
                <div class="grid gap-1.5">
                  <Label for="nombres" class="text-xs font-medium text-slate-600">
                    Nombres <span class="text-rose-500">*</span>
                  </Label>
                  <Input
                    id="nombres"
                    bind:value={nombres}
                    required
                    class="bg-white border-slate-200 focus-visible:border-primary"
                  />
                </div>
                <div class="grid gap-1.5">
                  <Label for="paterno" class="text-xs font-medium text-slate-600">
                    Apellido Paterno <span class="text-rose-500">*</span>
                  </Label>
                  <Input
                    id="paterno"
                    bind:value={apellidoPaterno}
                    required
                    class="bg-white border-slate-200 focus-visible:border-primary"
                  />
                </div>
                <div class="grid gap-1.5">
                  <Label for="materno" class="text-xs font-medium text-slate-600">
                    Apellido Materno
                  </Label>
                  <Input
                    id="materno"
                    bind:value={apellidoMaterno}
                    class="bg-white border-slate-200 focus-visible:border-primary"
                  />
                </div>
              </div>
            </div>

            <!-- SECCIÓN: Contacto -->
            <div class="flex flex-col gap-3">
              <div class="flex items-center gap-2">
                <Phone class="size-3.5 text-slate-400" />
                <span class="text-[10px] font-bold uppercase tracking-widest text-slate-400">
                  Contacto
                </span>
                <div class="flex-1 border-b border-slate-100"></div>
              </div>

              <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div class="grid gap-1.5">
                  <Label for="telefono" class="text-xs font-medium text-slate-600 flex items-center gap-1.5">
                    <Phone class="size-3" /> Teléfono
                  </Label>
                  <Input
                    id="telefono"
                    bind:value={telefono}
                    maxlength={10}
                    type="tel"
                    placeholder="10 dígitos"
                    class="bg-white border-slate-200 focus-visible:border-primary"
                  />
                </div>
                <div class="grid gap-1.5">
                  <Label for="correo" class="text-xs font-medium text-slate-600 flex items-center gap-1.5">
                    <Mail class="size-3" /> Correo electrónico
                  </Label>
                  <Input
                    id="correo"
                    bind:value={correo}
                    type="email"
                    placeholder="correo@ejemplo.com"
                    class="bg-white border-slate-200 focus-visible:border-primary"
                  />
                </div>
              </div>
            </div>

            <!-- SECCIÓN: Rol -->
            <div class="flex flex-col gap-3">
              <div class="flex items-center gap-2">
                <Briefcase class="size-3.5 text-slate-400" />
                <span class="text-[10px] font-bold uppercase tracking-widest text-slate-400">
                  Rol institucional
                </span>
                <div class="flex-1 border-b border-slate-100"></div>
              </div>

              <div class="rounded-lg border border-slate-200 bg-slate-50/50 p-4 flex items-start gap-3">
                <div class="flex items-center justify-center size-9 rounded-lg bg-white border border-slate-200 shrink-0">
                  <Briefcase class="size-4 text-primary" />
                </div>
                <div class="flex-1">
                  <p class="text-sm font-semibold text-slate-700">{rolLabel}</p>
                  <p class="text-[11px] text-slate-500 mt-0.5">
                    Solo un directivo puede modificar tu rol en el sistema.
                  </p>
                </div>
                <Badge class={rolColor}>{rolLabel}</Badge>
              </div>
            </div>

            <!-- Acciones -->
            <div class="flex justify-end gap-3 pt-4 border-t border-slate-100">
              <Button
                type="button"
                variant="outline"
                class="border-slate-200 hover:bg-slate-50"
                disabled={!hayCambios}
                onclick={() => {
                  nombres = original.nombres;
                  apellidoPaterno = original.apellidoPaterno;
                  apellidoMaterno = original.apellidoMaterno;
                  telefono = original.telefono;
                  correo = original.correo;
                  errorValidacion = '';
                }}
              >
                Descartar
              </Button>

              <Dialog.Root bind:open={dialogConfirmDatos}>
                <Button
                  type="submit"
                  disabled={!hayCambios}
                  class="gap-2 bg-primary hover:bg-primary/90 text-white shadow-sm"
                >
                  <Save class="size-4" /> Guardar cambios
                </Button>

                <Dialog.Content class="sm:max-w-115">
                  <form onsubmit={confirmarGuardarDatos}>
                    <Dialog.Header>
                      <div class="flex items-center justify-center size-12 rounded-full
                                  bg-primary/10 text-primary mx-auto mb-2">
                        <ShieldCheck class="size-6" />
                      </div>
                      <Dialog.Title class="font-bold text-center">
                        Confirma tu identidad
                      </Dialog.Title>
                      <Dialog.Description class="text-center">
                        Ingresa tu contraseña actual para guardar los cambios.
                      </Dialog.Description>
                    </Dialog.Header>

                    <div class="rounded-lg border border-slate-200 bg-slate-50/60 px-4 py-3 text-xs space-y-1.5 mb-4">
                      <div class="flex items-start gap-2">
                        <span class="text-slate-500 w-20 shrink-0">Cambios:</span>
                        <span class="font-medium text-slate-700">
                          {#if cambioNombre}Datos de nombre{#if cambioContacto} y contacto{:else}{/if}
                          {:else if cambioContacto}Datos de contacto{/if}
                        </span>
                      </div>
                      <div class="text-slate-500 pt-1.5 border-t">
                        Se actualizará tu información de perfil.
                      </div>
                    </div>

                    <div class="grid gap-2 mb-4">
                      <Label for="pass-datos" class="text-xs font-medium text-slate-600 flex items-center gap-1.5">
                        <Lock class="size-3" /> Contraseña actual
                      </Label>
                      <div class="relative">
                        <Input
                          id="pass-datos"
                          type={mostrarPasswordDatos ? 'text' : 'password'}
                          bind:value={passwordDatos}
                          placeholder="Tu contraseña"
                          autocomplete="current-password"
                          required
                          class="pr-10 border-slate-200 focus-visible:border-primary"
                        />
                        <button
                          type="button"
                          class="absolute right-2 top-1/2 -translate-y-1/2
                                 text-slate-400 hover:text-slate-700 p-1 rounded-md
                                 hover:bg-slate-100 transition-colors"
                          onclick={() => (mostrarPasswordDatos = !mostrarPasswordDatos)}
                          tabindex="-1"
                        >
                          {#if mostrarPasswordDatos}
                            <EyeOff class="size-4" />
                          {:else}
                            <Eye class="size-4" />
                          {/if}
                        </button>
                      </div>
                    </div>

                    <Dialog.Footer>
                      <Dialog.Close type="button" class={buttonVariants({ variant: 'outline' })}>
                        Cancelar
                      </Dialog.Close>
                      <Button
                        type="submit"
                        disabled={enviandoDatos || !passwordDatos}
                        class="gap-2"
                      >
                        {#if enviandoDatos}
                          <Loader2 class="size-4 animate-spin" /> Guardando…
                        {:else}
                          <Save class="size-4" /> Confirmar
                        {/if}
                      </Button>
                    </Dialog.Footer>
                  </form>
                </Dialog.Content>
              </Dialog.Root>
            </div>
          </form>
        </div>
      </div>
    {/if}

    <!-- ============================================================
         TAB: SEGURIDAD
         ============================================================ -->
    {#if tab === 'seguridad'}
      <div class="flex flex-col gap-5">

        <!-- Card principal -->
        <div class="rounded-2xl border border-slate-200 bg-white shadow-sm overflow-hidden">
          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 bg-slate-50/50">
            <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
              <ShieldCheck class="size-4 text-primary" />
            </div>
            <div class="flex-1">
              <h3 class="text-sm font-bold text-slate-800">Cambiar contraseña</h3>
              <p class="text-[11px] text-slate-500">Actualiza tu contraseña de acceso</p>
            </div>
          </div>

          <div class="p-6 flex flex-col gap-5">

            <Alert.Root class="border-blue-200 bg-blue-50/60">
              <Info class="size-4 text-blue-600" />
              <Alert.Title class="text-blue-800">Recomendaciones de seguridad</Alert.Title>
              <Alert.Description class="text-blue-700 text-xs">
                Usa al menos 8 caracteres, incluye mayúsculas, minúsculas y números.
                No compartas tu contraseña con nadie.
              </Alert.Description>
            </Alert.Root>

            {#if errorPassword}
              <Alert.Root variant="destructive">
                <AlertTriangle class="size-4" />
                <Alert.Title>Revisa los datos</Alert.Title>
                <Alert.Description>{errorPassword}</Alert.Description>
              </Alert.Root>
            {/if}

            <form onsubmit={handleCambiarPassword} class="flex flex-col gap-5 max-w-xl">

              <!-- Actual -->
              <div class="grid gap-1.5">
                <Label for="pass-actual" class="text-xs font-medium text-slate-600 flex items-center gap-1.5">
                  <KeyRound class="size-3" /> Contraseña actual
                </Label>
                <div class="relative">
                  <Input
                    id="pass-actual"
                    type={mostrarActual ? 'text' : 'password'}
                    bind:value={passwordActual}
                    placeholder="Tu contraseña actual"
                    autocomplete="current-password"
                    required
                    class="pr-10 bg-white border-slate-200 focus-visible:border-primary"
                  />
                  <button
                    type="button"
                    class="absolute right-2 top-1/2 -translate-y-1/2
                           text-slate-400 hover:text-slate-700 p-1 rounded-md
                           hover:bg-slate-100 transition-colors"
                    onclick={() => (mostrarActual = !mostrarActual)}
                    tabindex="-1"
                  >
                    {#if mostrarActual}
                      <EyeOff class="size-4" />
                    {:else}
                      <Eye class="size-4" />
                    {/if}
                  </button>
                </div>
              </div>

              <!-- Divider -->
              <div class="flex items-center gap-3">
                <div class="flex-1 border-b border-dashed border-slate-200"></div>
                <span class="text-[10px] uppercase tracking-widest text-slate-400 font-semibold">
                  Nueva contraseña
                </span>
                <div class="flex-1 border-b border-dashed border-slate-200"></div>
              </div>

              <!-- Nueva -->
              <div class="grid gap-1.5">
                <Label for="pass-nueva" class="text-xs font-medium text-slate-600 flex items-center gap-1.5">
                  <Lock class="size-3" /> Nueva contraseña
                </Label>
                <div class="relative">
                  <Input
                    id="pass-nueva"
                    type={mostrarNueva ? 'text' : 'password'}
                    bind:value={passwordNueva}
                    placeholder="Mínimo 8 caracteres"
                    autocomplete="new-password"
                    required
                    class="pr-10 bg-white border-slate-200 focus-visible:border-primary"
                  />
                  <button
                    type="button"
                    class="absolute right-2 top-1/2 -translate-y-1/2
                           text-slate-400 hover:text-slate-700 p-1 rounded-md
                           hover:bg-slate-100 transition-colors"
                    onclick={() => (mostrarNueva = !mostrarNueva)}
                    tabindex="-1"
                  >
                    {#if mostrarNueva}
                      <EyeOff class="size-4" />
                    {:else}
                      <Eye class="size-4" />
                    {/if}
                  </button>
                </div>
              </div>

              <!-- Confirmar -->
              <div class="grid gap-1.5">
                <Label for="pass-confirmar" class="text-xs font-medium text-slate-600 flex items-center gap-1.5">
                  <Lock class="size-3" /> Confirmar nueva contraseña
                </Label>
                <div class="relative">
                  <Input
                    id="pass-confirmar"
                    type={mostrarConfirmar ? 'text' : 'password'}
                    bind:value={passwordConfirmar}
                    placeholder="Repite la nueva contraseña"
                    autocomplete="new-password"
                    required
                    class="pr-10 bg-white border-slate-200 focus-visible:border-primary"
                  />
                  <button
                    type="button"
                    class="absolute right-2 top-1/2 -translate-y-1/2
                           text-slate-400 hover:text-slate-700 p-1 rounded-md
                           hover:bg-slate-100 transition-colors"
                    onclick={() => (mostrarConfirmar = !mostrarConfirmar)}
                    tabindex="-1"
                  >
                    {#if mostrarConfirmar}
                      <EyeOff class="size-4" />
                    {:else}
                      <Eye class="size-4" />
                    {/if}
                  </button>
                </div>
              </div>

              <!-- Barra de fortaleza -->
              {#if passwordNueva.length > 0}
                <div class="flex flex-col gap-2">
                  <div class="flex items-center justify-between">
                    <span class="text-[10px] uppercase tracking-wider text-slate-400 font-semibold">
                      Fortaleza
                    </span>
                    <span class="text-xs font-semibold {fortaleza.color}">
                      {fortaleza.label}
                    </span>
                  </div>
                  <div class="flex gap-1">
                    {#each [1, 2, 3, 4] as i}
                      <div
                        class="h-1.5 flex-1 rounded-full transition-colors duration-300
                               {i <= fortaleza.nivel ? fortaleza.barra : 'bg-slate-200'}"
                      ></div>
                    {/each}
                  </div>
                </div>
              {/if}

              <!-- Requisitos -->
              {#if passwordNueva.length > 0}
                <div class="rounded-lg border border-slate-200 bg-slate-50/60 p-4 flex flex-col gap-2.5">
                  <p class="text-[10px] font-semibold uppercase tracking-wider text-slate-500">
                    Requisitos
                  </p>
                  <div class="grid grid-cols-1 sm:grid-cols-2 gap-2">
                    <div class="flex items-center gap-2 text-xs">
                      {#if reqLongitud}
                        <CheckCircle2 class="size-3.5 text-emerald-600 shrink-0" />
                        <span class="text-emerald-700">8+ caracteres</span>
                      {:else}
                        <XCircle class="size-3.5 text-slate-300 shrink-0" />
                        <span class="text-slate-400">8+ caracteres</span>
                      {/if}
                    </div>
                    <div class="flex items-center gap-2 text-xs">
                      {#if reqMayuscula}
                        <CheckCircle2 class="size-3.5 text-emerald-600 shrink-0" />
                        <span class="text-emerald-700">Una mayúscula</span>
                      {:else}
                        <XCircle class="size-3.5 text-slate-300 shrink-0" />
                        <span class="text-slate-400">Una mayúscula</span>
                      {/if}
                    </div>
                    <div class="flex items-center gap-2 text-xs">
                      {#if reqMinuscula}
                        <CheckCircle2 class="size-3.5 text-emerald-600 shrink-0" />
                        <span class="text-emerald-700">Una minúscula</span>
                      {:else}
                        <XCircle class="size-3.5 text-slate-300 shrink-0" />
                        <span class="text-slate-400">Una minúscula</span>
                      {/if}
                    </div>
                    <div class="flex items-center gap-2 text-xs">
                      {#if reqNumero}
                        <CheckCircle2 class="size-3.5 text-emerald-600 shrink-0" />
                        <span class="text-emerald-700">Un número</span>
                      {:else}
                        <XCircle class="size-3.5 text-slate-300 shrink-0" />
                        <span class="text-slate-400">Un número</span>
                      {/if}
                    </div>
                    <div class="flex items-center gap-2 text-xs sm:col-span-2">
                      {#if reqCoincide && passwordConfirmar.length > 0}
                        <CheckCircle2 class="size-3.5 text-emerald-600 shrink-0" />
                        <span class="text-emerald-700">Las contraseñas coinciden</span>
                      {:else}
                        <XCircle class="size-3.5 text-slate-300 shrink-0" />
                        <span class="text-slate-400">Las contraseñas coinciden</span>
                      {/if}
                    </div>
                  </div>
                </div>
              {/if}

              <!-- Acciones -->
              <div class="flex justify-end gap-3 pt-4 border-t border-slate-100">
                <Button
                  type="button"
                  variant="outline"
                  class="border-slate-200 hover:bg-slate-50"
                  onclick={() => {
                    passwordActual = '';
                    passwordNueva = '';
                    passwordConfirmar = '';
                    errorPassword = '';
                  }}
                >
                  Limpiar
                </Button>
                <Button
                  type="submit"
                  disabled={cambiandoPassword || !passwordValido || !passwordActual}
                  class="gap-2 bg-primary hover:bg-primary/90 text-white shadow-sm"
                >
                  {#if cambiandoPassword}
                    <Loader2 class="size-4 animate-spin" /> Cambiando…
                  {:else}
                    <KeyRound class="size-4" /> Cambiar contraseña
                  {/if}
                </Button>
              </div>
            </form>
          </div>
        </div>

        <!-- Card informativa -->
        <div class="rounded-2xl border border-slate-200 bg-white shadow-sm p-5 flex items-start gap-4">
          <div class="flex items-center justify-center size-10 rounded-lg bg-amber-50 shrink-0">
            <ShieldCheck class="size-5 text-amber-600" />
          </div>
          <div>
            <h4 class="text-sm font-bold text-slate-800">Consejos de seguridad</h4>
            <ul class="text-xs text-slate-500 mt-2 space-y-1 list-disc pl-4">
              <li>No uses la misma contraseña en otros servicios.</li>
              <li>Cambia tu contraseña cada 3 o 6 meses.</li>
              <li>Nunca compartas tu contraseña con nadie, ni por mensaje.</li>
              <li>Si sospechas que alguien la conoce, cámbiala de inmediato.</li>
            </ul>
          </div>
        </div>
      </div>
    {/if}
  {/if}
</div>

<!-- ============================================================
     MODAL: CAMBIAR FOTO
     ============================================================ -->
<Dialog.Root bind:open={mostrarModalFoto}>
  <Dialog.Content class="sm:max-w-110">
    <Dialog.Header>
      <Dialog.Title class="font-bold">Foto de perfil</Dialog.Title>
      <Dialog.Description>
        Pega la URL de una imagen para usarla como foto de perfil.
      </Dialog.Description>
    </Dialog.Header>

    <div class="flex flex-col gap-4">

      <!-- Preview -->
      <div class="flex flex-col items-center gap-3 py-4">
        <div class="size-24 rounded-full bg-white p-1 shadow-md ring-2 ring-slate-100">
          <div class="size-full rounded-full overflow-hidden
                      bg-linear-to-br from-primary to-primary/70
                      flex items-center justify-center text-white font-bold text-2xl">
            {#if urlFotoInput || fotoPreview}
              <img
                src={urlFotoInput || fotoPreview || ''}
                alt="Preview"
                class="size-full object-cover"
                onerror={() => (urlFotoInput = '')}
              />
            {:else}
              {iniciales}
            {/if}
          </div>
        </div>
        <p class="text-[10px] text-slate-400 uppercase tracking-wider">Vista previa</p>
      </div>

      <!-- Input URL -->
      <div class="grid gap-1.5">
        <Label for="url-foto" class="text-xs font-medium text-slate-600">
          URL de la imagen
        </Label>
        <Input
          id="url-foto"
          bind:value={urlFotoInput}
          placeholder="https://ejemplo.com/mi-foto.jpg"
          class="bg-white border-slate-200"
        />
        <p class="text-[10px] text-slate-400">
          Formatos soportados: JPG, PNG, WEBP. Tamaño recomendado: 400x400px.
        </p>
      </div>

      <Alert.Root class="border-blue-200 bg-blue-50/60">
        <Info class="size-4 text-blue-600" />
        <Alert.Title class="text-blue-800 text-xs">
          Nota: subida de archivos
        </Alert.Title>
        <Alert.Description class="text-blue-700 text-[11px]">
          La subida de archivos desde tu dispositivo estará disponible pronto.
          Por ahora puedes usar una URL externa.
        </Alert.Description>
      </Alert.Root>
    </div>

    <Dialog.Footer class="flex-col-reverse sm:flex-row gap-2">
      {#if fotoPreview}
        <Button
          variant="outline"
          class="gap-2 border-rose-200 text-rose-600 hover:bg-rose-50"
          onclick={quitarFoto}
        >
          <Trash2 class="size-4" /> Quitar foto
        </Button>
      {/if}
      <Dialog.Close type="button" class={buttonVariants({ variant: 'outline' })}>
        Cancelar
      </Dialog.Close>
      <Button
        onclick={aplicarFotoUrl}
        disabled={!urlFotoInput.trim()}
        class="gap-2"
      >
        <CheckCircle2 class="size-4" /> Aplicar
      </Button>
    </Dialog.Footer>
  </Dialog.Content>
</Dialog.Root>

<!-- ============================================================
     DIALOG: ÉXITO DATOS
     ============================================================ -->
<Dialog.Root bind:open={dialogSuccessDatos}>
  <Dialog.Content class="sm:max-w-106.25" showCloseButton={false}>
    <div class="flex flex-col items-center text-center gap-4 py-2">
      <div class="rounded-full bg-emerald-100 p-3">
        <CheckCircle2 class="size-10 text-emerald-600" />
      </div>
      <Dialog.Header class="items-center text-center">
        <Dialog.Title class="text-lg font-bold">Perfil actualizado</Dialog.Title>
        <Dialog.Description class="text-sm text-muted-foreground">
          Tus datos se guardaron correctamente.
        </Dialog.Description>
      </Dialog.Header>
      <Dialog.Footer class="w-full sm:justify-center">
        <Button onclick={() => (dialogSuccessDatos = false)} class="px-6">
          Aceptar
        </Button>
      </Dialog.Footer>
    </div>
  </Dialog.Content>
</Dialog.Root>

<!-- ============================================================
     DIALOG: ERROR DATOS
     ============================================================ -->
<Dialog.Root bind:open={dialogErrorDatos}>
  <Dialog.Content class="sm:max-w-106.25" showCloseButton={false}>
    <div class="flex flex-col items-center text-center gap-4 py-2">
      <div class="rounded-full bg-destructive/10 p-3">
        <XCircle class="size-10 text-destructive" />
      </div>
      <Dialog.Header class="items-center text-center">
        <Dialog.Title class="text-lg font-bold">No se pudo actualizar</Dialog.Title>
        <Dialog.Description class="text-sm text-muted-foreground">
          {mensajeErrorDatos}
        </Dialog.Description>
      </Dialog.Header>
      <Dialog.Footer class="w-full flex-col-reverse sm:flex-row sm:justify-center gap-2">
        <Button
          variant="outline"
          onclick={() => (dialogErrorDatos = false)}
          class="w-full sm:w-auto px-6"
        >
          Cerrar
        </Button>
        <Button onclick={reintentarDatos} class="w-full sm:w-auto px-6">Reintentar</Button>
      </Dialog.Footer>
    </div>
  </Dialog.Content>
</Dialog.Root>

<!-- ============================================================
     DIALOG: ÉXITO CONTRASEÑA
     ============================================================ -->
<Dialog.Root bind:open={dialogSuccessPassword}>
  <Dialog.Content class="sm:max-w-106.25" showCloseButton={false}>
    <div class="flex flex-col items-center text-center gap-4 py-2">
      <div class="rounded-full bg-emerald-100 p-3">
        <CheckCircle2 class="size-10 text-emerald-600" />
      </div>
      <Dialog.Header class="items-center text-center">
        <Dialog.Title class="text-lg font-bold">Contraseña actualizada</Dialog.Title>
        <Dialog.Description class="text-sm text-muted-foreground">
          Tu contraseña se cambió correctamente. Úsala la próxima vez que inicies sesión.
        </Dialog.Description>
      </Dialog.Header>
      <Dialog.Footer class="w-full sm:justify-center">
        <Button onclick={() => (dialogSuccessPassword = false)} class="px-6">
          Entendido
        </Button>
      </Dialog.Footer>
    </div>
  </Dialog.Content>
</Dialog.Root>

<!-- ============================================================
     DIALOG: ERROR CONTRASEÑA
     ============================================================ -->
<Dialog.Root bind:open={dialogErrorPassword}>
  <Dialog.Content class="sm:max-w-106.25" showCloseButton={false}>
    <div class="flex flex-col items-center text-center gap-4 py-2">
      <div class="rounded-full bg-destructive/10 p-3">
        <XCircle class="size-10 text-destructive" />
      </div>
      <Dialog.Header class="items-center text-center">
        <Dialog.Title class="text-lg font-bold">No se pudo cambiar</Dialog.Title>
        <Dialog.Description class="text-sm text-muted-foreground">
          {mensajeErrorPassword}
        </Dialog.Description>
      </Dialog.Header>
      <Dialog.Footer class="w-full sm:flex-row sm:justify-center gap-2">
        <Button
          variant="outline"
          onclick={() => (dialogErrorPassword = false)}
          class="w-full sm:w-auto px-6"
        >
          Cerrar
        </Button>
      </Dialog.Footer>
    </div>
  </Dialog.Content>
</Dialog.Root>