<script lang="ts">
  import {
    FlexRender,
    columnVisibilityFeature,
    createColumnHelper,
    createPaginatedRowModel,
    createTable,
    createTableState,
    renderComponent,
    rowPaginationFeature,
    tableFeatures,
    type PaginationState,
  } from '@tanstack/svelte-table';
  import ChevronDownIcon from '@lucide/svelte/icons/chevron-down';
  import {
    Loader2, Users, Download, FileText, FileSpreadsheet,
  } from '@lucide/svelte/icons';
  import * as DropdownMenu from '$lib/components/ui/dropdown-menu/index.js';
  import * as Table from '$lib/components/ui/table/index.js';
  import { Button } from '$lib/components/ui/button/index.js';
  import FiltersPopover from '$lib/components/ui/custom/filters-popover.svelte';
  import EmptyState from '$lib/components/EmptyState.svelte';
  import FolioCell from '$lib/components/ui/custom/cells/folio-cell.svelte';
  import EstudianteCell from '$lib/components/ui/custom/cells/estudiante-cell.svelte';
  import SimpleTextCell from '$lib/components/ui/custom/cells/simple-text-cell.svelte';
  import DateCell from '$lib/components/ui/custom/cells/date-cell.svelte';
  import ExpedienteActions from '$lib/components/ui/custom/cells/expediente-actions.svelte';
  import { expedientesApi } from '../../../../lib/api/endpoints.ts';
  import { ApiError } from '../../../../lib/api/errors.ts';
  import type { Expediente } from '../../../../lib/types/api.ts';

  // ============================================================
  // Features
  // ============================================================
  const features = tableFeatures({
    columnVisibilityFeature,
    rowPaginationFeature,
    paginatedRowModel: createPaginatedRowModel(),
  });

  const columnHelper = createColumnHelper<typeof features, Expediente>();

  // ============================================================
  // Columnas
  // ============================================================
  const columns = columnHelper.columns([
    columnHelper.accessor('folio', {
      id: 'folio',
      header: 'Folio Único',
      enableHiding: false,
      cell: ({ row }) =>
        renderComponent(FolioCell, { folio: row.original.folio }),
    }),

    columnHelper.accessor('estudianteNombre', {
      id: 'estudiante',
      header: 'Estudiante',
      cell: ({ row }) =>
        renderComponent(EstudianteCell, {
          nombre: row.original.estudianteNombre,
          curp: row.original.estudianteCurp,
        }),
    }),

    columnHelper.accessor((row) => `${row.grado}°${row.grupo}`, {
      id: 'gradoGrupo',
      header: 'Grado y Grupo',
      cell: ({ getValue }) =>
        renderComponent(SimpleTextCell, {
          text: String(getValue() ?? '—'),
          className: 'text-sm text-slate-700',
        }),
    }),

    columnHelper.accessor('totalIncidencias', {
      id: 'incidencias',
      header: 'Incidencias',
      cell: ({ row }) => {
        const total = row.original.totalIncidencias;
        return renderComponent(SimpleTextCell, {
          text: `${total} ${total === 1 ? 'incidencia' : 'incidencias'}`,
          className:
            'inline-flex items-center gap-1.5 rounded-full px-2.5 py-0.5 ' +
            'text-[11px] font-semibold bg-primary/10 text-primary border border-primary/10',
        });
      },
    }),

    columnHelper.accessor('fechaCreacion', {
      id: 'fecha',
      header: 'Fecha de creación',
      cell: ({ getValue }) =>
        renderComponent(DateCell, { value: getValue() as string }),
    }),

    columnHelper.display({
      id: 'actions',
      header: 'Acciones',
      enableHiding: false,
      cell: ({ row }) =>
        renderComponent(ExpedienteActions, {
          folio: row.original.folio,
          curp: row.original.estudianteCurp,
        }),
    }),
  ]);

  // ============================================================
  // Estado
  // ============================================================
  let expedientes = $state<Expediente[]>([]);
  let cargando = $state(true);
  let error = $state('');
  let filtros = $state<Record<string, string>>({});
  let exportandoLista = $state<'pdf' | 'excel' | null>(null);
  let alert = $state<{ message: string; type: 'success' | 'error' } | null>(null);

  const [pagination, setPagination] = createTableState<PaginationState>({
    pageIndex: 0,
    pageSize: 10,
  });

  // Filtrado client-side por folio/curp/nombre
  const filtrados = $derived.by(() => {
    let lista = expedientes;
    const folio = filtros.folio?.trim().toLowerCase();
    const curp = filtros.curp?.trim().toLowerCase();
    const nombre = filtros.nombre?.trim().toLowerCase();

    if (folio) lista = lista.filter((e) => e.folio.toLowerCase().includes(folio));
    if (curp) lista = lista.filter((e) => e.estudianteCurp.toLowerCase().includes(curp));
    if (nombre) lista = lista.filter((e) => e.estudianteNombre.toLowerCase().includes(nombre));
    return lista;
  });

  const table = createTable({
    features,
    get data() {
      return filtrados;
    },
    columns,
    state: {
      get pagination() {
        return pagination();
      },
    },
    onPaginationChange: setPagination,
  });

  const hayFiltrosActivos = $derived(
    Object.values(filtros).some((v) => v && String(v).trim() !== '')
  );

  // ============================================================
  // Carga
  // ============================================================
  async function cargar() {
    cargando = true;
    error = '';
    try {
      const res = await expedientesApi.listar({
        grado: filtros.grado || undefined,
        grupo: filtros.grupo || undefined,
      });
      expedientes = res.data ?? [];
    } catch (err) {
      error = err instanceof ApiError ? err.message : 'Error al cargar expedientes';
    } finally {
      cargando = false;
    }
  }

  $effect(() => {
    if (filtros) cargar();
  });

  // ============================================================
  // Exportaciones del listado
  // ============================================================
  function exportarExcel() {
    if (filtrados.length === 0) return;
    exportandoLista = 'excel';
    try {
      const headers = ['Folio', 'CURP', 'Nombre', 'Grado', 'Grupo', 'Incidencias', 'Fecha creación'];
      const rows = filtrados.map((e) => [
        e.folio,
        e.estudianteCurp,
        e.estudianteNombre,
        `${e.grado}°`,
        e.grupo,
        String(e.totalIncidencias),
        new Date(e.fechaCreacion).toLocaleDateString('es-MX'),
      ]);

      const csv = [headers, ...rows]
        .map((r) => r.map((c) => `"${String(c).replace(/"/g, '""')}"`).join(','))
        .join('\r\n');

      const blob = new Blob(['\uFEFF' + csv], { type: 'text/csv;charset=utf-8' });
      const url = URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = `expedientes_${new Date().toISOString().slice(0, 10)}.csv`;
      a.click();
      URL.revokeObjectURL(url);

      alert = { message: `Se exportaron ${filtrados.length} expedientes`, type: 'success' };
    } finally {
      exportandoLista = null;
    }
  }

  async function exportarPdfLista() {
    if (filtrados.length === 0) return;
    exportandoLista = 'pdf';
    alert = null;
    try {
      await expedientesApi.descargarListaPdf(filtrados.map((e) => e.folio));
      alert = { message: 'PDF de listado generado correctamente', type: 'success' };
    } catch (err) {
      alert = {
        message: err instanceof ApiError ? err.message : 'Error al exportar PDF',
        type: 'error',
      };
    } finally {
      exportandoLista = null;
    }
  }

  // ============================================================
  // Alineación
  // ============================================================
  const alignClass: Record<string, string> = {
    folio: 'text-left',
    estudiante: 'text-left',
    gradoGrupo: 'text-left',
    incidencias: 'text-center',
    fecha: 'text-left',
    actions: 'text-right',
  };

  const headerAlignClass: Record<string, string> = {
    folio: 'text-left pl-6',
    estudiante: 'text-left',
    gradoGrupo: 'text-left',
    incidencias: 'text-center',
    fecha: 'text-left',
    actions: 'text-right pr-6',
  };
