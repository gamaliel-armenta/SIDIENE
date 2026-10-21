<script lang="ts">
  let { estado }: { estado: string } = $props();

  const map: Record<string, { bg: string; text: string; dot: string; label: string }> = {
    PENDIENTE:  { bg: 'bg-amber-50',   text: 'text-amber-700',   dot: 'bg-amber-500',   label: 'Pendiente' },
    EN_PROCESO: { bg: 'bg-blue-50',    text: 'text-blue-700',    dot: 'bg-blue-500',    label: 'En proceso' },
    ATENDIDA:   { bg: 'bg-emerald-50', text: 'text-emerald-700', dot: 'bg-emerald-500', label: 'Atendida' },
    COMPLETADA: { bg: 'bg-slate-100',  text: 'text-slate-600',   dot: 'bg-slate-400',   label: 'Completada' },
    CANCELADA:  { bg: 'bg-rose-50',    text: 'text-rose-700',    dot: 'bg-rose-500',    label: 'Cancelada' },
  };

  const s = $derived(map[estado] ?? map.PENDIENTE);
</script>

<span
  class="inline-flex items-center gap-1.5 rounded-full px-2.5 py-0.5
         text-[10px] font-semibold uppercase tracking-wider
         border border-current/10 {s.bg} {s.text}"
>
  <span class="size-1.5 rounded-full {s.dot}"></span>
  {s.label}
</span>