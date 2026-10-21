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
  import GradoGrupoCell from './grado-grupo-cell.svelte';
  import { estudiantesApi } from '../../../../lib/api/endpoints.ts';
  import { ApiError } from '../../../../lib/api/errors.ts';
  import { exportarCsv } from '../../../../lib/utils/export.ts';
  import type { Estudiante } from '../../../../lib/types/api.ts';

  const features = tableFeatures({
    columnVisibilityFeature,
    rowPaginationFeature,
    paginatedRowModel: createPaginatedRowModel(),
  });

  const columnHelper = createColumnHelper<typeof features, Estudiante>();

  const columns = columnHelper.columns([
    columnHelper.accessor('curp', {
      id: 'curp',
      header: 'CURP',
      enableHiding: false,
      cell: ({ row }) => renderComponent(CurpCell, { curp: row.original.curp }),
    }),
    columnHelper.accessor(
      (row) => `${row.nombres} ${row.apellidoPaterno} ${row.apellidoMaterno ?? ''}`.trim(),
      {
        id: 'nombreCompleto',
        header: 'Nombre completo',
        cell: ({ row }) => renderComponent(NameCell, {
          nombres: row.original.nombres,
          apellidoPaterno: row.original.apellidoPaterno,
          apellidoMaterno: row.original.apellidoMaterno,
        }),
      }
    ),
    columnHelper.accessor((row) => `${row.grado}-${row.grupo}`, {
      id: 'gradoGrupo',
      header: 'Grado y Grupo',
      cell: ({ row }) => renderComponent(GradoGrupoCell, {
        grado: row.original.grado,
        grupo: row.original.grupo,
      }),
    }),
    columnHelper.accessor('estado', {
      id: 'estado',
      header: 'Estado',
      cell: ({ row }) => renderComponent(EstadoBadge, { estado: row.original.estado }),
    }),
    columnHelper.display({
      id: 'actions',
      header: 'Acciones',
      enableHiding: false,
      cell: ({ row }) => renderComponent(ActionsCell, {
        infoHref: `/estudiantes/informacion/${row.original.curp}`,
        editHref: `/estudiantes/actualizar/${row.original.curp}`,
      }),
    }),
  ]);

  let estudiantes = $state<Estudiante[]>([]);
  let cargando = $state(true);
  let error = $state('');
  let filtros = $state<Record<string, string>>({});
  let exportando = $state<'pdf' | 'excel' | null>(null);

  const [pagination, setPagination] = createTableState<PaginationState>({
    pageIndex: 0,
    pageSize: 10,
  });

  const filtrados = $derived.by(() => {
    let lista = estudiantes;
    const curp = filtros.curp?.trim().toLowerCase();
    const nombre = filtros.nombre?.trim().toLowerCase();
    if (curp) lista = lista.filter((e) => e.curp.toLowerCase().includes(curp));
    if (nombre) {
      lista = lista.filter((e) =>
        `${e.nombres} ${e.apellidoPaterno} ${e.apellidoMaterno ?? ''}`
          .toLowerCase()
          .includes(nombre)
      );
    }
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
      const res = await estudiantesApi.listar({
        grado: filtros.grado || undefined,
        grupo: filtros.grupo || undefined,
        searchQuery: filtros.nombre || filtros.curp || undefined,
      });
      estudiantes = res.data;
    } catch (err) {
      error = err instanceof ApiError ? err.message : 'Error al cargar estudiantes';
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
          { key: 'curp', label: 'CURP' },
          {
            key: 'nombreCompleto',
            label: 'Nombre completo',
            format: (_, row) =>
              `${row.nombres} ${row.apellidoPaterno} ${row.apellidoMaterno ?? ''}`.trim(),
          },
          { key: 'grado', label: 'Grado', format: (v) => `${v}°` },
          { key: 'grupo', label: 'Grupo' },
          { key: 'estado', label: 'Estado' },
          { key: 'tecnologia', label: 'Tecnología', format: (v) => v ?? '—' },
          {
            key: 'fechaIngreso',
            label: 'Fecha de ingreso',
            format: (v) => (v ? new Date(v).toLocaleDateString('es-MX') : '—'),
          },
        ],
        'estudiantes'
      );
    } finally {
      exportando = null;
    }
  }

  async function handleExportPdf() {
    exportando = 'pdf';
    try {
      await estudiantesApi.descargarListaPdf(filtrados.map((e) => e.curp));
    } catch (err) {
      error = err instanceof ApiError ? err.message : 'Error al exportar PDF';
    } finally {
      exportando = null;
    }
  }

  const alignClass: Record<string, string> = {
    curp: 'text-left',
    nombreCompleto: 'text-left',
    gradoGrupo: 'text-left',
    estado: 'text-left',
    actions: 'text-right',
  };

  const headerAlignClass: Record<string, string> = {
    curp: 'text-left pl-6',
    nombreCompleto: 'text-left',
    gradoGrupo: 'text-left',
    estado: 'text-left',
    actions: 'text-right pr-6',
  };
