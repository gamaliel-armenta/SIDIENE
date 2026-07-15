<script lang="ts">
  import { Filter, ChevronDown, X } from "@lucide/svelte/icons";
  import { Label } from '$lib/components/ui/label/index.js';
  import * as Select from '$lib/components/ui/select/index.js';
  import { Button } from "$lib/components/ui/button/index.js";
  import { Input } from '$lib/components/ui/input/index.js';

  interface FilterField {
    key: string;
    label: string;
    type: 'text' | 'date' | 'select' | string;
    placeholder?: string;
    options?: { value: string; label: string }[];
  }

  let {
    fields = [] as FilterField[],
    onApply = (values: Record<string, string>) => {},
    onClear = () => {},
  } = $props();

  let filtersOpen = $state(false);
  let values: Record<string, string> = $state({});

  function applyFilters() {
    const filteredValues = Object.fromEntries(
      Object.entries(values).filter(([_, value]) => value && value.trim() !== "")
    );
    onApply(filteredValues);
  }

  function clearFilters() {
    values = {};
    onClear();
  }
</script>

<div class="w-full bg-white border border-gray-200 rounded-lg shadow-sm transition-all">
  
  <button 
    onclick={() => filtersOpen = !filtersOpen}
    class="w-full px-4 py-3 flex items-center justify-between text-[#8B4513] font-semibold text-sm hover:bg-gray-50 rounded-lg transition-colors"
  >
    <div class="flex items-center gap-2">
      <Filter class="w-4 h-4" />
      <span>Filtros de búsqueda</span>
      {#if Object.values(values).some(v => v && v.trim() !== '')}
        <span class="ml-2 inline-flex items-center px-2 py-0.5 rounded-full text-xs bg-primary/10 text-primary">
          Activos
        </span>
      {/if}
    </div>
    <ChevronDown class="w-4 h-4 transition-transform duration-200 {filtersOpen ? 'rotate-180' : ''}" />
  </button>

  {#if filtersOpen}
    <div class="p-4 border-t border-gray-100 bg-gray-50/50 transition-all">
      
      <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
        {#each fields as field (field.key)}
          <div>
            <Label for={field.key} class="text-sm font-medium text-gray-700 mb-1 block">
              {field.label}
            </Label>
            
            {#if field.type === 'select'}
              <Select.Root 
                type="single" 
                bind:value={values[field.key]}
              >
                <Select.Trigger class="w-full">
                  { (field.options || []).find(opt => opt.value === values[field.key])?.label ?? (field.placeholder || 'Selecciona...') }
                </Select.Trigger>

                <Select.Content>
                  <Select.Item value="">Todos</Select.Item>
                  {#each field.options || [] as opt (opt.value)}
                    <Select.Item value={opt.value} label={opt.label}>
                      {opt.label}
                    </Select.Item>
                  {/each}
                </Select.Content>
              </Select.Root>
            {:else}
              <Input 
                id={field.key}
                type={field.type}
                placeholder={field.placeholder || ''}
                bind:value={values[field.key]}
                class="w-full"
              />
            {/if}
          </div>
        {/each}
      </div>

      <div class="flex justify-end gap-2 mt-4 pt-3 border-t border-gray-200">
        <Button 
          variant="outline" 
          onclick={clearFilters}
          class="flex items-center gap-1"
        >
          <X class="w-4 h-4" />
          Limpiar
        </Button>
        <Button 
          variant="default" 
          onclick={applyFilters}
        >
          Aplicar filtros
        </Button>
      </div>

    </div>
  {/if}
</div>