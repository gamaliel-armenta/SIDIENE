<script lang="ts">
  let { estado }: { estado: string } = $props();

  const config: Record<string, { label: string; dot: string; class: string }> = {
    ACTIVO: {
      label: 'Activo',
      dot: 'bg-emerald-500',
      class: 'text-emerald-700 bg-emerald-50 border-emerald-200',
    },
    INACTIVO: {
      label: 'Inactivo',
      dot: 'bg-amber-500',
      class: 'text-amber-700 bg-amber-50 border-amber-200',
    },
    JUBILADO: {
      label: 'Jubilado',
      dot: 'bg-slate-400',
      class: 'text-slate-600 bg-slate-50 border-slate-200',
    },
  };

  const c = $derived(
    config[estado] ?? {
      label: estado,
      dot: 'bg-gray-400',
      class: 'text-gray-700 bg-gray-50 border-gray-200',
    }
  );
</script>

<span
  class="inline-flex items-center gap-1.5 text-xs font-medium
         px-2.5 py-1 rounded-full border whitespace-nowrap
         {c.class}"
>
  <span class="size-1.5 rounded-full {c.dot}"></span>
  {c.label}
</span>