</script>

<div class="w-full max-w-7xl mx-auto p-2 flex flex-col gap-4">

  <div class="flex items-center justify-between gap-4 flex-wrap">
    <h2 class="text-2xl font-bold text-primary">Consultar Estudiantes</h2>
    <div class="flex items-center gap-2">
      <ExportDropdown
        onExportPdf={handleExportPdf}
        onExportCsv={handleExportCsv}
        disabled={filtrados.length === 0}
        cargando={exportando}
      />
      <Button href="/estudiantes/registrar">Registrar Estudiante</Button>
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
          {filtrados.length === 1 ? 'estudiante' : 'estudiantes'}
        </span>
      </div>

      <FiltersPopover
        bind:value={filtros}
        fields={[
          { key: 'curp', label: 'CURP', type: 'text', placeholder: 'Ej. LORU080315HSRPRRA1' },
          { key: 'nombre', label: 'Nombre', type: 'text', placeholder: 'Buscar por nombre' },
          { key: 'grado', label: 'Grado', type: 'select', options: [
            { value: '1', label: '1°' }, { value: '2', label: '2°' }, { value: '3', label: '3°' },
          ]},
          { key: 'grupo', label: 'Grupo', type: 'select', options: [
            { value: 'A', label: 'A' }, { value: 'B', label: 'B' }, { value: 'C', label: 'C' },
            { value: 'D', label: 'D' }, { value: 'E', label: 'E' }, { value: 'F', label: 'F' },
          ]},
          { key: 'estado', label: 'Estado', type: 'select', options: [
            { value: 'ACTIVO', label: 'Activo' },
            { value: 'EGRESADO', label: 'Egresado' },
            { value: 'BAJA_ADMINISTRATIVA', label: 'Baja Administrativa' },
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
      <Loader2 class="size-4 animate-spin" /> Cargando estudiantes…
    </div>
  {:else if error}
    <EmptyState icono="documento" variante="error"
      titulo="No pudimos cargar los estudiantes"
      descripcion={error} accionLabel="Reintentar" onAccion={cargar} />
  {:else if estudiantes.length === 0 && hayFiltrosActivos}
    <EmptyState icono="buscar"
      titulo="¡Ups! No hemos encontrado registros"
      descripcion="Prueba con otros criterios o limpia los filtros."
      accionLabel="Limpiar filtros" onAccion={() => (filtros = {})} />
  {:else if estudiantes.length === 0}
    <EmptyState icono="lista"
      titulo="Aún no hay estudiantes registrados"
      descripcion="Cuando registres al primer estudiante, aparecerá aquí."
      accionLabel="Registrar primer estudiante" accionHref="/estudiantes/registrar" />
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
        de
        <span class="font-semibold text-slate-700 dark:text-slate-200">{filtrados.length}</span>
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