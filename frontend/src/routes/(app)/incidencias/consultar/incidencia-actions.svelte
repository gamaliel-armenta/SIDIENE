<script lang="ts">
  import { Eye, FileDown, CheckCheck, Loader2 } from '@lucide/svelte/icons';
  import { pdfApi } from '../../../../lib/api/endpoints.ts';

  let { folio, infoHref }: { folio: string; infoHref: string } = $props();

  let descargando = $state(false);

  async function descargar() {
    if (!folio) return;
    descargando = true;
    try {
      await pdfApi.descargarIncidencia(folio);
    } catch {
      // silencioso
    } finally {
      descargando = false;
    }
  }
</script>

<div class="flex items-center justify-end gap-1">
	<a
		href={infoHref}
		class="inline-flex items-center justify-center size-8 rounded-md
            text-slate-400 hover:text-primary hover:bg-primary/10 transition-colors"
		aria-label="Ver información"
	>
		<Eye class="size-4" />
	</a>

	<a
		href={infoHref}
		class="inline-flex items-center justify-center size-8 rounded-md
            text-slate-400 hover:text-primary hover:bg-primary/10 transition-colors"
		aria-label="Validar incidencia"
	>
		<CheckCheck class="size-4" />
	</a>

	<button
		type="button"
		onclick={descargar}
		disabled={descargando}
		class="inline-flex items-center justify-center size-8 rounded-md
                 text-slate-400 hover:text-secondary hover:bg-secondary/10 transition-colors
                 disabled:opacity-50"
		aria-label="Descargar PDF"
	>
		{#if descargando}
			<Loader2 class="size-4 animate-spin" />
		{:else}
			<FileDown class="size-4" />
		{/if}
	</button>
</div>
