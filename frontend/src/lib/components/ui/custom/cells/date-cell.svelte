<script lang="ts">
  let { value }: { value: string | Date | null | undefined } = $props();

  const fecha = $derived.by(() => {
    if (!value) return '—';
    const d = new Date(value);
    if (isNaN(d.getTime())) return '—';
    return d.toLocaleDateString('es-MX', {
      day: '2-digit',
      month: 'short',
      year: 'numeric',
    });
  });
</script>

<span class="text-xs text-slate-500 font-medium">{fecha}</span>