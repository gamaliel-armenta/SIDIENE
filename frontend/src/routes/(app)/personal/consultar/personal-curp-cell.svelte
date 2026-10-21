<script lang="ts">
  let { curp }: { curp: string } = $props();
</script>

<span
  class="inline-block font-mono text-[11px] tracking-tight
         px-2 py-1 rounded-md bg-slate-100 border border-slate-200
         text-slate-600"
>
  {curp}
</span>