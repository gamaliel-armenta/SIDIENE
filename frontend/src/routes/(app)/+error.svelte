<script lang="ts">
  import { page } from '$app/stores';
  import { Button } from '$lib/components/ui/button/index.js';
  import {
    Home, ArrowLeft, AlertTriangle, ShieldOff, Clock, ServerCrash,
    Search, Ban, WifiOff, FileQuestion, UserX, Lock,
  } from '@lucide/svelte/icons';

  // --- Mapa de errores: cada status tiene su configuración ---
  type ErrorConfig = {
    titulo: string;
    descripcion: string;
    color: 'primary' | 'amber' | 'red' | 'gray';
    icono: 'alert' | 'shield' | 'clock' | 'server' | 'search' | 'ban' | 'wifi' | 'file' | 'user' | 'lock';
    acciones?: { label: string; href?: string; onclick?: () => void; variant?: 'default' | 'outline' }[];
  };

  const ERRORES: Record<number, ErrorConfig> = {
    // --- 4xx Cliente ---
    400: {
      titulo: 'Solicitud incorrecta',
      descripcion: 'La solicitud tiene datos inválidos o mal formados. Verifica la información e intenta de nuevo.',
      color: 'amber',
      icono: 'alert',
    },
    401: {
      titulo: 'No autenticado',
      descripcion: 'Necesitas iniciar sesión para acceder a esta página.',
      color: 'amber',
      icono: 'lock',
      acciones: [{ label: 'Iniciar sesión', href: '/login' }],
    },
    403: {
      titulo: 'Acceso denegado',
      descripcion: 'No tienes los permisos necesarios para ver este contenido. Contacta a tu administrador si crees que es un error.',
      color: 'red',
      icono: 'shield',
    },
    404: {
      titulo: 'Página no encontrada',
      descripcion: 'La página que buscas no existe, fue movida o el enlace está roto.',
      color: 'primary',
      icono: 'search',
    },
    405: {
      titulo: 'Método no permitido',
      descripcion: 'El método HTTP usado no está permitido para esta ruta.',
      color: 'amber',
      icono: 'ban',
    },
    408: {
      titulo: 'Tiempo de espera agotado',
      descripcion: 'La solicitud tardó demasiado. Verifica tu conexión e intenta de nuevo.',
      color: 'amber',
      icono: 'clock',
    },
    409: {
      titulo: 'Conflicto',
      descripcion: 'Hay un conflicto con el estado actual del recurso. Puede que ya exista o esté siendo editado.',
      color: 'amber',
      icono: 'alert',
    },
    410: {
      titulo: 'Recurso eliminado',
      descripcion: 'Este recurso fue eliminado permanentemente y ya no está disponible.',
      color: 'gray',
      icono: 'file',
    },
    413: {
      titulo: 'Archivo demasiado grande',
      descripcion: 'El archivo que intentas subir excede el tamaño permitido.',
      color: 'amber',
      icono: 'file',
    },
    422: {
      titulo: 'Datos no procesables',
      descripcion: 'Los datos enviados no pudieron ser procesados. Revisa el formulario e intenta de nuevo.',
      color: 'amber',
      icono: 'alert',
    },
    429: {
      titulo: 'Demasiadas solicitudes',
      descripcion: 'Has hecho demasiadas peticiones en poco tiempo. Espera unos minutos e intenta de nuevo.',
      color: 'amber',
      icono: 'clock',
    },

    // --- 5xx Servidor ---
    500: {
      titulo: 'Error interno del servidor',
      descripcion: 'Algo falló de nuestro lado. Estamos trabajando para resolverlo. Intenta de nuevo en unos minutos.',
      color: 'red',
      icono: 'server',
    },
    501: {
      titulo: 'No implementado',
      descripcion: 'Esta funcionalidad aún no está disponible. Vuelve pronto.',
      color: 'gray',
      icono: 'server',
    },
    502: {
      titulo: 'Puerta de enlace incorrecta',
      descripcion: 'El servidor recibió una respuesta inválida de un servicio interno.',
      color: 'red',
      icono: 'server',
    },
    503: {
      titulo: 'Servicio no disponible',
      descripcion: 'El sistema está en mantenimiento o temporalmente fuera de línea. Vuelve en unos minutos.',
      color: 'amber',
      icono: 'clock',
    },
    504: {
      titulo: 'Tiempo de espera de puerta de enlace',
      descripcion: 'El servidor no recibió respuesta a tiempo de un servicio interno.',
      color: 'red',
      icono: 'clock',
    },
  };

  // --- Config por defecto si el código no está mapeado ---
  const configDefault = (status: number): ErrorConfig => ({
    titulo: `Error ${status}`,
    descripcion: $page.error?.message ?? 'Ocurrió un error inesperado.',
    color: 'gray',
    icono: 'alert',
  });

  const config = $derived(ERRORES[$page.status] ?? configDefault($page.status));

  // --- Clases de color según config ---
  const colores = {
    primary: { bg: 'bg-primary/10', texto: 'text-primary' },
    amber:   { bg: 'bg-amber-100', texto: 'text-amber-600' },
    red:     { bg: 'bg-red-100',   texto: 'text-red-600' },
    gray:    { bg: 'bg-gray-100',  texto: 'text-gray-500' },
  };
  const c = $derived(colores[config.color]);

  // --- Render de icono ---
  function renderIcono() {
    const cls = `size-10 ${c.texto}`;
    switch (config.icono) {
      case 'shield': return ShieldOff;
      case 'clock':  return Clock;
      case 'server': return ServerCrash;
      case 'search': return Search;
      case 'ban':    return Ban;
      case 'wifi':   return WifiOff;
      case 'file':   return FileQuestion;
      case 'user':   return UserX;
      case 'lock':   return Lock;
      default:       return AlertTriangle;
    }
  }

  const Icono = $derived(renderIcono());

  // --- Detectar dev ---
  const esDev = import.meta.env.DEV;
