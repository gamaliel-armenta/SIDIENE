<script lang="ts">
  import { Button } from '$lib/components/ui/button/index.js';
  import { Label } from '$lib/components/ui/label/index.js';
  import * as Card from '$lib/components/ui/card/index.js';

  // Svelte 5: Definimos las props usando $props()
  let { title, cards } = $props<{
    title: string;
    cards: Array<{ title: string; description: string; url: string; icon: any }>;
  }>();
</script>

<div class="flex flex-col w-full max-w-6xl mx-auto py-2">
  <Label class="text-2xl font-bold text-primary mb-6 text-center sm:text-left">
    {title}
  </Label>

  <div class="grid grid-cols-1 md:grid-cols-3 gap-6 w-full">
    {#each cards as info (info.title)}
      {@const Icon = info.icon}
      <Card.Root class="w-full flex flex-col justify-between shadow-sm hover:shadow-md transition-all">
        <Card.Header>
          <Card.Title class="flex items-center gap-3 text-xl font-semibold text-foreground mb-2">
            <Icon class="w-6 h-6 text-primary" />
            {info.title}
          </Card.Title>
          <Card.Description>{info.description}</Card.Description>
        </Card.Header>
        <Card.Footer class="flex justify-end pt-4">
          <Button href={info.url}>Ejecutar en línea</Button>
        </Card.Footer>
      </Card.Root>
    {/each}
  </div>
</div>