<script lang="ts">
  import ModuleCard from '$lib/components/ui/custom/module-card.svelte';
  import {
    File, FileSearchCorner, AlertTriangle, Info,
  } from '@lucide/svelte/icons';
  import * as Alert from '$lib/components/ui/alert/index.js';

  const menuIncidencias = [
    {
      title: 'Crear Incidencia',
      description: 'Registra una nueva incidencia para un estudiante.',
      url: '/incidencias/crear',
      icon: File,
    },
    {
      title: 'Consultar Incidencias',
      description: 'Busca, filtra y da seguimiento a las incidencias registradas.',
      url: '/incidencias/consultar',
      icon: FileSearchCorner,
    },
  ];
</script>

<div class="w-full max-w-7xl mx-auto p-2 flex flex-col gap-5">

  <!-- HEADER -->
  <div class="flex items-center gap-3">
    <div class="flex items-center justify-center size-9 rounded-xl bg-primary/10">
      <AlertTriangle class="size-5 text-primary" />
    </div>
    <div>
      <h2 class="text-xl font-bold text-primary">Gestión de Incidencias</h2>
      <p class="text-xs text-slate-500">
        Registra y consulta las incidencias del alumnado
      </p>
    </div>
  </div>

  <!-- INFO BANNER -->
  <Alert.Root class="border-blue-200 bg-blue-50/60">
    <Info class="size-4 text-blue-600" />
    <Alert.Title class="text-blue-800">Módulo de incidencias</Alert.Title>
    <Alert.Description class="text-blue-700 text-xs">
      Registra nuevas incidencias o consulta el historial completo del alumnado
      para dar seguimiento a cada caso.
    </Alert.Description>
  </Alert.Root>

  <!-- MÓDULOS -->
  <ModuleCard title="" cards={menuIncidencias} />
</div>