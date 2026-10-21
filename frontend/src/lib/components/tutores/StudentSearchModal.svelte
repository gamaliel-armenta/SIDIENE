<script lang="ts">
  import * as Dialog from '$lib/components/ui/dialog/index.js';
  import { Input } from '$lib/components/ui/input/index.js';
  import { Label } from '$lib/components/ui/label/index.js';
  import * as Select from '$lib/components/ui/select/index.js';
  import { Button } from '$lib/components/ui/button/index.js';
  import { Check, Loader2, GraduationCap, Users } from '@lucide/svelte/icons';
  import EmptyState from '$lib/components/EmptyState.svelte';
  import { estudiantesApi } from '../../../lib/api/endpoints.ts';
  import { ApiError } from '../../../lib/api/errors.ts';
  import type { Estudiante } from '../../../lib/types/api.ts';

  let {
    isOpen = $bindable(false),
    onClose = () => {},
    onSelect = (_: Estudiante) => {},
    multiple = false,
    selectedCurps = [] as string[],
  }: {
    isOpen: boolean;
    onClose?: () => void;
    onSelect?: (student: Estudiante) => void;
    multiple?: boolean;
    selectedCurps?: string[];
  } = $props();

  // ============================================================
  // Estado
  // ============================================================
  let grado = $state('');
  let grupo = $state('');
  let searchTerm = $state('');
  let estudiantes = $state<Estudiante[]>([]);
  let cargando = $state(false);
  let error = $state('');

  // ============================================================
  // Búsqueda
  // ============================================================
  async function buscar() {
    cargando = true;
    error = '';
    try {
      const res = await estudiantesApi.listar({
        grado: grado || undefined,
        grupo: grupo || undefined,
        searchQuery: searchTerm || undefined,
      });
      estudiantes = res.data;
    } catch (err) {
      error = err instanceof ApiError ? err.message : 'Error al cargar estudiantes';
    } finally {
      cargando = false;
    }
  }

  // Buscar al abrir, y resetear filtros
  $effect(() => {
    if (isOpen) {
      grado = '';
      grupo = '';
      searchTerm = '';
      buscar();
    }
  });

  function onSearchKey(e: KeyboardEvent) {
    if (e.key === 'Enter') {
      e.preventDefault();
      buscar();
    }
  }

  function toggle(s: Estudiante) {
    onSelect(s);
    if (!multiple) onClose();
  }

  // ============================================================
  // Derivados
  // ============================================================
  // Agrupar por grado-grupo
  const agrupados = $derived.by(() => {
    const map = new Map<string, Estudiante[]>();
    for (const e of estudiantes) {
      const key = `${e.grado}° ${e.grupo}`;
      if (!map.has(key)) map.set(key, []);
      map.get(key)!.push(e);
    }
    return Array.from(map.entries()).sort();
  });

  const hasFilters = $derived(!!(grado || grupo || searchTerm.trim()));
</script>

