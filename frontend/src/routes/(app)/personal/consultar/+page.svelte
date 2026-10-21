<script lang="ts">
  import { FlexRender, columnVisibilityFeature, createColumnHelper,
    createPaginatedRowModel, createTable, createTableState, renderComponent,
    rowPaginationFeature, tableFeatures, type PaginationState,
  } from '@tanstack/svelte-table';
  import ChevronDownIcon from '@lucide/svelte/icons/chevron-down';
  import { Loader2, Users } from '@lucide/svelte/icons';
  import * as DropdownMenu from '$lib/components/ui/dropdown-menu/index.js';
  import * as Table from '$lib/components/ui/table/index.js';
  import { Button } from '$lib/components/ui/button/index.js';
  import FiltersPopover from '$lib/components/ui/custom/filters-popover.svelte';
  import ExportDropdown from '../../../../lib/components/ui/custom/export-downdrop.svelte';
  import EmptyState from '$lib/components/EmptyState.svelte';
  import CurpCell from '$lib/components/ui/custom/cells/curp-cell.svelte';
  import NameCell from '$lib/components/ui/custom/cells/name-cell.svelte';
  import ActionsCell from '$lib/components/ui/custom/cells/actions-cell.svelte';
  import EstadoBadge from '$lib/components/ui/custom/cells/estado-badge.svelte';
  import PersonalRolBadge from './personal-rol-badge.svelte';
  import { personalApi } from '../../../../lib/api/endpoints.ts';
  import { ApiError } from '../../../../lib/api/errors.ts';
  import { exportarCsv } from '../../../../lib/utils/export.ts';
  import type { Personal } from '../../../../lib/types/api.ts';

  const features = tableFeatures({
    columnVisibilityFeature,
    rowPaginationFeature,
    paginatedRowModel: createPaginatedRowModel(),
  });

  const columnHelper = createColumnHelper<typeof features, Personal>();

  const columns = columnHelper.columns([
    columnHelper.accessor('curp', {
      id: 'curp', header: 'CURP', enableHiding: false,
      cell: ({ row }) => renderComponent(CurpCell, { curp: row.original.curp }),
    }),
    columnHelper.accessor(
      (row) => `${row.nombres} ${row.apellidoPaterno} ${row.apellidoMaterno ?? ''}`.trim(),
      {
        id: 'nombreCompleto', header: 'Nombre completo',
        cell: ({ row }) => renderComponent(NameCell, {
          nombres: row.original.nombres,
          apellidoPaterno: row.original.apellidoPaterno,
          apellidoMaterno: row.original.apellidoMaterno,
        }),
      }
    ),
    columnHelper.accessor('rol', {
      id: 'rol', header: 'Rol',
      cell: ({ row }) => renderComponent(PersonalRolBadge, { rol: row.original.rol }),
    }),
    columnHelper.accessor('estado', {
      id: 'estado', header: 'Estado',
      cell: ({ row }) => renderComponent(EstadoBadge, { estado: row.original.estado }),
    }),
    columnHelper.display({
      id: 'actions', header: 'Acciones', enableHiding: false,
      cell: ({ row }) => renderComponent(ActionsCell, {
        infoHref: `/personal/informacion/${row.original.curp}`,
        editHref: `/personal/actualizar/${row.original.curp}`,
      }),
    }),
  ]);

  let personal = $state<Personal[]>([]);
  let cargando = $state(true);
  let error = $state('');
  let filtros = $state<Record<string, string>>({});
  let exportando = $state<'pdf' | 'excel' | null>(null);

  const [pagination, setPagination] = createTableState<PaginationState>({
    pageIndex: 0, pageSize: 10,
  });

  const table = createTable({
    features,
    get data() { return personal; },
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
      const res = await personalApi.listar({
        rol: filtros.rol || undefined,
        estado: filtros.estado || undefined,
        searchQuery: filtros.nombre || filtros.curp || undefined,
      });
      personal = res.data;
    } catch (err) {
      error = err instanceof ApiError ? err.message : 'Error al cargar personal';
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
        personal,
        [
          { key: 'curp', label: 'CURP' },
          {
            key: 'nombreCompleto',
            label: 'Nombre completo',
            format: (_, row) =>
              `${row.nombres} ${row.apellidoPaterno} ${row.apellidoMaterno ?? ''}`.trim(),
          },
          { key: 'rol', label: 'Rol' },
          { key: 'estado', label: 'Estado' },
          { key: 'telefono', label: 'Teléfono', format: (v) => v ?? '—' },
          { key: 'correo', label: 'Correo', format: (v) => v ?? '—' },
        ],
        'personal'
      );
    } finally {
      exportando = null;
    }
  }

  async function handleExportPdf() {
    exportando = 'pdf';
    try {
      await personalApi.descargarListaPdf(personal.map((p) => p.curp));
    } catch (err) {
      error = err instanceof ApiError ? err.message : 'Error al exportar PDF';
    } finally {
      exportando = null;
    }
  }

  const alignClass: Record<string, string> = {
    curp: 'text-left',
    nombreCompleto: 'text-left',
    rol: 'text-left',
    estado: 'text-left',
    actions: 'text-right',
  };

  const headerAlignClass: Record<string, string> = {
    curp: 'text-left pl-6',
    nombreCompleto: 'text-left',
    rol: 'text-left',
    estado: 'text-left',
    actions: 'text-right pr-6',
  };
