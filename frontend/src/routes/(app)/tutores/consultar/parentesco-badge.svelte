<script lang="ts">
  let { parentesco }: { parentesco: string } = $props();
</script>

<span class="inline-flex items-center gap-1.5 text-xs font-medium
             px-2.5 py-1 rounded-full border whitespace-nowrap
             text-primary bg-primary/10 border-primary/15">
  {parentesco}
</span>