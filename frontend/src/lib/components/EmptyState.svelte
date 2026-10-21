<script lang="ts">
  import { Button } from '$lib/components/ui/button/index.js';

  let {
    titulo = 'Sin resultados disponibles',
    descripcion = 'No encontramos registros que coincidan con tu búsqueda. Puedes ajustar los filtros o intentarlo nuevamente en unos momentos.',
    accionLabel = undefined,
    accionHref = undefined,
    onAccion = undefined,
    icono = 'buscar' as 'buscar' | 'lista' | 'documento',
    variante = 'neutral' as 'neutral' | 'error',
  }: {
    titulo?: string;
    descripcion?: string;
    accionLabel?: string;
    accionHref?: string;
    onAccion?: () => void;
    icono?: 'buscar' | 'lista' | 'documento';
    variante?: 'neutral' | 'error';
  } = $props();

  const esError = $derived(variante === 'error');

  const clasesTitulo = $derived(
    esError ? 'text-destructive' : 'text-slate-800'
  );

  const srcIcono = $derived(
    icono === 'buscar' ? '/no-results.svg'
    : icono === 'lista' ? '/no-record.svg'
    : '/timeout.svg'
  );
</script>

<div
  class="w-full flex flex-col md:flex-row items-center md:items-center gap-6 md:gap-10
         py-10 md:py-14 px-6 md:px-12
         border border-slate-200/80 rounded-lg bg-white
         shadow-[0_1px_3px_rgba(15,23,42,0.04)]"
  role="status"
>
  <!-- ICONO -->
  <div class="shrink-0 flex items-center justify-center w-40 h-40 md:w-48 md:h-48">
    <img
      src={srcIcono}
      alt=""
      aria-hidden="true"
      class="w-full h-full object-contain select-none pointer-events-none"
    />
  </div>

  <!-- MENSAJE + ACCIÓN -->
  <div class="flex-1 flex flex-col items-center md:items-start text-center md:text-left">
    <h3 class="text-lg md:text-xl font-semibold tracking-tight {clasesTitulo}">
      {titulo}
    </h3>

    <p class="mt-1.5 text-sm md:text-[15px] text-slate-500 leading-relaxed max-w-md">
      {descripcion}
    </p>

    {#if accionLabel}
      <div class="mt-5">
        {#if accionHref}
          <Button href={accionHref} variant="outline">{accionLabel}</Button>
        {:else if onAccion}
          <Button onclick={onAccion} variant="outline">{accionLabel}</Button>
        {/if}
      </div>
    {/if}
  </div>
</div>