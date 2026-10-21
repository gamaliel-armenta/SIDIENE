<script lang="ts">
  let { severidad }: { severidad: string } = $props();

  const config: Record<string, { label: string; dot: string; class: string }> = {
    Leve: {
      label: 'Leve', dot: 'bg-emerald-500',
      class: 'text-emerald-700 bg-emerald-50 border-emerald-200',
    },
    Moderado: {
      label: 'Moderado', dot: 'bg-amber-500',
      class: 'text-amber-700 bg-amber-50 border-amber-200',
    },
    Grave: {
      label: 'Grave', dot: 'bg-orange-500',
      class: 'text-orange-700 bg-orange-50 border-orange-200',
    },
    MuyGrave: {
      label: 'Muy Grave', dot: 'bg-red-500',
      class: 'text-red-700 bg-red-50 border-red-200',
    },
  };

  const c = $derived(
    config[severidad] ?? { label: severidad, dot: 'bg-gray-400', class: 'text-gray-700 bg-gray-50 border-gray-200' }
  );
</script>

<span class="inline-flex items-center gap-1.5 text-xs font-medium
             px-2.5 py-1 rounded-full border whitespace-nowrap {c.class}">
  <span class="size-1.5 rounded-full {c.dot}"></span>
  {c.label}
</span>