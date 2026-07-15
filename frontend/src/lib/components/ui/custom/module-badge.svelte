<script lang="ts">
import {Badge} from '$lib/components/ui/badge/index.js';

  let { info_badge } = $props<{
    info: Array<{ icon: any; status: string;}>;
  }>();
</script>

<div class="flex flex-col w-full max-w-6xl mx-auto py-2">

  <div class="grid grid-cols-1 md:grid-cols-3 gap-6 w-full">
    {#each info_badge.info as info (info.status)}
      {@const Icon = info.icon}
      <Badge>
        <div class="flex items-center gap-2">
          {#if Icon}
            <Icon class="w-4 h-4 text-primary" />
          {/if}
          <span class="text-sm font-medium text-gray-700">{info.status}</span>
        </div>
      </Badge>
    {/each}
  </div>
</div>