<script lang="ts">
  import { Eye, ArrowRight, Pencil, FileDown, Loader2 } from '@lucide/svelte/icons';
  import { pdfApi } from '../../../../../lib/api/endpoints.ts';

  let { folio }: { folio: string } = $props();

  let descargando = $state(false);

  async function exportar() {
    descargando = true;
    try {
      await pdfApi.descargarCanalizacion(folio);
    } catch {
      // silencioso
    } finally {
      descargando = false;
    }
  }
</script>

<div class="flex items-center justify-end gap-0.5">
  <!-- Ver información -->
  <a
    href="/canalizaciones/informacion/{folio}"
    class="inline-flex items-center justify-center size-8 rounded-md
           text-slate-400 hover:text-primary hover:bg-primary/10 transition-colors"
    aria-label="Ver información"
    title="Ver información"
  >
    <Eye class="size-4" />
  </a>

  <!-- Seguimiento -->
  <a
    href="/canalizaciones/seguimiento/{folio}"
    class="inline-flex items-center justify-center size-8 rounded-md
           text-slate-400 hover:text-blue-600 hover:bg-blue-50 transition-colors"
    aria-label="Ver seguimiento"
    title="Seguimiento"
  >
    <ArrowRight class="size-4" />
  </a>

  <!-- Actualizar -->
  <a
    href="/canalizaciones/actualizar/{folio}"
    class="inline-flex items-center justify-center size-8 rounded-md
           text-slate-400 hover:text-secondary hover:bg-secondary/10 transition-colors"
    aria-label="Actualizar canalización"
    title="Actualizar"
  >
    <Pencil class="size-4" />
  </a>

  <!-- Exportar PDF -->
  <button
    type="button"
    onclick={exportar}
    disabled={descargando}
    class="inline-flex items-center justify-center size-8 rounded-md
           text-slate-400 hover:text-emerald-600 hover:bg-emerald-50 transition-colors
           disabled:opacity-50"
    aria-label="Exportar PDF"
    title="Exportar PDF"
  >
    {#if descargando}
      <Loader2 class="size-4 animate-spin" />
    {:else}
      <FileDown class="size-4" />
    {/if}
  </button>
</div>