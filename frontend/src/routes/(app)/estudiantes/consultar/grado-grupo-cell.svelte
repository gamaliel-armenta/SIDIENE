<script lang="ts">
  let { grado, grupo }: { grado: string; grupo: string } = $props();
</script>

<span
  class="inline-flex items-center gap-1.5 text-xs font-semibold
         px-2.5 py-1 rounded-full whitespace-nowrap
         bg-primary/10 text-primary border border-primary/15"
>
  {grado}° {grupo}
</span>