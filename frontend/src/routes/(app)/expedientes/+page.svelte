<script lang="ts">
  import ModuleCard from '$lib/components/ui/custom/module-card.svelte';
  import {
    FileSearchCorner, FileCog, FileCheck, Info,
  } from '@lucide/svelte/icons';
  import * as Alert from '$lib/components/ui/alert/index.js';

  const menuExpedientes = [
    {
      title: 'Consultar Expedientes',
      description: 'Busca y visualiza expedientes del alumnado.',
      url: '/expedientes/consultar',
      icon: FileSearchCorner,
    },
    {
      title: 'Actualizar Expedientes',
      description: 'Modifica datos o agrega acuerdos al expediente.',
      url: '/expedientes/actualizar',
      icon: FileCog,
    },
  ];
</script>

<div class="w-full max-w-7xl mx-auto p-2 flex flex-col gap-5">

  <!-- HEADER -->
  <div class="flex items-center gap-3">
    <div class="flex items-center justify-center size-9 rounded-xl bg-primary/10">
      <FileCheck class="size-5 text-primary" />
    </div>
    <div>
      <h2 class="text-xl font-bold text-primary">Gestión de Expedientes</h2>
      <p class="text-xs text-slate-500">
        Consulta y actualiza los expedientes de los estudiantes
      </p>
    </div>
  </div>

  <!-- INFO BANNER -->
  <Alert.Root class="border-blue-200 bg-blue-50/60">
    <Info class="size-4 text-blue-600" />
    <Alert.Title class="text-blue-800">Módulo de expedientes</Alert.Title>
    <Alert.Description class="text-blue-700 text-xs">
      Consulta el expediente completo de un estudiante o agrega acuerdos a
      sus incidencias registradas.
    </Alert.Description>
  </Alert.Root>

  <!-- MÓDULOS -->
  <ModuleCard title="" cards={menuExpedientes} />
</div>