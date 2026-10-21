<script lang="ts">
  let { estado }: { estado: string } = $props();

  const STEPS = ['PENDIENTE', 'EN_PROCESO', 'ATENDIDA', 'COMPLETADA'] as const;
  type Step = (typeof STEPS)[number];

  const LABELS: Record<Step, string> = {
    PENDIENTE:  'Pendiente',
    EN_PROCESO: 'En proceso',
    ATENDIDA:   'Atendida',
    COMPLETADA: 'Completada',
  };

  const CANCELADA = $derived(estado === 'CANCELADA');
  const currentIndex = $derived(
    CANCELADA ? -1 : Math.max(0, STEPS.indexOf(estado as Step))
  );
</script>

{#if CANCELADA}
  <div class="rounded-xl border border-rose-200 bg-rose-50 px-6 py-4 flex items-center gap-3">
    <span class="size-2 rounded-full bg-rose-500"></span>
    <div>
      <p class="text-sm font-semibold text-rose-800">Canalización cancelada</p>
      <p class="text-xs text-rose-600">Este proceso ya no está activo.</p>
    </div>
  </div>
{:else}
  <div class="w-full flex items-start">
    {#each STEPS as step, i}
      {@const done = i < currentIndex}
      {@const isCurrent = i === currentIndex}
      {@const isLast = i === STEPS.length - 1}
      <div class="flex-1 flex flex-col items-center relative">
        <!-- Línea izquierda (hacia el paso anterior) -->
        {#if i > 0}
          <div
            class="absolute top-3.5 h-[3px] transition-colors
                   {done || isCurrent ? 'bg-primary' : 'bg-slate-200'}"
            style="right: 50%; left: -50%;"
          ></div>
        {/if}

        <!-- Línea derecha (hacia el siguiente paso) -->
        {#if !isLast}
          <div
            class="absolute top-3.5 h-[3px] transition-colors
                   {done ? 'bg-primary' : 'bg-slate-200'}"
            style="left: 50%; right: -50%;"
          ></div>
        {/if}

        <!-- Punto -->
        <div class="relative z-10">
          {#if isCurrent}
            <div class="flex items-center justify-center size-7 rounded-full
                        bg-primary ring-4 ring-primary/20
                        text-white font-bold text-xs shadow-sm">
              {i + 1}
            </div>
          {:else if done}
            <div class="flex items-center justify-center size-7 rounded-full
                        bg-primary text-white shadow-sm">
              <svg xmlns="http://www.w3.org/2000/svg" width="14" height="14"
                   viewBox="0 0 24 24" fill="none" stroke="currentColor"
                   stroke-width="3" stroke-linecap="round" stroke-linejoin="round">
                <path d="M20 6 9 17l-5-5"/>
              </svg>
            </div>
          {:else}
            <div class="flex items-center justify-center size-7 rounded-full
                        bg-white border-2 border-slate-200
                        text-slate-400 font-bold text-xs">
              {i + 1}
            </div>
          {/if}
        </div>

        <!-- Label -->
        <span class="mt-2 text-[11px] font-semibold text-center leading-tight
                     {isCurrent
                       ? 'text-primary'
                       : done
                         ? 'text-slate-700'
                         : 'text-slate-400'}">
          {LABELS[step]}
        </span>
      </div>
    {/each}
  </div>
{/if}