<script lang="ts">
  import type { Snippet } from 'svelte';
  import * as Tooltip from "$lib/components/ui/tooltip/index.js";
  import {Separator} from "$lib/components/ui/separator/index.js";

  // Añadimos la prop opcional 'tooltip'
  let { title, icon: Icon, tooltip, children } = $props<{
    title: string;
    icon?: any;
    tooltip?: string;
    children: Snippet;
  }>();
</script>

<div class="w-full mb-6">
  <div class="flex items-center gap-2 mb-3">
    {#if Icon}
      {#if tooltip}
        <Tooltip.Provider delayDuration={150}>
          <Tooltip.Root>
            <Tooltip.Trigger class="cursor-help flex items-center justify-center p-0.5 rounded hover:bg-gray-100 transition-colors">
              <Icon class="w-4 h-4 text-muted-foreground hover:text-info" />
            </Tooltip.Trigger>
            <Tooltip.Content class="max-w-xs bg-white p-2 text-xs text-gray-600 shadow-md border border-border rounded-md leading-relaxed">
              <p>{tooltip}</p>
            </Tooltip.Content>
          </Tooltip.Root>
        </Tooltip.Provider>
      {:else}
        <Icon class="w-4 h-4 text-muted-foreground" />
      {/if}
    {/if}
    <h3 class="text-sm font-semibold text-secondary">{title}</h3>
    <Separator orientation="horizontal" class="flex-1" />
  </div>

  <div class="w-full">
    {@render children()}
  </div>
</div>