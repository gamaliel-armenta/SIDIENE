<script lang="ts">
  import ModuleCard from '$lib/components/ui/custom/module-card.svelte';
  import { FileSearchCorner, FilePlusIcon, Send } from '@lucide/svelte/icons';
  import * as Alert from '$lib/components/ui/alert/index.js';
  import { Info } from '@lucide/svelte/icons';

  const menuExpedientes = [
    { title: 'Crear Canalización', description: 'Registra una nueva canalización vinculada a una incidencia.', url: '/canalizaciones/crear', icon: FilePlusIcon },
    { title: 'Consultar Canalizaciones', description: 'Busca y da seguimiento a las canalizaciones registradas.', url: '/canalizaciones/consultar', icon: FileSearchCorner },
  ];
</script>

<div class="w-full max-w-7xl mx-auto p-2 flex flex-col gap-5">

  <!-- HEADER -->
  <div class="flex items-center gap-3">
    <div class="flex items-center justify-center size-9 rounded-xl bg-primary/10">
      <Send class="size-5 text-primary" />
    </div>
    <div>
      <h2 class="text-xl font-bold text-primary">Gestión de Canalizaciones</h2>
      <p class="text-xs text-slate-500">
        Administra las canalizaciones hacia departamentos de apoyo
      </p>
    </div>
  </div>

  <!-- INFO BANNER -->
  <Alert.Root class="border-blue-200 bg-blue-50/60">
    <Info class="size-4 text-blue-600" />
    <Alert.Title class="text-blue-800">Módulo de canalizaciones</Alert.Title>
    <Alert.Description class="text-blue-700 text-xs">
      Crea nuevas canalizaciones a partir de incidencias registradas o consulta
      el historial completo para dar seguimiento a cada caso.
    </Alert.Description>
  </Alert.Root>

  <!-- MÓDULOS -->
  <ModuleCard title="" cards={menuExpedientes} />
</div>