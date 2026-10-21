<script lang="ts" module>
  import type { Tutor } from '$lib/mocks/tutores';
</script>

<script lang="ts">
  import * as Dialog from '$lib/components/ui/dialog/index.js';
  import { Button } from '$lib/components/ui/button/index.js';

  let {
    isOpen = $bindable(false),
    onClose = () => {},
    tutors = [],
    onSelectTutor = (_: Tutor) => {},
  }: {
    isOpen: boolean;
    onClose?: () => void;
    tutors: Tutor[];
    onSelectTutor?: (tutor: Tutor) => void;
  } = $props();
</script>

<Dialog.Root bind:open={isOpen} onOpenChange={(v) => !v && onClose()}>
  <Dialog.Content class="sm:max-w-[560px]">
    <Dialog.Header>
      <Dialog.Title>Tutores registrados</Dialog.Title>
      <Dialog.Description>Selecciona un tutor para editarlo.</Dialog.Description>
    </Dialog.Header>

    <div class="flex flex-col gap-2 max-h-[400px] overflow-y-auto py-2">
      {#if tutors.length === 0}
        <p class="text-sm text-muted-foreground text-center py-6">Sin tutores registrados</p>
      {:else}
        {#each tutors as tutor (tutor.curp)}
          <div class="flex items-center justify-between gap-4 rounded-md border px-4 py-3 hover:bg-muted/40 transition-colors">
            <div class="flex flex-col">
              <span class="text-sm font-medium text-foreground">
                {tutor.nombres} {tutor.apellidoPaterno} {tutor.apellidoMaterno}
              </span>
              <span class="text-xs text-muted-foreground">{tutor.parentesco}</span>
            </div>
            <Button size="sm" variant="outline" onclick={() => onSelectTutor(tutor)}>
              Editar
            </Button>
          </div>
        {/each}
      {/if}
    </div>
  </Dialog.Content>
</Dialog.Root>