<script lang="ts">
  import { FlexRender, columnVisibilityFeature, createColumnHelper,
    createPaginatedRowModel, createTable, createTableState, renderComponent,
    rowPaginationFeature, tableFeatures, type PaginationState,
  } from '@tanstack/svelte-table';
  import ChevronDownIcon from '@lucide/svelte/icons/chevron-down';
  import { Loader2, Users, ArrowRight } from '@lucide/svelte/icons';
  import * as DropdownMenu from '$lib/components/ui/dropdown-menu/index.js';
  import * as Table from '$lib/components/ui/table/index.js';
  import { Button } from '$lib/components/ui/button/index.js';
  import FiltersPopover from '$lib/components/ui/custom/filters-popover.svelte';
  import ExportDropdown from '$lib/components/ui/custom/export-downdrop.svelte';
  import EmptyState from '$lib/components/EmptyState.svelte';
  import FolioCell from '$lib/components/ui/custom/cells/folio-cell.svelte';
  import EstudianteCell from '$lib/components/ui/custom/cells/estudiante-cell.svelte';
  import SimpleTextCell from '$lib/components/ui/custom/cells/simple-text-cell.svelte';
  import DateCell from '$lib/components/ui/custom/cells/date-cell.svelte';
  import EstadoCanalizacionBadge from '$lib/components/ui/custom/cells/estado-canalizacion-badge.svelte';
  import CanalizacionActions from '$lib/components/ui/custom/cells/canalizacion-actions.svelte';
  import { canalizacionesApi } from '../../../../lib/api/endpoints.ts';
  import { ApiError } from '../../../../lib/api/errors.ts';
  import { exportarCsv } from '../../../../lib/utils/export.ts';
  import type { Canalizacion } from '../../../../lib/types/api.ts';

  const features = tableFeatures({
    columnVisibilityFeature,
    rowPaginationFeature,
    paginatedRowModel: createPaginatedRowModel(),
  });

  const columnHelper = createColumnHelper<typeof features, Canalizacion>();

  const columns = columnHelper.columns([
    columnHelper.accessor('folio', {
      id: 'folio', header: 'Folio', enableHiding: false,
      cell: ({ row }) => renderComponent(FolioCell, { folio: row.original.folio }),
    }),
    columnHelper.accessor('estudianteNombre', {
      id: 'estudiante', header: 'Estudiante',
      cell: ({ row }) => renderComponent(EstudianteCell, {
        nombre: row.original.estudianteNombre,
        curp: row.original.estudianteCurp,
      }),
    }),
    columnHelper.accessor('departamento', {
      id: 'departamento', header: 'Departamento',
      cell: ({ getValue }) => renderComponent(SimpleTextCell, {
        text: String(getValue() ?? '—'),
        className: 'text-sm text-slate-700 dark:text-slate-200',
      }),
    }),
    columnHelper.accessor('motivo', {
      id: 'motivo', header: 'Motivo',
      cell: ({ getValue }) => renderComponent(SimpleTextCell, {
        text: String(getValue() ?? '—'),
        className: 'text-sm text-slate-700 dark:text-slate-200 line-clamp-1',
      }),
    }),
    columnHelper.accessor('estado', {
      id: 'estado', header: 'Estado',
      cell: ({ row }) => renderComponent(EstadoCanalizacionBadge, { estado: row.original.estado }),
    }),
    columnHelper.accessor('fechaUltimaActualizacion', {
      id: 'actualizada', header: 'Última actualización',
      cell: ({ getValue }) => renderComponent(DateCell, { value: getValue() as string }),
    }),
    columnHelper.display({
      id: 'actions', header: 'Acciones', enableHiding: false,
      cell: ({ row }) => renderComponent(CanalizacionActions, { folio: row.original.folio }),
    }),
  ]);

  let canalizaciones = $state<Canalizacion[]>([]);
  let cargando = $state(true);
  let error = $state('');
  let filtros = $state<Record<string, string>>({});
  let exportando = $state<'pdf' | 'excel' | null>(null);

  const [pagination, setPagination] = createTableState<PaginationState>({
    pageIndex: 0, pageSize: 10,
  });

  const filtrados = $derived.by(() => {
    let lista = canalizaciones;
    const folio = filtros.folio?.trim().toLowerCase();
    const estudiante = filtros.estudiante?.trim().toLowerCase();
    const motivo = filtros.motivo?.trim().toLowerCase();

    if (folio) lista = lista.filter((c) => c.folio.toLowerCase().includes(folio));
    if (estudiante) {
      lista = lista.filter(
        (c) =>
          c.estudianteNombre.toLowerCase().includes(estudiante) ||
          c.estudianteCurp.toLowerCase().includes(estudiante)
      );
    }
    if (motivo) lista = lista.filter((c) => c.motivo.toLowerCase().includes(motivo));
    return lista;
  });

  const table = createTable({
    features,
    get data() { return filtrados; },
    columns,
    state: { get pagination() { return pagination(); } },
    onPaginationChange: setPagination,
  });

  const hayFiltrosActivos = $derived(
    Object.values(filtros).some((v) => v && String(v).trim() !== '')
  );

  async function cargar() {
    cargando = true;
    error = '';
    try {
      const res = await canalizacionesApi.listar({ estado: filtros.estado || undefined });
      canalizaciones = res.data;
    } catch (err) {
      error = err instanceof ApiError ? err.message : 'Error al cargar canalizaciones';
    } finally {
      cargando = false;
    }
  }

  $effect(() => {
    if (filtros) cargar();
  });

  function handleExportCsv() {
    exportando = 'excel';
    try {
      exportarCsv(
        filtrados,
        [
          { key: 'folio', label: 'Folio' },
          { key: 'estudianteCurp', label: 'CURP' },
          { key: 'estudianteNombre', label: 'Estudiante' },
          { key: 'departamento', label: 'Departamento' },
          { key: 'personaRecibe', label: 'Recibe' },
          { key: 'motivo', label: 'Motivo' },
          { key: 'estado', label: 'Estado' },
          {
            key: 'fechaCreacion',
            label: 'Creada',
            format: (v) => new Date(v).toLocaleDateString('es-MX'),
          },
          {
            key: 'fechaUltimaActualizacion',
            label: 'Actualizada',
            format: (v) => new Date(v).toLocaleDateString('es-MX'),
          },
        ],
        'canalizaciones'
      );
    } finally {
      exportando = null;
    }
  }

  async function handleExportPdf() {
    exportando = 'pdf';
    try {
      await canalizacionesApi.descargarListaPdf(filtrados.map((c) => c.folio));
    } catch (err) {
      error = err instanceof ApiError ? err.message : 'Error al exportar PDF';
    } finally {
      exportando = null;
    }
  }

  const alignClass: Record<string, string> = {
    folio: 'text-left', estudiante: 'text-left', departamento: 'text-left',
    motivo: 'text-left', estado: 'text-left', actualizada: 'text-left', actions: 'text-right',
  };

  const headerAlignClass: Record<string, string> = {
    folio: 'text-left pl-6', estudiante: 'text-left', departamento: 'text-left',
    motivo: 'text-left', estado: 'text-left', actualizada: 'text-left', actions: 'text-right pr-6',
  };