</script>

<div class="w-full max-w-7xl mx-auto p-2 flex flex-col gap-4">

  <div class="flex items-center justify-between gap-4 flex-wrap">
    <h2 class="text-2xl font-bold text-primary">Consultar Personal</h2>
    <div class="flex items-center gap-2">
      <ExportDropdown
        onExportPdf={handleExportPdf}
        onExportCsv={handleExportCsv}
        disabled={personal.length === 0}
        cargando={exportando}
      />
      <Button href="/personal/registrar">Registrar Personal</Button>
    </div>
  </div>

  <div class="flex flex-wrap items-center justify-between gap-3">
    <div class="flex flex-wrap items-center gap-3">
      <div class="flex items-center gap-2 text-sm text-slate-500">
        <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
          <Users class="size-4 text-primary" />
        </div>
        <span>
          <span class="font-semibold text-slate-700">{personal.length}</span>
          {personal.length === 1 ? 'registro' : 'registros'}
        </span>
      </div>

      <FiltersPopover
        bind:value={filtros}
        fields={[
          { key: 'curp', label: 'CURP', type: 'text', placeholder: 'Ej. MEYT181023MSRRETS2' },
          { key: 'nombre', label: 'Nombre', type: 'text', placeholder: 'Buscar por nombre' },
          { key: 'rol', label: 'Rol', type: 'select', options: [
            { value: 'DIRECTIVO', label: 'Directivo' },
            { value: 'PREFECTO', label: 'Prefecto' },
            { value: 'DOCENTE', label: 'Docente' },
            { value: 'TRABAJADOR_SOCIAL', label: 'Trabajador Social' },
          ]},
          { key: 'estado', label: 'Estado', type: 'select', options: [
            { value: 'ACTIVO', label: 'Activo' },
            { value: 'INACTIVO', label: 'Inactivo' },
            { value: 'JUBILADO', label: 'Jubilado' },
          ]},
        ]}
      />
    </div>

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

  {#if cargando}
    <div class="flex items-center justify-center gap-2 py-16 text-sm text-muted-foreground">
      <Loader2 class="size-4 animate-spin" /> Cargando personal…
    </div>
  {:else if error}
    <EmptyState icono="documento" variante="error"
      titulo="No pudimos cargar el personal"
      descripcion={error} accionLabel="Reintentar" onAccion={cargar} />
  {:else if personal.length === 0 && hayFiltrosActivos}
    <EmptyState icono="buscar"
      titulo="¡Ups! No hemos encontrado registros"
      descripcion="Prueba con otros criterios o limpia los filtros."
      accionLabel="Limpiar filtros" onAccion={() => (filtros = {})} />
  {:else if personal.length === 0}
    <EmptyState icono="lista"
      titulo="Aún no hay personal registrado"
      descripcion="Cuando registres al primer miembro, aparecerá aquí."
      accionLabel="Registrar primer miembro" accionHref="/personal/registrar" />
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
                         {cell.column.id === 'curp' ? 'pl-6' : ''}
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
        de <span class="font-semibold text-slate-700 dark:text-slate-200">{personal.length}</span>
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