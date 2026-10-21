<script lang="ts">
  import { Eye, Pencil } from '@lucide/svelte/icons';

  let { curp }: { curp: string } = $props();
</script>

<div class="flex items-center justify-end gap-1">
  <a
    href="/personal/informacion/{curp}"
    class="inline-flex items-center justify-center size-8 rounded-md
           text-slate-400 hover:text-primary hover:bg-primary/10
           transition-colors duration-150"
    aria-label="Ver información"
  >
    <Eye class="size-4" />
  </a>

  <a
    href="/personal/actualizar/{curp}"
    class="inline-flex items-center justify-center size-8 rounded-md
           text-slate-400 hover:text-secondary hover:bg-secondary/10
           transition-colors duration-150"
    aria-label="Editar"
  >
    <Pencil class="size-4" />
  </a>
</div>