</script>

<div class="w-full max-w-7xl mx-auto p-2 flex flex-col gap-4">

  <div class="flex items-center justify-between gap-4 flex-wrap">
    <h2 class="text-2xl font-bold text-primary">Consultar Canalizaciones</h2>
    <div class="flex items-center gap-2">
      <ExportDropdown
        onExportPdf={handleExportPdf}
        onExportCsv={handleExportCsv}
        disabled={filtrados.length === 0}
        cargando={exportando}
      />
      <Button href="/canalizaciones/crear">Nueva Canalización</Button>
    </div>
  </div>

  <div class="flex flex-wrap items-center justify-between gap-3">
    <div class="flex flex-wrap items-center gap-3">
      <div class="flex items-center gap-2 text-sm text-slate-500">
        <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
          <Users class="size-4 text-primary" />
        </div>
        <span>
          <span class="font-semibold text-slate-700">{filtrados.length}</span>
          {filtrados.length === 1 ? 'canalización' : 'canalizaciones'}
        </span>
      </div>

      <FiltersPopover
        bind:value={filtros}
        fields={[
          { key: 'folio', label: 'Folio', type: 'text', placeholder: 'Ej. CANA-2609-001' },
          { key: 'estudiante', label: 'Estudiante', type: 'text', placeholder: 'Nombre o CURP' },
          { key: 'motivo', label: 'Motivo', type: 'text', placeholder: 'Buscar por motivo' },
          { key: 'departamento', label: 'Departamento', type: 'select', options: [
            { value: 'Trabajo Social', label: 'Trabajo Social' },
            { value: 'Orientación Educativa', label: 'Orientación Educativa' },
            { value: 'Psicología', label: 'Psicología' },
            { value: 'Prefectura', label: 'Prefectura' },
            { value: 'Dirección', label: 'Dirección' },
          ]},
          { key: 'estado', label: 'Estado', type: 'select', options: [
            { value: 'PENDIENTE', label: 'Pendiente' },
            { value: 'EN_PROCESO', label: 'En proceso' },
            { value: 'ATENDIDA', label: 'Atendida' },
            { value: 'COMPLETADA', label: 'Completada' },
            { value: 'CANCELADA', label: 'Cancelada' },
          ]},
        ]}
      />
    </div>

    <div class="flex items-center gap-2">
      <Button
        variant="outline"
        size="sm"
        class="border-primary text-primary hover:bg-primary/5 gap-2"
        href="/canalizaciones/seguimiento"
      >
        <ArrowRight class="size-4" />
        Ver seguimiento
      </Button>

      <DropdownMenu.Root>
        <DropdownMenu.Trigger>
          {#snippet child({ props })}
            <Button {...props} variant="outline" size="sm" class="gap-2">
              Columnas <ChevronDownIcon class="size-4" />
            </Button>
          {/snippet}
        </DropdownMenu.Trigger>
        <DropdownMenu.Content align="end">
          {#each table.getAllColumns().filter((col) => col.getCanHide()) as column (column.id)}
            <DropdownMenu.CheckboxItem
              class="capitalize"
              bind:checked={() => column.getIsVisible(), (v) => column.toggleVisibility(!!v)}
            >
              {column.id}
            </DropdownMenu.CheckboxItem>
          {/each}
        </DropdownMenu.Content>
      </DropdownMenu.Root>
    </div>
  </div>

  {#if cargando}
    <div class="flex items-center justify-center gap-2 py-16 text-sm text-muted-foreground">
      <Loader2 class="size-4 animate-spin" /> Cargando canalizaciones…
    </div>
  {:else if error}
    <EmptyState icono="documento" variante="error"
      titulo="No pudimos cargar las canalizaciones"
      descripcion={error} accionLabel="Reintentar" onAccion={cargar} />
  {:else if canalizaciones.length === 0 && hayFiltrosActivos}
    <EmptyState icono="buscar"
      titulo="¡Ups! No hemos encontrado registros"
      descripcion="Prueba con otros criterios o limpia los filtros."
      accionLabel="Limpiar filtros" onAccion={() => (filtros = {})} />
  {:else if canalizaciones.length === 0}
    <EmptyState icono="lista"
      titulo="Aún no hay canalizaciones registradas"
      descripcion="Cuando registres la primera canalización aparecerá aquí."
      accionLabel="Crear primera canalización" accionHref="/canalizaciones/crear" />
  {:else}
    <div class="w-full rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm bg-white dark:bg-slate-900 overflow-hidden">
      <Table.Root>
        <Table.Header class="bg-secondary hover:bg-secondary">
          {#each table.getHeaderGroups() as headerGroup (headerGroup.id)}
            <Table.Row class="hover:bg-transparent border-none">
              {#each headerGroup.headers as header (header.id)}
                <Table.Head
                  class="text-white font-semibold text-xs tracking-wider uppercase
                         h-12 border-b-2 border-secondary/60
                         {headerAlignClass[header.column.id] ?? ''}"
                >
                  {#if !header.isPlaceholder}<FlexRender {header} />{/if}
                </Table.Head>
              {/each}
            </Table.Row>
          {/each}
        </Table.Header>

        <Table.Body>
          {#each table.getRowModel().rows as row (row.id)}
            <Table.Row class="border-b border-slate-100 dark:border-slate-800 last:border-0
                               hover:bg-slate-50/60 dark:hover:bg-slate-800/40 transition-colors duration-150">
              {#each row.getVisibleCells() as cell (cell.id)}
                <Table.Cell
                  class="py-3.5 px-4 align-middle
                         {alignClass[cell.column.id] ?? ''}
                         {cell.column.id === 'folio' ? 'pl-6' : ''}
                         {cell.column.id === 'actions' ? 'pr-6' : ''}"
                >
                  <FlexRender {cell} />
                </Table.Cell>
              {/each}
            </Table.Row>
          {:else}
            <Table.Row>
              <Table.Cell colspan={columns.length} class="h-24 text-center text-muted-foreground">
                No hay resultados.
              </Table.Cell>
            </Table.Row>
          {/each}
        </Table.Body>
      </Table.Root>
    </div>

    <div class="flex items-center justify-between gap-4 pt-1">
      <div class="text-sm text-muted-foreground">
        Mostrando
        <span class="font-semibold text-slate-700 dark:text-slate-200">{table.getRowModel().rows.length}</span>
        de <span class="font-semibold text-slate-700 dark:text-slate-200">{filtrados.length}</span>
      </div>
      <div class="flex items-center gap-3">
        <span class="text-sm text-muted-foreground">
          Página de
          <span class="font-semibold text-slate-700 dark:text-slate-200">{table.getPageCount() || 1}</span>
        </span>
        <Button variant="outline" size="sm" onclick={() => table.previousPage()}
                disabled={!table.getCanPreviousPage()}>Anterior</Button>
        <Button variant="outline" size="sm" onclick={() => table.nextPage()}
                disabled={!table.getCanNextPage()}>Siguiente</Button>
      </div>
    </div>
  {/if}

  <div class="flex justify-end mt-4">
    <Button variant="outline" class="border-primary text-primary hover:bg-red-50 px-6" href="/dashboard">
      Regresar
    </Button>
  </div>
</div>