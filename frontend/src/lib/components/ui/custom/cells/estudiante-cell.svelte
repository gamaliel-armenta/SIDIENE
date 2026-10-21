<script lang="ts">
  let { nombre, curp }: { nombre: string; curp: string } = $props();
</script>

<div class="flex flex-col">
  <span class="text-sm text-slate-800 font-medium leading-tight">{nombre}</span>
  <span class="text-[10px] font-mono text-slate-400 leading-tight mt-0.5">{curp}</span>
</div>