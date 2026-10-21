<script lang="ts">
  import { page } from '$app/stores';
  import { goto } from '$app/navigation';
  import { Button } from '$lib/components/ui/button/index.js';
  import { Input } from '$lib/components/ui/input/index.js';
  import * as Alert from '$lib/components/ui/alert/index.js';
  import {
    ShieldCheck, Loader2, AlertTriangle, CheckCircle2,
    ArrowLeft, Mail, RotateCcw, Clock,
  } from '@lucide/svelte/icons';
  import { auth } from '../../lib/stores/auth.ts';
  import { authApi } from '../../lib/api/endpoints.ts';
  import { ApiError } from '../../lib/api/errors.ts';

  const curp = $derived($page.url.searchParams.get('curp') ?? '');
  const destino = $derived($page.url.searchParams.get('redirect') ?? '/dashboard');

  let codigo = $state('');
  let error = $state('');
  let exito = $state('');
  let cargando = $state(false);
  let reenviando = $state(false);

  let segundosRestantes = $state(30);
  let timerId: ReturnType<typeof setInterval> | null = null;

  const codigoCompleto = $derived(codigo.trim().length >= 6);
  const puedeReenviar = $derived(segundosRestantes === 0 && !reenviando);

  function iniciarContador(seg = 30) {
    segundosRestantes = seg;
    if (timerId) clearInterval(timerId);
    timerId = setInterval(() => {
      segundosRestantes--;
      if (segundosRestantes <= 0) {
        if (timerId) clearInterval(timerId);
        timerId = null;
      }
    }, 1000);
  }

  $effect(() => {
    iniciarContador(30);
    return () => {
      if (timerId) clearInterval(timerId);
    };
  });

  async function handleSubmit(e: SubmitEvent) {
    e.preventDefault();
    error = '';
    exito = '';

    if (!codigoCompleto) {
      error = 'Ingresa el código completo de 6 dígitos';
      return;
    }

    cargando = true;
    try {
      const res = await authApi.verificar2FA(curp, codigo.trim());
      if (!res.success) {
        error = res.message ?? 'Código inválido o expirado';
        return;
      }

      auth.guardar({
        token: res.data.token,
        curp: res.data.curp,
        rol: res.data.rol,
        nombre: res.data.nombreCompleto,
      });

      exito = 'Verificación correcta. Redirigiendo…';
      setTimeout(() => goto(destino), 800);
    } catch (err) {
      error = err instanceof ApiError ? err.message : 'Error inesperado al verificar el código';
    } finally {
      cargando = false;
    }
  }

  async function reenviarCodigo() {
    if (!puedeReenviar) return;
    error = '';
    exito = '';
    reenviando = true;

    try {
      const res = await authApi.reenviar2FA(curp);
      if (!res.success) {
        error = res.message ?? 'No se pudo reenviar el código';
        return;
      }
      exito = 'Nuevo código enviado a tu correo';
      iniciarContador(30);
    } catch (err) {
      error = err instanceof ApiError ? err.message : 'Error inesperado al reenviar el código';
    } finally {
      reenviando = false;
    }
  }

  function regresar() {
    goto('/login');
  }
</script>

<main
  class="min-h-screen w-full flex items-center justify-end bg-linear-to-br from-[#891547] to-[#c26444] p-4 md:p-12 relative overflow-hidden font-sans"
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
      <form onsubmit={handleSubmit} class="w-full max-w-md">
        <div class="w-full rounded-2xl border border-slate-200 bg-white shadow-lg overflow-hidden">

          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 bg-slate-50/50">
            <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
              <ShieldCheck class="size-4 text-primary" />
            </div>
            <div class="flex-1">
              <h3 class="text-sm font-bold text-slate-800">Verificación en 2 pasos</h3>
              <p class="text-[11px] text-slate-500">Confirma tu identidad para continuar</p>
            </div>
            <span class="text-[10px] font-semibold uppercase tracking-wider
                         px-2.5 py-1 rounded-full bg-primary/10 text-primary">
              2FA
            </span>
          </div>

          <div class="p-6 flex flex-col gap-5">
            <p class="text-xs text-slate-500 leading-relaxed text-center">
              Enviamos un código de 6 dígitos al correo registrado
              {#if curp}<b class="text-slate-700 font-mono">{curp}</b>{/if}.
              Ingrésalo para completar tu inicio de sesión.
            </p>

            {#if error}
              <Alert.Root variant="destructive">
                <AlertTriangle class="size-4" />
                <Alert.Title>No se pudo verificar</Alert.Title>
                <Alert.Description>{error}</Alert.Description>
              </Alert.Root>
            {/if}

            {#if exito}
              <Alert.Root class="border-emerald-200 bg-emerald-50/60">
                <CheckCircle2 class="size-4 text-emerald-600" />
                <Alert.Title class="text-emerald-800">Verificación correcta</Alert.Title>
                <Alert.Description class="text-emerald-700 text-xs">{exito}</Alert.Description>
              </Alert.Root>
            {/if}

            <div class="grid gap-1.5">
              <label for="codigo" class="text-xs font-medium text-slate-600 flex items-center justify-center gap-1.5">
                <Mail class="size-3" /> Código de verificación
              </label>
              <Input id="codigo" bind:value={codigo} placeholder="000000"
                maxlength={6} inputmode="numeric" pattern="[0-9]*"
                autocomplete="one-time-code" required disabled={cargando}
                class="bg-white border-slate-200 font-mono tracking-[0.5em] text-center text-2xl h-14 focus-visible:border-primary" />
            </div>

            <div class="flex flex-col items-center gap-2">
              {#if puedeReenviar}
                <button type="button" onclick={reenviarCodigo} disabled={reenviando}
                  class="text-xs text-primary hover:underline font-medium inline-flex items-center gap-1.5 disabled:opacity-50">
                  {#if reenviando}
                    <Loader2 class="size-3 animate-spin" /> Reenviando…
                  {:else}
                    <RotateCcw class="size-3" /> Reenviar código
                  {/if}
                </button>
              {:else}
                <p class="text-xs text-slate-400 inline-flex items-center gap-1.5">
                  <Clock class="size-3" />
                  Podrás reenviar en {segundosRestantes}s
                </p>
              {/if}
            </div>
          </div>

          <div class="px-6 py-4 border-t border-slate-100 bg-slate-50/50 flex flex-col gap-3">
            <div class="flex gap-2">
              <Button type="button" variant="outline" onclick={regresar} disabled={cargando}
                class="border-slate-200 hover:bg-slate-50 gap-2">
                <ArrowLeft class="size-4" /> Regresar
              </Button>

              <Button type="submit" disabled={cargando || !codigoCompleto}
                class="flex-1 gap-2 bg-primary hover:bg-primary/90 text-white">
                {#if cargando}
                  <Loader2 class="size-4 animate-spin" /> Verificando…
                {:else}
                  <ShieldCheck class="size-4" /> Verificar y entrar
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