<script lang="ts">
  import * as DropdownMenu from '$lib/components/ui/dropdown-menu/index.js';
  import { Button } from '$lib/components/ui/button/index.js';
  import { Loader2, Download, FileText, FileSpreadsheet } from '@lucide/svelte/icons';

  let {
    onExportPdf,
    onExportCsv,
    disabled = false,
    cargando = null,
    label = 'Exportar',
  }: {
    onExportPdf: () => void | Promise<void>;
    onExportCsv: () => void | Promise<void>;
    disabled?: boolean;
    cargando?: 'pdf' | 'excel' | null;
    label?: string;
  } = $props();
</script>

<DropdownMenu.Root>
  <DropdownMenu.Trigger>
    {#snippet child({ props })}
      <Button
        {...props}
        variant="outline"
        class="border-primary text-primary hover:bg-primary/5 gap-2
               dark:border-primary/60 dark:hover:bg-primary/10"
        disabled={disabled || cargando !== null}
      >
        {#if cargando}
          <Loader2 class="size-4 animate-spin" />
          Exportando…
        {:else}
          <Download class="size-4" />
          {label}
        {/if}
      </Button>
    {/snippet}
  </DropdownMenu.Trigger>
  <DropdownMenu.Content align="end" class="w-56">
    <DropdownMenu.Item
      onclick={onExportPdf}
      class="gap-2 cursor-pointer"
    >
      <FileText class="size-4 text-primary" />
      Exportar PDF
    </DropdownMenu.Item>
    <DropdownMenu.Item
      onclick={onExportCsv}
      class="gap-2 cursor-pointer"
    >
      <FileSpreadsheet class="size-4 text-emerald-600" />
      Exportar Excel (CSV)
    </DropdownMenu.Item>
  </DropdownMenu.Content>
</DropdownMenu.Root>