<Dialog.Root bind:open={isOpen} onOpenChange={(v) => !v && onClose()}>
  <Dialog.Content class="sm:max-w-[680px] p-0 gap-0">
    <!-- HEADER -->
    <Dialog.Header class="px-6 pt-6 pb-4">
      <Dialog.Title>Buscar Estudiante</Dialog.Title>
      <Dialog.Description>
        Filtra por grado, grupo o busca por nombre o CURP.
      </Dialog.Description>
    </Dialog.Header>

    <!-- FILTROS -->
    <div class="grid grid-cols-1 md:grid-cols-3 gap-3 px-6 py-3 border-y bg-slate-50/50">
      <div class="grid gap-1.5">
        <Label class="text-xs text-gray-600">Grado</Label>
        <Select.Root type="single" bind:value={grado}>
          <Select.Trigger class="bg-white h-9">
            {grado ? `${grado}°` : 'Todos'}
          </Select.Trigger>
          <Select.Content>
            <Select.Item value="">Todos</Select.Item>
            <Select.Item value="1">1°</Select.Item>
            <Select.Item value="2">2°</Select.Item>
            <Select.Item value="3">3°</Select.Item>
          </Select.Content>
        </Select.Root>
      </div>

      <div class="grid gap-1.5">
        <Label class="text-xs text-gray-600">Grupo</Label>
        <Select.Root type="single" bind:value={grupo}>
          <Select.Trigger class="bg-white h-9">
            {grupo || 'Todos'}
          </Select.Trigger>
          <Select.Content>
            <Select.Item value="">Todos</Select.Item>
            {#each 'ABCDEF'.split('') as g}
              <Select.Item value={g}>{g}</Select.Item>
            {/each}
          </Select.Content>
        </Select.Root>
      </div>

      <div class="grid gap-1.5">
        <Label for="searchTerm" class="text-xs text-gray-600">Buscar</Label>
        <Input
          id="searchTerm"
          bind:value={searchTerm}
          onkeydown={onSearchKey}
          placeholder="CURP o nombre"
          class="bg-white h-9"
        />
      </div>
    </div>

    <!-- RESULTADOS -->
    <div class="flex flex-col max-h-[420px] overflow-y-auto px-6 py-3">
      {#if cargando}
        <div class="flex items-center justify-center gap-2 py-12 text-sm text-muted-foreground">
          <Loader2 class="size-4 animate-spin" /> Buscando estudiantes…
        </div>

      {:else if error}
        <EmptyState
          icono="documento"
          variante="error"
          titulo="No pudimos buscar estudiantes"
          descripcion={error}
          accionLabel="Reintentar"
          onAccion={buscar}
        />

      {:else if estudiantes.length === 0}
        <EmptyState
          icono="buscar"
          titulo={hasFilters ? '¡Ups! No encontramos coincidencias' : 'Sin estudiantes'}
          descripcion={hasFilters
            ? 'Prueba con otros criterios o limpia los filtros.'
            : 'Aún no hay estudiantes registrados en el sistema.'}
        />

      {:else}
        <div class="flex flex-col gap-4">
          {#each agrupados as [grupoLabel, ests] (grupoLabel)}
            <div>
              <div class="flex items-center gap-2 mb-2 pb-1.5 border-b border-slate-200">
                <GraduationCap class="size-3.5 text-primary" />
                <span class="text-xs font-semibold text-slate-700">{grupoLabel}</span>
                <span class="text-[10px] text-slate-500">
                  {ests.length} {ests.length === 1 ? 'alumno' : 'alumnos'}
                </span>
              </div>

              <ul class="flex flex-col gap-1">
                {#each ests as s (s.curp)}
                  {@const seleccionado = selectedCurps.includes(s.curp)}
                  <li>
                    <button
                      type="button"
                      onclick={() => toggle(s)}
                      class="w-full flex items-center justify-between gap-3 rounded-md border px-3 py-2 text-left
                             transition-colors
                             {seleccionado
                               ? 'bg-primary/5 border-primary/40'
                               : 'bg-white border-slate-200 hover:bg-slate-50 hover:border-primary/20'}"
                    >
                      <div class="flex items-center gap-3 min-w-0">
                        <div class="flex items-center justify-center size-9 shrink-0 rounded-full
                                    bg-gradient-to-br from-primary/20 to-secondary/20
                                    text-primary text-xs font-bold ring-1 ring-primary/15">
                          {s.nombres[0]}{s.apellidoPaterno[0]}
                        </div>
                        <div class="flex flex-col min-w-0">
                          <span class="text-sm font-medium text-slate-800 truncate">
                            {s.nombres} {s.apellidoPaterno} {s.apellidoMaterno ?? ''}
                          </span>
                          <span class="text-[10px] font-mono text-muted-foreground truncate">
                            {s.curp}
                          </span>
                        </div>
                      </div>

                      {#if seleccionado}
                        <span class="inline-flex items-center gap-1 text-[10px] font-semibold uppercase
                                     text-primary bg-primary/10 px-2 py-0.5 rounded-full shrink-0">
                          <Check class="size-3" /> Seleccionado
                        </span>
                      {/if}
                    </button>
                  </li>
                {/each}
              </ul>
            </div>
          {/each}
        </div>
      {/if}
    </div>

    <!-- FOOTER -->
    <div class="flex items-center justify-between gap-3 px-6 py-3 border-t bg-slate-50/50">
      <div class="text-xs text-muted-foreground">
        {#if multiple && selectedCurps.length > 0}
          <span class="inline-flex items-center gap-1.5">
            <Users class="size-3.5 text-primary" />
            <span class="font-semibold text-slate-700">{selectedCurps.length}</span>
            {selectedCurps.length === 1 ? 'estudiante seleccionado' : 'estudiantes seleccionados'}
          </span>
        {:else if multiple}
          <span>Selecciona estudiantes para vincular</span>
        {:else}
          <span>Selecciona un estudiante</span>
        {/if}
      </div>

      <Button onclick={onClose} variant={multiple ? 'default' : 'outline'}>
        {multiple ? 'Listo' : 'Cerrar'}
      </Button>
    </div>
  </Dialog.Content>
</Dialog.Root>