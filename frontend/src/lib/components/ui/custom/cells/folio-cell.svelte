<script lang="ts">
  let { folio = '' }: { folio?: string } = $props();
</script>

{#if folio}
  <span
    class="inline-flex items-center font-mono text-xs font-medium
           text-primary bg-primary/5 px-2 py-1 rounded-md
           ring-1 ring-primary/10"
  >
    {folio}
  </span>
{:else}
  <span class="text-xs text-slate-400">—</span>
{/if}