</script>

<div class="w-full max-w-3xl mx-auto p-4 flex flex-col items-center justify-center min-h-[60vh] gap-6 text-center">

  <!-- Número gigante -->
  <div class="text-[120px] md:text-[160px] font-bold leading-none
              text-primary/15 select-none pointer-events-none">
    {$page.status}
  </div>

  <!-- Icono -->
  <div class="rounded-full {c.bg} p-4 -mt-16 md:-mt-24">
    <Icono class="size-10 {c.texto}" />
  </div>

  <!-- Título y descripción -->
  <div class="space-y-2">
    <h1 class="text-2xl font-bold text-primary">{config.titulo}</h1>
    <p class="text-sm text-muted-foreground max-w-md mx-auto leading-relaxed">
      {config.descripcion}
    </p>
  </div>

  <!-- Acciones específicas del error (si las hay) -->
  {#if config.acciones && config.acciones.length > 0}
    <div class="flex flex-wrap gap-3 justify-center mt-2">
      {#each config.acciones as acc}
        <Button
          variant={acc.variant ?? 'default'}
          href={acc.href}
          onclick={acc.onclick}
          class="px-6"
        >
          {acc.label}
        </Button>
      {/each}
    </div>
  {/if}

  <!-- Acciones por defecto -->
  <div class="flex flex-wrap gap-3 justify-center mt-2">
    <Button
      variant="outline"
      class="border-primary text-primary hover:bg-red-50 gap-2 px-6"
      onclick={() => history.back()}
    >
      <ArrowLeft class="size-4" /> Regresar
    </Button>
    <Button class="gap-2 px-6" href="/dashboard">
      <Home class="size-4" /> Ir al inicio
    </Button>
  </div>

  <!-- Detalle técnico en dev -->
  {#if esDev && $page.error?.message}
    <details class="mt-6 w-full text-left max-w-lg">
      <summary class="text-xs text-muted-foreground cursor-pointer hover:text-primary">
        Detalle técnico (solo visible en desarrollo)
      </summary>
      <pre class="mt-2 text-[11px] bg-gray-50 border rounded p-3 overflow-x-auto
                  text-red-700 whitespace-pre-wrap break-words max-h-60">{JSON.stringify(
        { status: $page.status, message: $page.error.message },
        null,
        2
      )}</pre>
    </details>
  {/if}
</div>