</script>

<div class="w-full max-w-7xl mx-auto p-2 flex flex-col gap-4">

  <!-- ENCABEZADO -->
  <div class="flex items-center justify-between gap-4 flex-wrap">
    <h2 class="text-2xl font-bold text-primary">Consultar Expedientes</h2>
    <div class="flex items-center gap-2">
      <DropdownMenu.Root>
        <DropdownMenu.Trigger>
          {#snippet child({ props })}
            <Button
              {...props}
              variant="outline"
              class="border-primary text-primary hover:bg-primary/5 gap-2"
              disabled={exportandoLista !== null || filtrados.length === 0}
            >
              {#if exportandoLista}
                <Loader2 class="size-4 animate-spin" />
                Exportando…
              {:else}
                <Download class="size-4" />
                Exportar
              {/if}
            </Button>
          {/snippet}
        </DropdownMenu.Trigger>
        <DropdownMenu.Content align="end" class="w-52">
          <DropdownMenu.Item onclick={exportarPdfLista} class="gap-2 cursor-pointer">
            <FileText class="size-4 text-primary" />
            Exportar PDF
          </DropdownMenu.Item>
          <DropdownMenu.Item onclick={exportarExcel} class="gap-2 cursor-pointer">
            <FileSpreadsheet class="size-4 text-emerald-600" />
            Exportar Excel (CSV)
          </DropdownMenu.Item>
        </DropdownMenu.Content>
      </DropdownMenu.Root>

      <Button href="/expedientes/actualizar">Agregar acuerdo</Button>
    </div>
  </div>

  <!-- ALERT -->
  {#if alert}
    <div
      class="rounded-md px-4 py-2 text-sm
             {alert.type === 'success'
               ? 'bg-emerald-50 text-emerald-700 border border-emerald-200'
               : 'bg-destructive/10 text-destructive border border-destructive/30'}"
    >
      {alert.message}
    </div>
  {/if}

  <!-- TOOLBAR + FILTROS -->
  <div class="flex flex-wrap items-center justify-between gap-3">
    <div class="flex flex-wrap items-center gap-3">
      <div class="flex items-center gap-2 text-sm text-slate-500">
        <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
          <Users class="size-4 text-primary" />
        </div>
        <span>
          <span class="font-semibold text-slate-700">{filtrados.length}</span>
          {filtrados.length === 1 ? 'expediente' : 'expedientes'}
        </span>
      </div>

      <FiltersPopover
        bind:value={filtros}
        fields={[
          { key: 'folio', label: 'Folio Único', type: 'text', placeholder: 'Ej. LORU2427INFOS0' },
          { key: 'curp', label: 'CURP', type: 'text', placeholder: 'Buscar por CURP' },
          { key: 'nombre', label: 'Nombre', type: 'text', placeholder: 'Buscar por nombre' },
          { key: 'grado', label: 'Grado', type: 'select', options: [
            { value: '1', label: '1°' },
            { value: '2', label: '2°' },
            { value: '3', label: '3°' },
          ]},
          { key: 'grupo', label: 'Grupo', type: 'select', options: [
            { value: 'A', label: 'A' }, { value: 'B', label: 'B' }, { value: 'C', label: 'C' },
            { value: 'D', label: 'D' }, { value: 'E', label: 'E' }, { value: 'F', label: 'F' },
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
            bind:checked={
              () => column.getIsVisible(),
              (v) => column.toggleVisibility(!!v)
            }
          >
            {column.id}
          </DropdownMenu.CheckboxItem>
        {/each}
      </DropdownMenu.Content>
    </DropdownMenu.Root>
  </div>

  <!-- CONTENIDO -->
  {#if cargando}
    <div class="flex items-center justify-center gap-2 py-16 text-sm text-muted-foreground">
      <Loader2 class="size-4 animate-spin" /> Cargando expedientes…
    </div>

  {:else if error}
    <EmptyState
      icono="documento"
      variante="error"
      titulo="No pudimos cargar los expedientes"
      descripcion={error}
      accionLabel="Reintentar"
      onAccion={cargar}
    />

  {:else if expedientes.length === 0 && hayFiltrosActivos}
    <EmptyState
      icono="buscar"
      titulo="¡Ups! No hemos encontrado registros"
      descripcion="Prueba con otros criterios de búsqueda o limpia los filtros."
      accionLabel="Limpiar filtros"
      onAccion={() => (filtros = {})}
    />

  {:else if expedientes.length === 0}
    <EmptyState
      icono="lista"
      titulo="Aún no hay expedientes registrados"
      descripcion="Los expedientes se generan automáticamente al crear la primera incidencia de un estudiante."
      accionLabel="Ver incidencias"
      accionHref="/incidencias"
    />

  {:else if filtrados.length === 0}
    <EmptyState
      icono="buscar"
      titulo="Sin resultados"
      descripcion="Ningún expediente coincide con los filtros aplicados."
    />

  {:else}
    <!-- TABLA -->
    <div class="w-full rounded-xl border border-slate-200 shadow-sm bg-white overflow-hidden">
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
                  {#if !header.isPlaceholder}
                    <FlexRender {header} />
                  {/if}
                </Table.Head>
              {/each}
            </Table.Row>
          {/each}
        </Table.Header>

        <Table.Body>
          {#each table.getRowModel().rows as row (row.id)}
            <Table.Row
              class="border-b border-slate-100 last:border-0
                     hover:bg-slate-50/60 transition-colors duration-150"
            >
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

    <!-- PAGINACIÓN -->
    <div class="flex items-center justify-between gap-4 pt-1">
      <div class="text-sm text-muted-foreground">
        Mostrando
        <span class="font-semibold text-slate-700">{table.getRowModel().rows.length}</span>
        de
        <span class="font-semibold text-slate-700">{filtrados.length}</span>
      </div>

      <div class="flex items-center gap-3">
        <span class="text-sm text-muted-foreground">
          Página
          <span class="font-semibold text-slate-700">
            <!-- {table.getState().pagination.pageIndex + 1} -->
          </span>
          de
          <span class="font-semibold text-slate-700">{table.getPageCount() || 1}</span>
        </span>
        <Button
          variant="outline"
          size="sm"
          onclick={() => table.previousPage()}
          disabled={!table.getCanPreviousPage()}
        >
          Anterior
        </Button>
        <Button
          variant="outline"
          size="sm"
          onclick={() => table.nextPage()}
          disabled={!table.getCanNextPage()}
        >
          Siguiente
        </Button>
      </div>
    </div>
  {/if}

  <!-- REGRESAR -->
  <div class="flex justify-end mt-4">
    <Button
      variant="outline"
      class="border-primary text-primary hover:bg-red-50 px-6"
      href="/dashboard"
    >
      Regresar
    </Button>
  </div>
</div>