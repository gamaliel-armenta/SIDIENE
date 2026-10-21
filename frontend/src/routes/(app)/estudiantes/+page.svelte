<script lang="ts">
  import ModuleCard from '$lib/components/ui/custom/module-card.svelte';
  import {
    UserPlus, Users, GraduationCap, Info,
  } from '@lucide/svelte/icons';
  import * as Alert from '$lib/components/ui/alert/index.js';

  const menuEstudiantes = [
    {
      title: 'Registrar Estudiante',
      description: 'Da de alta a un nuevo alumno en el sistema.',
      url: '/estudiantes/registrar',
      icon: UserPlus,
    },
    {
      title: 'Consultar Estudiantes',
      description: 'Busca, filtra y visualiza la información del alumnado.',
      url: '/estudiantes/consultar',
      icon: Users,
    },
  ];
</script>

<div class="w-full max-w-7xl mx-auto p-2 flex flex-col gap-5">

  <!-- HEADER -->
  <div class="flex items-center gap-3">
    <div class="flex items-center justify-center size-9 rounded-xl bg-primary/10">
      <GraduationCap class="size-5 text-primary" />
    </div>
    <div>
      <h2 class="text-xl font-bold text-primary">Gestión de Estudiantes</h2>
      <p class="text-xs text-slate-500">
        Administra el alta y consulta del alumnado
      </p>
    </div>
  </div>

  <!-- INFO BANNER -->
  <Alert.Root class="border-blue-200 bg-blue-50/60">
    <Info class="size-4 text-blue-600" />
    <Alert.Title class="text-blue-800">Módulo de estudiantes</Alert.Title>
    <Alert.Description class="text-blue-700 text-xs">
      Registra nuevos alumnos o consulta la información académica del
      alumnado ya inscrito en el sistema.
    </Alert.Description>
  </Alert.Root>

  <!-- MÓDULOS -->
  <ModuleCard title="" cards={menuEstudiantes} />
</div>