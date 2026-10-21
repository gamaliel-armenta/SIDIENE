<script lang="ts">
  import ModuleCard from '$lib/components/ui/custom/module-card.svelte';
  import {
    UserPlus, Users, HeartHandshake, Info,
  } from '@lucide/svelte/icons';
  import * as Alert from '$lib/components/ui/alert/index.js';

  const menuTutores = [
    {
      title: 'Vincular Tutores a Estudiantes',
      description: 'Vincula tutores de familia con los estudiantes a su cargo.',
      url: '/tutores/vincular',
      icon: UserPlus,
    },
    {
      title: 'Consultar Tutores',
      description: 'Busca y visualiza la información de los tutores registrados.',
      url: '/tutores/consultar',
      icon: Users,
    },
  ];
</script>

<div class="w-full max-w-7xl mx-auto p-2 flex flex-col gap-5">

  <!-- HEADER -->
  <div class="flex items-center gap-3">
    <div class="flex items-center justify-center size-9 rounded-xl bg-primary/10">
      <HeartHandshake class="size-5 text-primary" />
    </div>
    <div>
      <h2 class="text-xl font-bold text-primary">Gestión de Tutores</h2>
      <p class="text-xs text-slate-500">
        Vincula y administra los tutores de familia del alumnado
      </p>
    </div>
  </div>

  <!-- INFO BANNER -->
  <Alert.Root class="border-blue-200 bg-blue-50/60">
    <Info class="size-4 text-blue-600" />
    <Alert.Title class="text-blue-800">Módulo de tutores</Alert.Title>
    <Alert.Description class="text-blue-700 text-xs">
      Vincula tutores con sus estudiantes a cargo o consulta la información
      de los tutores ya registrados.
    </Alert.Description>
  </Alert.Root>

  <!-- MÓDULOS -->
  <ModuleCard title="" cards={menuTutores} />
</div>