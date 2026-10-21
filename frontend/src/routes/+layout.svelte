<script lang="ts">
  import { page } from '$app/stores';
  import { goto } from '$app/navigation';
  import { Button } from '$lib/components/ui/button/index.js';
  import * as Dialog from '$lib/components/ui/dialog/index.js';
  import {
    LayoutDashboard, GraduationCap, AlertTriangle, FileCheck,
    Users, HeartHandshake, UserCog, Send, LogOut, Menu, X,
    ChevronRight, ShieldCheck, UserCircle,
  } from '@lucide/svelte/icons';
  import { auth } from '../lib/stores/auth.ts';
  import { ROL_LABELS } from '../lib/utils/personal.ts';
  import '../routes/layout.css';

  let { children } = $props();

  // ============================================================
  // Navegación por secciones
  // ============================================================
  const secciones = [
    {
      label: 'Principal',
      items: [
        { title: 'Dashboard', url: '/dashboard', icon: LayoutDashboard },
      ],
    },
    {
      label: 'Gestión escolar',
      items: [
        { title: 'Estudiantes', url: '/estudiantes', icon: GraduationCap },
        { title: 'Tutores', url: '/tutores', icon: HeartHandshake },
        { title: 'Personal', url: '/personal', icon: UserCog },
      ],
    },
    {
      label: 'Seguimiento',
      items: [
        { title: 'Incidencias', url: '/incidencias', icon: AlertTriangle },
        { title: 'Expedientes', url: '/expedientes', icon: FileCheck },
        { title: 'Canalizaciones', url: '/canalizaciones', icon: Send },
      ],
    },
  ];

  // ============================================================
  // Estado
  // ============================================================
  let sidebarAbierto = $state(false);
  let dialogLogout = $state(false);

  // ============================================================
  // Derivados
  // ============================================================
  const curp = $derived($auth.curp ?? '');
  const nombre = $derived($auth.nombre ?? 'Usuario');
  const rol = $derived($auth.rol);

  const iniciales = $derived(
    nombre
      .split(' ')
      .slice(0, 2)
      .map((p) => p[0] ?? '')
      .join('')
      .toUpperCase() || '?'
  );

  const rutaActual = $derived($page.url.pathname);

  function esActiva(url: string) {
    return rutaActual === url || rutaActual.startsWith(url + '/');
  }

  // ============================================================
  // Logout
  // ============================================================
  function cerrarSesion() {
    auth.logout();
    dialogLogout = false;
    goto('/login');
  }
</script>

<div class="min-h-screen bg-slate-50 flex">

  <!-- ============================================================
       CONTENIDO PRINCIPAL
       ============================================================ -->
  <div class="flex-1 flex flex-col min-w-0">

    <!-- Header móvil -->
    <header class="lg:hidden sticky top-0 z-30 bg-white border-b border-slate-200 px-4 py-3">
      <div class="flex items-center gap-3">
        <button
          type="button"
          onclick={() => (sidebarAbierto = true)}
          class="rounded-lg p-2 hover:bg-slate-100 text-slate-600"
          aria-label="Abrir menú"
        >
          <Menu class="size-5" />
        </button>

        <div class="flex items-center gap-2 flex-1 min-w-0">
          <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10 shrink-0">
            <ShieldCheck class="size-4 text-primary" />
          </div>
          <div class="min-w-0">
            <p class="text-sm font-bold text-slate-800 truncate">SIDIENE</p>
            <p class="text-[10px] text-slate-500 truncate">Esc. Sec. Téc. No. 56</p>
          </div>
        </div>

        <div class="flex items-center justify-center size-8 rounded-full shrink-0
                    bg-linear-to-br from-primary to-primary/70
                    text-white font-bold text-[10px] ring-2 ring-white">
          {iniciales}
        </div>
      </div>
    </header>

    <!-- Contenido de la página -->
    <main class="flex-1">
      {@render children()}
    </main>
  </div>
</div>