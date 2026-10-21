<script lang="ts">
  import { Users } from '@lucide/svelte/icons';
  let { count }: { count: number } = $props();
</script>

<span class="inline-flex items-center gap-1.5 text-xs font-medium
             px-2.5 py-1 rounded-full border whitespace-nowrap
             text-slate-700 bg-slate-50 border-slate-200">
  <Users class="size-3" />
  {count} {count === 1 ? 'estudiante' : 'estudiantes'}
</span>