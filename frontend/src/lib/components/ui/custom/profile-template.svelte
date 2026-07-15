<script lang="ts">
  import { Button } from '$lib/components/ui/button/index.js';
  import { Badge } from '$lib/components/ui/badge/index.js';
  // Importamos más iconos para los botones de acción
  import { ChevronLeft, ChevronRight, Pencil, UserX } from '@lucide/svelte/icons';
  import type { ComponentType } from 'svelte';
  import type { Icon } from '@lucide/svelte/icons';

  // Nuevo tipado para los Breadcrumbs
  export interface BreadcrumbItem {
    label: string;
    href?: string; // Es opcional. Si no tiene href, es la página actual.
  }

  export interface DetailItem {
    icon: ComponentType<Icon>;
    label: string;
    value: string | number;
    iconBgClass?: string;
    iconTextClass?: string;
  }

  export interface DetailSection {
    title: string;
    items: DetailItem[];
  }

  export interface ActivityItem {
    icon: ComponentType<Icon>;
    title: string;
    subtitle?: string;
    value?: string | number;
    valueSubtitle?: string;
    iconBgClass?: string;
    iconTextClass?: string;
  }

  let {
    breadcrumbs = [] as BreadcrumbItem[], // Ahora es un arreglo
    pageTitle = "Información del Usuario",
    avatarIcon: AvatarIcon,
    name = "",
    role = "",
    contactInfo = [] as { icon: ComponentType<Icon>; text: string }[],
    status = "Activo",
    statusLabel = "Estado actual",
    dateLabel = "Fecha",
    dateValue = "",
    dateIcon: DateIcon,
    detailSections = [] as DetailSection[],
    activityTitle = "Actividad reciente",
    activityItems = [] as ActivityItem[],
    onBack = () => {},
    onEdit = () => {},
    onDeactivate = () => {},
    onViewActivity = () => {}
  } = $props();
</script>

<div class="w-full max-w-[1400px] mx-auto p-4 md:p-6 flex flex-col gap-6 bg-gray-50/50 min-h-screen">
  
  <nav class="text-sm font-medium flex flex-wrap items-center gap-2">
    {#each breadcrumbs as crumb, i}
      {#if crumb.href}
        <a href={crumb.href} class="text-gray-500 hover:text-[#8B1D41] transition-colors">
          {crumb.label}
        </a>
      {:else}
        <span class="text-gray-900">{crumb.label}</span>
      {/if}
      
      {#if i < breadcrumbs.length - 1}
        <ChevronRight class="w-4 h-4 text-gray-400" />
      {/if}
    {/each}
  </nav>

  <div class="flex flex-col md:flex-row md:items-center justify-between gap-4">
    <h1 class="text-2xl md:text-3xl font-bold text-[#8B1D41]">{pageTitle}</h1>
    
    <div class="flex flex-wrap items-center gap-1">
      <Button variant="ghost" onclick={onBack} class="flex items-center gap-2 text-gray-600 hover:text-gray-900 hover:bg-gray-100">
        <ChevronLeft class="w-4 h-4" /> Regresar
      </Button>
      
      <Button variant="ghost" onclick={onEdit} class="flex items-center gap-2 text-[#8B1D41] hover:bg-[#8B1D41]/10">
        <Pencil class="w-4 h-4" /> Editar información
      </Button>
      
      <Button variant="ghost" onclick={onDeactivate} class="flex items-center gap-2 text-red-600 hover:bg-red-50 hover:text-red-700">
        <UserX class="w-4 h-4" /> Desactivar usuario
      </Button>
    </div>
  </div>