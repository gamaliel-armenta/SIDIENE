<script lang="ts">
  import { Eye, Pencil } from '@lucide/svelte/icons';

  let {
    infoHref,
    editHref,
    infoLabel = 'Ver información',
    editLabel = 'Editar',
  }: {
    infoHref: string;
    editHref: string;
    infoLabel?: string;
    editLabel?: string;
  } = $props();
</script>

<div class="flex items-center justify-end gap-1">
  <a
    href={infoHref}
    class="inline-flex items-center justify-center size-8 rounded-md
           text-slate-400 hover:text-primary hover:bg-primary/10
           transition-colors duration-150"
    aria-label={infoLabel}
  >
    <Eye class="size-4" />
  </a>

  <a
    href={editHref}
    class="inline-flex items-center justify-center size-8 rounded-md
           text-slate-400 hover:text-secondary hover:bg-secondary/10
           transition-colors duration-150"
    aria-label={editLabel}
  >
    <Pencil class="size-4" />
  </a>
</div>