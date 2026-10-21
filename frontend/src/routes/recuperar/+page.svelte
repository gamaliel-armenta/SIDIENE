<script lang="ts">
  import { goto } from '$app/navigation';
  import { Button } from '$lib/components/ui/button/index.js';
  import { Input } from '$lib/components/ui/input/index.js';
  import { Label } from '$lib/components/ui/label/index.js';
  import * as Alert from '$lib/components/ui/alert/index.js';
  import {
    Mail, Loader2, KeyRound, AlertTriangle, CheckCircle2,
    ArrowLeft, Send, ShieldCheck, Key,
  } from '@lucide/svelte/icons';
  import { authApi } from '../../lib/api/endpoints.ts';
  import { ApiError } from '../../lib/api/errors.ts';

  let paso = $state<1 | 2>(1);
  let correo = $state('');
  let codigo = $state('');
  let nuevaPassword = $state('');
  let confirmarPassword = $state('');

  let cargando = $state(false);
  let error = $state('');
  let exito = $state('');

  const emailValido = $derived(/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(correo));
  const passwordsCoinciden = $derived(
    nuevaPassword.length > 0 && nuevaPassword === confirmarPassword
  );
  const passwordValida = $derived(
    nuevaPassword.length >= 8 &&
    /[A-Z]/.test(nuevaPassword) &&
    /[a-z]/.test(nuevaPassword) &&
    /\d/.test(nuevaPassword)
  );

  async function solicitarCodigo(e: SubmitEvent) {
    e.preventDefault();
    error = '';
    exito = '';

    if (!emailValido) {
      error = 'Ingresa un correo electrónico válido';
      return;
    }

    cargando = true;
    try {
      const res = await authApi.solicitarRecuperacion(correo.toLowerCase().trim());
      if (!res.success) {
        error = res.message ?? 'No se pudo enviar el código';
        return;
      }
      paso = 2;
      exito = `Enviamos un código de verificación a ${correo}. Revisa tu bandeja de entrada.`;
    } catch (err) {
      error = err instanceof ApiError ? err.message : 'Error inesperado al solicitar el código';
    } finally {
      cargando = false;
    }
  }

  async function cambiarPassword(e: SubmitEvent) {
    e.preventDefault();
    error = '';
    exito = '';

    if (!codigo.trim() || codigo.length < 6) {
      error = 'El código debe tener al menos 6 caracteres';
      return;
    }
    if (!passwordValida) {
      error = 'La contraseña debe tener mínimo 8 caracteres, con mayúscula, minúscula y número';
      return;
    }
    if (!passwordsCoinciden) {
      error = 'Las contraseñas no coinciden';
      return;
    }

    cargando = true;
    try {
      const res = await authApi.confirmarRecuperacion({
        correo: correo.toLowerCase().trim(),
        codigo: codigo.trim(),
        nuevaPassword,
      });
      if (!res.success) {
        error = res.message ?? 'Código inválido o expirado';
        return;
      }
      exito = 'Contraseña actualizada. Redirigiendo al inicio de sesión…';
      setTimeout(() => goto('/login'), 1500);
    } catch (err) {
      error = err instanceof ApiError ? err.message : 'Error inesperado al actualizar la contraseña';
    } finally {
      cargando = false;
    }
  }

  function volver() {
    error = '';
    exito = '';
    if (paso === 2) {
      paso = 1;
      codigo = '';
    } else {
      goto('/login');
    }
  }
</script>

<main
  class="min-h-screen w-full flex items-center justify-end bg-gradient-to-br from-[#891547] to-[#c26444] p-4 md:p-12 relative overflow-hidden font-sans"
