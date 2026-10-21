<script lang="ts">
  let {
    nombres,
    apellidoPaterno,
    apellidoMaterno,
  }: {
    nombres: string;
    apellidoPaterno: string;
    apellidoMaterno?: string;
  } = $props();

  const iniciales = $derived(
    `${nombres[0] ?? ''}${apellidoPaterno[0] ?? ''}`.toUpperCase()
  );

  const nombreCompleto = $derived(
    `${nombres} ${apellidoPaterno} ${apellidoMaterno ?? ''}`.trim()
  );
</script>

<div class="flex items-center gap-3">
  <div
    class="flex items-center justify-center size-9 shrink-0 rounded-full
           bg-gradient-to-br from-primary/20 to-secondary/20
           text-primary text-xs font-bold ring-1 ring-primary/15"
  >
    {iniciales}
  </div>

  <div class="flex flex-col min-w-0">
    <span class="text-sm font-semibold text-slate-800 truncate leading-tight">
      {nombreCompleto}
    </span>
  </div>
</div>