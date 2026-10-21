<script lang="ts">
  let { estado }: { estado: string } = $props();

  const config: Record<string, { label: string; dot: string; class: string }> = {
    // Personal
    ACTIVO: {
      label: 'Activo', dot: 'bg-emerald-500',
      class: 'text-emerald-700 bg-emerald-50 border-emerald-200',
    },
    INACTIVO: {
      label: 'Inactivo', dot: 'bg-amber-500',
      class: 'text-amber-700 bg-amber-50 border-amber-200',
    },
    JUBILADO: {
      label: 'Jubilado', dot: 'bg-slate-400',
      class: 'text-slate-600 bg-slate-50 border-slate-200',
    },
    // Estudiantes
    EGRESADO: {
      label: 'Egresado', dot: 'bg-blue-500',
      class: 'text-blue-700 bg-blue-50 border-blue-200',
    },
    BAJA_ADMINISTRATIVA: {
      label: 'Baja Administrativa', dot: 'bg-red-500',
      class: 'text-red-700 bg-red-50 border-red-200',
    },
    // Incidencias
    PENDIENTE: {
      label: 'Pendiente', dot: 'bg-amber-500',
      class: 'text-amber-700 bg-amber-50 border-amber-200',
    },
    VALIDADO: {
      label: 'Validada', dot: 'bg-emerald-500',
      class: 'text-emerald-700 bg-emerald-50 border-emerald-200',
    },
  };

  const c = $derived(
    config[estado] ?? { label: estado, dot: 'bg-gray-400', class: 'text-gray-700 bg-gray-50 border-gray-200' }
  );
</script>

<span class="inline-flex items-center gap-1.5 text-xs font-medium
             px-2.5 py-1 rounded-full border whitespace-nowrap {c.class}">
  <span class="size-1.5 rounded-full {c.dot}"></span>
  {c.label}
</span>