>
  <div class="absolute inset-0 opacity-15 bg-cover bg-center pointer-events-none"
    style="background-image: url('escuelaBg.png');"></div>

  <div class="w-full max-w-6xl mx-auto grid grid-cols-1 lg:grid-cols-12 gap-8 items-center z-10">
    <div class="lg:col-span-6 text-white space-y-8 flex flex-col justify-center">
      <div class="flex items-center space-x-6">
        <div class="border-r border-white/30 pr-6 h-16 flex items-center">
          <img src="gobSonora.svg" alt="Gobierno de Sonora"
            class="h-12 object-contain brightness-0 invert" />
        </div>
        <div class="text-xs uppercase tracking-wider opacity-90 leading-tight">
          <span class="font-bold block">Escuela Secundaria Técnica No. 56</span>
          <span class="block">CCT 26DST0056s</span>
          <span class="font-medium block">Prof. José Luis Osuna Villa</span>
        </div>
        <div class="flex items-center space-x-3">
          <img src="tec56.svg" alt="Escuela Secundaria 56"
            class="h-14 object-contain brightness-0 invert" />
        </div>
      </div>
      <h1 class="text-3xl md:text-4xl font-bold tracking-wide leading-tight max-w-xl">
        Sistema de Digitalización de Incidencias y Expedientes para la Nueva Escuela
      </h1>
    </div>

    <div class="lg:col-span-6 flex justify-center lg:justify-end">
      <form onsubmit={paso === 1 ? solicitarCodigo : cambiarPassword} class="w-full max-w-md">
        <div class="w-full rounded-2xl border border-slate-200 bg-white shadow-lg overflow-hidden">

          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 bg-slate-50/50">
            <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
              <KeyRound class="size-4 text-primary" />
            </div>
            <div class="flex-1">
              <h3 class="text-sm font-bold text-slate-800">
                {paso === 1 ? 'Recuperar contraseña' : 'Verificar código'}
              </h3>
              <p class="text-[11px] text-slate-500">
                {paso === 1
                  ? 'Te enviaremos un código a tu correo'
                  : 'Ingresa el código y tu nueva contraseña'}
              </p>
            </div>
            <span class="text-[10px] font-semibold uppercase tracking-wider
                         px-2.5 py-1 rounded-full bg-primary/10 text-primary">
              Paso {paso}/2
            </span>
          </div>

          <div class="p-6 flex flex-col gap-5">
            {#if error}
              <Alert.Root variant="destructive">
                <AlertTriangle class="size-4" />
                <Alert.Title>Revisa los datos</Alert.Title>
                <Alert.Description>{error}</Alert.Description>
              </Alert.Root>
            {/if}

            {#if exito}
              <Alert.Root class="border-emerald-200 bg-emerald-50/60">
                <CheckCircle2 class="size-4 text-emerald-600" />
                <Alert.Title class="text-emerald-800">Listo</Alert.Title>
                <Alert.Description class="text-emerald-700 text-xs">{exito}</Alert.Description>
              </Alert.Root>
            {/if}

            {#if paso === 1}
              <p class="text-xs text-slate-500 leading-relaxed">
                Ingresa el correo institucional con el que fuiste registrado.
                Te enviaremos un código de verificación para restablecer tu contraseña.
              </p>

              <div class="grid gap-1.5">
                <Label for="correo" class="text-xs font-medium text-slate-600 flex items-center gap-1.5">
                  <Mail class="size-3" /> Correo institucional
                </Label>
                <Input id="correo" type="email" bind:value={correo}
                  placeholder="usuario@ejemplo.com" required disabled={cargando}
                  class="bg-white border-slate-200 focus-visible:border-primary" />
              </div>
            {:else}
              <div class="grid gap-1.5">
                <Label for="codigo" class="text-xs font-medium text-slate-600 flex items-center gap-1.5">
                  <ShieldCheck class="size-3" /> Código de verificación
                </Label>
                <Input id="codigo" bind:value={codigo} placeholder="Ej: 123456"
                  maxlength={8} required disabled={cargando}
                  class="bg-white border-slate-200 font-mono tracking-widest text-center text-lg focus-visible:border-primary" />
              </div>

              <div class="grid gap-1.5">
                <Label for="nuevaPassword" class="text-xs font-medium text-slate-600 flex items-center gap-1.5">
                  <Key class="size-3" /> Nueva contraseña
                </Label>
                <Input id="nuevaPassword" type="password" bind:value={nuevaPassword}
                  placeholder="Mínimo 8 caracteres" required disabled={cargando}
                  class="bg-white border-slate-200 focus-visible:border-primary" />
              </div>

              <div class="grid gap-1.5">
                <Label for="confirmarPassword" class="text-xs font-medium text-slate-600 flex items-center gap-1.5">
                  <Key class="size-3" /> Confirmar contraseña
                </Label>
                <Input id="confirmarPassword" type="password" bind:value={confirmarPassword}
                  placeholder="Repite la contraseña" required disabled={cargando}
                  class="bg-white border-slate-200 focus-visible:border-primary" />
                {#if confirmarPassword && !passwordsCoinciden}
                  <p class="text-[10px] text-destructive">Las contraseñas no coinciden</p>
                {/if}
              </div>

              <p class="text-[10px] text-slate-400 leading-relaxed">
                Mínimo 8 caracteres, con al menos una mayúscula, una minúscula y un número.
              </p>
            {/if}
          </div>

          <div class="px-6 py-4 border-t border-slate-100 bg-slate-50/50 flex flex-col gap-3">
            <div class="flex gap-2">
              <Button type="button" variant="outline" onclick={volver} disabled={cargando}
                class="border-slate-200 hover:bg-slate-50 gap-2">
                <ArrowLeft class="size-4" />
                {paso === 1 ? 'Regresar' : 'Atrás'}
              </Button>

              <Button type="submit" disabled={cargando}
                class="flex-1 gap-2 bg-primary hover:bg-primary/90 text-white">
                {#if cargando}
                  <Loader2 class="size-4 animate-spin" />
                  {paso === 1 ? 'Enviando…' : 'Actualizando…'}
                {:else if paso === 1}
                  <Send class="size-4" /> Enviar código
                {:else}
                  <CheckCircle2 class="size-4" /> Cambiar contraseña
                {/if}
              </Button>
            </div>
            <p class="text-[10px] text-slate-400 text-center">Versión 1.2026.04.27</p>
          </div>

        </div>
      </form>
    </div>
  </div>
</main>