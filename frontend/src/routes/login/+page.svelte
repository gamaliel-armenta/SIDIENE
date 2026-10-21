<script lang="ts">
  import { page } from '$app/stores';
  import { goto } from '$app/navigation';
  import { Button } from '$lib/components/ui/button/index.js';
  import { Input } from '$lib/components/ui/input/index.js';
  import { Label } from '$lib/components/ui/label/index.js';
  import * as Alert from '$lib/components/ui/alert/index.js';
  import { User, Key, Loader2, LogIn, AlertTriangle, CheckCircle2 } from '@lucide/svelte/icons';
  import { auth } from '../../lib/stores/auth.ts';
  import { authApi } from '../../lib/api/endpoints.ts';
  import { ApiError } from '../../lib/api/errors.ts';

  const destino = $derived($page.url.searchParams.get('redirect') ?? '/dashboard');

  let curp = $state('');
  let password = $state('');
  let error = $state('');
  let exito = $state('');
  let cargando = $state(false);

  type LoginResponse = {
    success: boolean;
    message?: string;
    data: {
      requiere2FA?: boolean;
      curp: string;
      token: string;
      rol: string;
      nombreCompleto: string;
    };
  };

  async function handleSubmit(event: SubmitEvent) {
    event.preventDefault();
    error = '';
    exito = '';
    cargando = true;

    try {
      const response = (await authApi.login(
        curp.toUpperCase().trim(),
        password
      )) as LoginResponse;

      if (!response.success) {
        error = response.message ?? 'Credenciales inválidas';
        return;
      }

      if (response.data?.requiere2FA) {
        exito = 'Código enviado. Redirigiendo a verificación…';
        setTimeout(() => {
          goto(`/2fa?curp=${response.data.curp}&redirect=${encodeURIComponent(destino)}`);
        }, 800);
        return;
      }

      auth.guardar({
        token: response.data.token,
        curp: response.data.curp,
        rol: response.data.rol,
        nombre: response.data.nombreCompleto,
      });

      exito = 'Acceso correcto. Redirigiendo…';
      setTimeout(() => goto(destino), 600);
    } catch (err) {
      if (err instanceof ApiError) {
        error =
          err.status === 0
            ? 'No se pudo conectar con el servidor'
            : (err.message ?? 'Hay problemas que resolver, intente más tarde');
      } else {
        error = 'Error inesperado al iniciar sesión';
      }
    } finally {
      cargando = false;
    }
  }
</script>

<main
  class="min-h-screen w-full flex items-center justify-end bg-linear-to-br from-[#891547] to-[#c26444] p-4 md:p-12 relative overflow-hidden font-sans"
>
  <div
    class="absolute inset-0 opacity-15 bg-cover bg-center pointer-events-none"
    style="background-image: url('escuelaBg.png');"
  ></div>

  <div class="w-full max-w-6xl mx-auto grid grid-cols-1 lg:grid-cols-12 gap-8 items-center z-10">
    <!-- Lado izquierdo: marca -->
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

    <!-- Lado derecho: formulario -->
    <div class="lg:col-span-6 flex justify-center lg:justify-end">
      <form onsubmit={handleSubmit} class="w-full max-w-md">
        <div class="w-full rounded-2xl border border-slate-200 bg-white shadow-lg overflow-hidden">

          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 bg-slate-50/50">
            <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
              <LogIn class="size-4 text-primary" />
            </div>
            <div class="flex-1">
              <h2 class="text-sm font-bold text-slate-800">Iniciar sesión</h2>
              <p class="text-[11px] text-slate-500">Acceso al sistema SIDIENE</p>
            </div>
          </div>

          <div class="p-6 flex flex-col gap-5">
            <p class="text-xs text-slate-500 leading-relaxed text-center">
              Para tener acceso a este sistema tiene que ser registrado en el proyecto
              <b class="text-slate-700">SIDIENE</b> por su administrador.
            </p>

            {#if error}
              <Alert.Root variant="destructive">
                <AlertTriangle class="size-4" />
                <Alert.Title>No se pudo iniciar sesión</Alert.Title>
                <Alert.Description>{error}</Alert.Description>
              </Alert.Root>
            {/if}

            {#if exito}
              <Alert.Root class="border-emerald-200 bg-emerald-50/60">
                <CheckCircle2 class="size-4 text-emerald-600" />
                <Alert.Title class="text-emerald-800">Acceso correcto</Alert.Title>
                <Alert.Description class="text-emerald-700 text-xs">{exito}</Alert.Description>
              </Alert.Root>
            {/if}

            <div class="grid gap-1.5">
              <Label for="curp" class="text-xs font-medium text-slate-600 flex items-center gap-1.5">
                <User class="size-3" /> CURP
              </Label>
              <Input id="curp" bind:value={curp} placeholder="Ej: MEYT181023MSRRETS2"
                maxlength={18} required disabled={cargando}
                class="bg-white border-slate-200 font-mono uppercase focus-visible:border-primary" />
              <p class="text-[10px] text-slate-400">{curp.length}/18 caracteres</p>
            </div>

            <div class="grid gap-1.5">
              <Label for="password" class="text-xs font-medium text-slate-600 flex items-center gap-1.5">
                <Key class="size-3" /> Contraseña
              </Label>
              <Input id="password" type="password" bind:value={password} placeholder="Contraseña"
                required disabled={cargando}
                class="bg-white border-slate-200 focus-visible:border-primary" />
            </div>

            <div class="flex justify-end">
              <a href="/recuperar" class="text-xs text-primary hover:underline font-medium">
                ¿Olvidaste tu contraseña?
              </a>
            </div>
          </div>

          <div class="px-6 py-4 border-t border-slate-100 bg-slate-50/50 flex flex-col items-center gap-3">
            <Button type="submit" disabled={cargando}
              class="w-full gap-2 bg-primary hover:bg-primary/90 text-white">
              {#if cargando}
                <Loader2 class="size-4 animate-spin" /> Iniciando sesión…
              {:else}
                <LogIn class="size-4" /> Iniciar sesión
              {/if}
            </Button>
            <p class="text-[10px] text-slate-400">Versión 1.2026.04.27</p>
          </div>

        </div>
      </form>
    </div>
  </div>
</main>