<script lang="ts">
  import ModuleCard from '$lib/components/ui/custom/module-card.svelte';
  import { UserPlus, Users, UserCog } from '@lucide/svelte/icons';

  const menuEstudiantes = [
    { title: 'Registrar Estudiantes', description: 'Alta de alumnos en el sistema.', url: '/estudiantes/registrar', icon: UserPlus },
    { title: 'Consultar Estudiantes', description: 'Búsqueda y expedientes.', url: '/estudiantes/consultar', icon: Users },
    { title: 'Actualizar Estudiantes', description: 'Modificar datos o estatus.', url: '/estudiantes/actualizar', icon: UserCog }
  ];
</script>

<ModuleCard title="Gestión de Estudiantes" cards={menuEstudiantes} />