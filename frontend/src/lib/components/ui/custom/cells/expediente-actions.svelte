<script lang="ts">
  import {
    Eye, Pencil, FileDown, MoreVertical, FileText,
    FileSpreadsheet, Loader2,
  } from '@lucide/svelte/icons';
  import * as DropdownMenu from '$lib/components/ui/dropdown-menu/index.js';
  import { expedientesApi } from '../../../../../lib/api/endpoints.ts';

  let { folio, curp }: { folio: string; curp: string } = $props();

  let descargando = $state(false);
  let exportando = $state(false);

  async function descargarPdf() {
    descargando = true;
    try {
      await expedientesApi.descargarPdf(folio);
    } catch {
      // silencioso
    } finally {
      descargando = false;
    }
  }

  function exportarExcel() {
    exportando = true;
    try {
      const headers = ['Folio', 'CURP', 'Nombre', 'Grado', 'Grupo', 'Incidencias', 'Fecha creación'];
      const row = [folio, curp, '', '', '', '', ''];
      // Nota: aquí solo tienes folio y curp; si quieres nombre/grado, pásalos como props
      const csv = [headers, row]
        .map((r) => r.map((c) => `"${String(c).replace(/"/g, '""')}"`).join(','))
        .join('\r\n');
      const blob = new Blob(['\uFEFF' + csv], { type: 'text/csv;charset=utf-8' });
      const url = URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = `expediente_${folio}.csv`;
      a.click();
      URL.revokeObjectURL(url);
    } finally {
      exportando = false;
    }
  }
</script>

<div class="flex items-center justify-end gap-0.5">
  <!-- Ver -->
  <a
    href="/expedientes/informacion/{curp}"
    class="inline-flex items-center justify-center size-8 rounded-md
           text-slate-400 hover:text-primary hover:bg-primary/10 transition-colors"
    aria-label="Ver expediente"
    title="Ver expediente"
  >
    <Eye class="size-4" />
  </a>

  <!-- Actualizar -->
  <a
    href="/expedientes/actualizar?curp={curp}"
    class="inline-flex items-center justify-center size-8 rounded-md
           text-slate-400 hover:text-secondary hover:bg-secondary/10 transition-colors"
    aria-label="Actualizar expediente"
    title="Agregar acuerdo"
  >
    <Pencil class="size-4" />
  </a>

  <!-- PDF -->
  <button
    type="button"
    onclick={descargarPdf}
    disabled={descargando}
    class="inline-flex items-center justify-center size-8 rounded-md
           text-slate-400 hover:text-emerald-600 hover:bg-emerald-50 transition-colors
           disabled:opacity-50"
    aria-label="Descargar PDF"
    title="Descargar PDF"
  >
    {#if descargando}
      <Loader2 class="size-4 animate-spin" />
    {:else}
      <FileDown class="size-4" />
    {/if}
  </button>

  <!-- Más -->
  <DropdownMenu.Root>
    <DropdownMenu.Trigger>
      {#snippet child({ props })}
        <button
          {...props}
          type="button"
          class="inline-flex items-center justify-center size-8 rounded-md
                 text-slate-400 hover:text-slate-700 hover:bg-slate-100 transition-colors"
          aria-label="Más acciones"
        >
          <MoreVertical class="size-4" />
        </button>
      {/snippet}
    </DropdownMenu.Trigger>
    <DropdownMenu.Content align="end" class="w-56">
      <DropdownMenu.Item class="gap-2 cursor-pointer" onclick={descargarPdf}>
        <FileText class="size-4 text-primary" />
        Exportar PDF del expediente
      </DropdownMenu.Item>
      <DropdownMenu.Item class="gap-2 cursor-pointer" onclick={exportarExcel}>
        <FileSpreadsheet class="size-4 text-emerald-600" />
        Exportar fila a Excel (CSV)
      </DropdownMenu.Item>
    </DropdownMenu.Content>
  </DropdownMenu.Root>
</div>