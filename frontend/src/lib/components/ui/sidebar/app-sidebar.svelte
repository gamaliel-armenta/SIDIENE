<script lang="ts" module>
  const data = {
    versions: ["1.0.1", "1.1.0-alpha", "2.0.0-beta1"],
    navMain: [
      {
        title: "Inicio",
        items: [
          { title: "Dashboard", url: "/dashboard", icon: "layout-dashboard" },
        ],
      },
      {
        title: "Talento Humano",
        items: [
          { title: "Estudiantes", url: "/estudiantes", icon: "graduation-cap" },
          { title: "Personal", url: "/personal", icon: "users" },
          { title: "Tutores", url: "/tutores", icon: "user-check" },
        ],
      },
      {
        title: "Documentos y formatos",
        items: [
          { title: "Incidencias", url: "/incidencias", icon: "file-text" },
          { title: "Canalizaciones", url: "/canalizaciones", icon: "clipboard-list" },
          { title: "Expedientes", url: "/expedientes", icon: "folder-open" },
        ],
      },
      {
        title: "Ayuda y soporte",
        items: [
          { title: "Mesa de Ayuda", url: "/verificar", icon: "shield-check" },
        ],
      },
    ],
  };
</script>

<script lang="ts">
  import { page } from '$app/stores';
  import SearchForm from './search-form.svelte';
  import VersionSwitcher from './version-switcher.svelte';
  import * as Sidebar from '$lib/components/ui/sidebar/index.js';
  import * as DropdownMenu from '$lib/components/ui/dropdown-menu/index.js';
  import { Badge } from '$lib/components/ui/badge/index.js';
  import {
    LayoutDashboard, GraduationCap, Users, UserCheck,
    FileText, ClipboardList, FolderOpen, ShieldCheck,
    ChevronRight, LogOut, UserCircle, Settings, ChevronDown,
    KeyRound,
  } from '@lucide/svelte/icons';
  import { goto } from '$app/navigation';
  import { auth } from '../../../../lib/stores/auth.ts';
  import type { ComponentProps } from 'svelte';

  let { ref = $bindable(null), ...restProps }: ComponentProps<typeof Sidebar.Root> = $props();

  // ============================================================
  // Datos del usuario
  // ============================================================
  const nombre = $derived($auth.nombre ?? 'Usuario');
  const rol = $derived($auth.rol ?? 'DOCENTE');
  const curp = $derived($auth.curp ?? '');

  const iniciales = $derived.by(() => {
    const partes = nombre.split(' ').filter(Boolean);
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
  // Iconos
  // ============================================================
  const iconMap: Record<string, any> = {
    'layout-dashboard': LayoutDashboard,
    'graduation-cap': GraduationCap,
    'users': Users,
    'user-check': UserCheck,
    'file-text': FileText,
    'clipboard-list': ClipboardList,
    'folder-open': FolderOpen,
    'shield-check': ShieldCheck,
  };

  // ============================================================
  // Estado activo
  // ============================================================
  const currentPath = $derived($page.url.pathname);

  function isActive(url: string) {
    if (url === '/dashboard') return currentPath === url;
    return currentPath.startsWith(url);
  }

  function cerrarSesion() {
    auth.logout();
    goto('/login');
  }
</script>

<Sidebar.Root {...restProps} bind:ref>
  <!-- ============================================================
       HEADER: PERFIL DEL USUARIO
       ============================================================ -->
  <Sidebar.Header class="border-b border-sidebar-border p-3 group-data-[collapsible=icon]:p-2">
    <DropdownMenu.Root>
      <DropdownMenu.Trigger>
        {#snippet child({ props })}
          <button
            {...props}
            class="w-full flex items-center gap-3 rounded-xl px-2 py-2
                   bg-sidebar-accent/40 hover:bg-sidebar-accent
                   transition-all duration-150 text-left
                   group-data-[collapsible=icon]:justify-center
                   group-data-[collapsible=icon]:px-1.5"
          >
            <!-- Avatar -->
            <div class="relative shrink-0">
              <div
                class="flex items-center justify-center size-9 rounded-full
                       bg-gradient-to-br from-primary to-primary/70
                       text-white font-bold text-xs shadow-sm
                       ring-2 ring-sidebar-background"
              >
                {iniciales}
              </div>
              <!-- Indicador online -->
              <span
                class="absolute bottom-0 right-0 size-2.5 rounded-full
                       bg-emerald-500 border-2 border-sidebar-background"
              ></span>
            </div>

            <!-- Nombre + rol -->
            <div class="flex-1 min-w-0 group-data-[collapsible=icon]:hidden">
              <p class="text-sm font-semibold text-sidebar-foreground truncate leading-tight">
                {nombre.split(' ').slice(0, 2).join(' ')}
              </p>
              <p class="text-[10px] uppercase tracking-wider text-muted-foreground truncate mt-0.5 font-medium">
                {rolLabel}
              </p>
            </div>

            <ChevronDown
              class="size-3.5 text-muted-foreground shrink-0 transition-transform
                     group-data-[state=open]:rotate-180
                     group-data-[collapsible=icon]:hidden"
            />
          </button>
        {/snippet}
      </DropdownMenu.Trigger>

      <DropdownMenu.Content align="end" class="w-60">
        <!-- Encabezado del menú -->
        <div class="px-3 py-3 border-b border-slate-100">
          <div class="flex items-center gap-3">
            <div
              class="flex items-center justify-center size-10 shrink-0 rounded-full
                     bg-gradient-to-br from-primary to-primary/70
                     text-white font-bold text-sm"
            >
              {iniciales}
            </div>
            <div class="flex-1 min-w-0">
              <p class="text-sm font-semibold text-slate-800 truncate">{nombre}</p>
              <p class="text-[10px] font-mono text-slate-500 truncate mt-0.5">{curp}</p>
            </div>
          </div>
          <span
            class="inline-flex items-center gap-1 mt-2.5 text-[10px] font-semibold
                   uppercase tracking-wider px-2 py-0.5 rounded-full border {rolColor}"
          >
            {rolLabel}
          </span>
        </div>

        <!-- Opciones -->
        <div class="py-1">
          <DropdownMenu.Item
            class="gap-2.5 cursor-pointer px-3 py-2 rounded-md mx-1
                   data-[highlighted]:bg-primary/5 data-[highlighted]:text-primary"
            onclick={() => goto('/perfil')}
          >
            <UserCircle class="size-4 text-primary" />
            <span class="font-medium">Mi perfil</span>
          </DropdownMenu.Item>

          <DropdownMenu.Item
            class="gap-2.5 cursor-pointer px-3 py-2 rounded-md mx-1
                   data-[highlighted]:bg-primary/5 data-[highlighted]:text-primary"
            onclick={() => goto('/perfil?tab=seguridad')}
          >
            <KeyRound class="size-4 text-slate-500" />
            <span class="font-medium">Cambiar contraseña</span>
          </DropdownMenu.Item>
        </div>

        <DropdownMenu.Separator class="my-1" />

        <div class="py-1">
          <DropdownMenu.Item
            class="gap-2.5 cursor-pointer px-3 py-2 rounded-md mx-1
                   text-destructive
                   data-[highlighted]:bg-destructive/10 data-[highlighted]:text-destructive"
            onclick={cerrarSesion}
          >
            <LogOut class="size-4" />
            <span class="font-medium">Cerrar sesión</span>
          </DropdownMenu.Item>
        </div>
      </DropdownMenu.Content>
    </DropdownMenu.Root>

    <!-- Version + Search (opcional, oculto en mobile si ocupa mucho) -->
    <div class="hidden group-data-[collapsible=icon]:hidden">
      <VersionSwitcher versions={data.versions} defaultVersion={data.versions[0]} />
      <SearchForm />
    </div>
  </Sidebar.Header>

  <!-- ============================================================
       CONTENIDO: NAVEGACIÓN
       ============================================================ -->
  <Sidebar.Content class="px-2 py-3 group-data-[collapsible=icon]:px-1.5">
    {#each data.navMain as group (group.title)}
      <Sidebar.Group class="mb-3">
        <Sidebar.GroupLabel
          class="px-3 pb-1.5 text-[10px] font-bold uppercase tracking-widest
                 text-muted-foreground/70
                 group-data-[collapsible=icon]:px-2 group-data-[collapsible=icon]:pt-2"
        >
          {group.title}
        </Sidebar.GroupLabel>

        <Sidebar.GroupContent>
          <Sidebar.Menu class="gap-0.5">
            {#each group.items as item (item.title)}
              {@const Icon = iconMap[item.icon] ?? ChevronRight}
              {@const activo = isActive(item.url)}

              <Sidebar.MenuItem>
                <Sidebar.MenuButton
                  isActive={activo}
                  class="group/item relative h-9 px-3 rounded-lg
                         text-[13px] font-medium
                         transition-all duration-150
                         hover:bg-sidebar-accent/70
                         group-data-[collapsible=icon]:justify-center
                         group-data-[collapsible=icon]:size-9
                         group-data-[collapsible=icon]:p-0
                         data-[active=true]:bg-primary/10
                         data-[active=true]:text-primary
                         data-[active=true]:font-semibold"
                >
                  {#snippet child({ props })}
                    <a href={item.url} {...props} class="flex items-center gap-2.5 w-full">
                      <!-- Indicador activo a la izquierda -->
                      {#if activo}
                        <span
                          class="absolute left-0 top-1/2 -translate-y-1/2
                                 w-1 h-5 rounded-r-full bg-primary"
                        ></span>
                      {/if}

                      <Icon
                        class="size-4 shrink-0 transition-transform
                               group-hover/item:scale-110
                               {activo ? 'text-primary' : 'text-slate-500'}"
                      />
                      <span class="truncate group-data-[collapsible=icon]:hidden">
                        {item.title}
                      </span>

                      {#if activo}
                        <ChevronRight class="size-3.5 ml-auto text-primary shrink-0
                                              group-data-[collapsible=icon]:hidden" />
                      {/if}
                    </a>
                  {/snippet}
                </Sidebar.MenuButton>
              </Sidebar.MenuItem>
            {/each}
          </Sidebar.Menu>
        </Sidebar.GroupContent>
      </Sidebar.Group>
    {/each}
  </Sidebar.Content>

  <!-- ============================================================
       FOOTER: ACCIONES RÁPIDAS
       ============================================================ -->
  <Sidebar.Footer class="border-t border-sidebar-border p-2 group-data-[collapsible=icon]:p-1.5">
    <Sidebar.Menu class="gap-0.5">
      <Sidebar.MenuItem>
        <Sidebar.MenuButton
          class="h-9 px-3 rounded-lg text-[13px] font-medium
                 hover:bg-sidebar-accent/70
                 group-data-[collapsible=icon]:justify-center
                 group-data-[collapsible=icon]:size-9
                 group-data-[collapsible=icon]:p-0"
        >
          {#snippet child({ props })}
            <a href="/perfil" {...props} class="flex items-center gap-2.5 w-full">
              <UserCircle class="size-4 shrink-0 text-slate-500" />
              <span class="truncate group-data-[collapsible=icon]:hidden">Mi perfil</span>
            </a>
          {/snippet}
        </Sidebar.MenuButton>
      </Sidebar.MenuItem>

      <Sidebar.MenuItem>
        <Sidebar.MenuButton
          class="h-9 px-3 rounded-lg text-[13px] font-medium
                 text-destructive
                 hover:bg-destructive/10
                 group-data-[collapsible=icon]:justify-center
                 group-data-[collapsible=icon]:size-9
                 group-data-[collapsible=icon]:p-0"
          onclick={cerrarSesion}
        >
          <LogOut class="size-4 shrink-0" />
          <span class="truncate group-data-[collapsible=icon]:hidden">Cerrar sesión</span>
        </Sidebar.MenuButton>
      </Sidebar.MenuItem>
    </Sidebar.Menu>
  </Sidebar.Footer>

  <Sidebar.Rail />
</Sidebar.Root>