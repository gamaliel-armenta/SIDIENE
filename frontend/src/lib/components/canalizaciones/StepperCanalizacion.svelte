<script lang="ts" module>
  import type { EstadoCanalizacion } from '../../mocks/canalizaciones.ts';
</script>

<script lang="ts">
  import { PASOS_CANALIZACION, pasoActualIndex } from '../../mocks/canalizaciones.ts';
  import Check from '@lucide/svelte/icons/check';
  import Circle from '@lucide/svelte/icons/circle';
  import XCircle from '@lucide/svelte/icons/circle-x';

  let {
    estado,
    compact = false,
  }: {
    estado: EstadoCanalizacion;
    compact?: boolean;
  } = $props();

  const currentIndex = $derived(pasoActualIndex(estado));
  const cancelada = $derived(estado === 'CANCELADA');
</script>

{#if cancelada}
  <div class="flex items-center gap-3 rounded-lg border border-red-200 bg-red-50 px-4 py-3">
    <XCircle class="size-5 text-red-600 shrink-0" />
    <div class="flex flex-col">
      <span class="text-sm font-semibold text-red-700">Canalización cancelada</span>
      <span class="text-xs text-red-600">Esta canalización no continuará su flujo.</span>
    </div>
  </div>
{:else}
  <div class={compact ? 'flex flex-col gap-2' : 'flex flex-col gap-4'}>
    {#each PASOS_CANALIZACION as paso, i (paso.estado)}
      {@const completado = i < currentIndex}
      {@const actual = i === currentIndex}
      {@const pendiente = i > currentIndex}

      <div class="flex items-start gap-3">
        <!-- Indicador -->
        <div class="flex flex-col items-center">
          <div
            class="flex items-center justify-center rounded-full border-2 transition-colors
                   {completado ? 'bg-emerald-500 border-emerald-500' : ''}
                   {actual ? 'bg-primary border-primary ring-4 ring-primary/20' : ''}
                   {pendiente ? 'bg-white border-gray-300' : ''}
                   {compact ? 'size-5' : 'size-8'}"
          >
            {#if completado}
              <Check class={compact ? 'size-3 text-white' : 'size-4 text-white'} />
            {:else if actual}
              <span class={compact ? 'size-2 bg-white rounded-full' : 'size-2.5 bg-white rounded-full'}></span>
            {:else}
              <Circle class={compact ? 'size-2 text-gray-400' : 'size-3 text-gray-400'} />
            {/if}
          </div>

          {#if i < PASOS_CANALIZACION.length - 1}
            <div
              class="w-0.5 mt-1
                     {completado ? 'bg-emerald-500' : 'bg-gray-200'}
                     {compact ? 'h-4' : 'h-10'}"
            ></div>
          {/if}
        </div>

        <!-- Texto -->
        <div class="flex flex-col pb-2 {compact ? '' : 'pt-0.5'}">
          <span
            class="text-sm font-semibold
                   {completado ? 'text-emerald-700' : ''}
                   {actual ? 'text-primary' : ''}
                   {pendiente ? 'text-gray-400' : ''}"
          >
            {paso.titulo}
          </span>
          {#if !compact}
            <span class="text-xs {pendiente ? 'text-gray-400' : 'text-muted-foreground'}">
              {paso.descripcion}
            </span>
          {/if}
        </div>
      </div>
    {/each}
  </div>
{/if}