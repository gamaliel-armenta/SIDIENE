<script lang="ts">
  import { Button } from '$lib/components/ui/button/index.js';
  import { Label } from '$lib/components/ui/label/index.js';
  import { Textarea } from '$lib/components/ui/textarea/index.js';
  import * as Select from '$lib/components/ui/select/index.js';
  import Loader2 from '@lucide/svelte/icons/loader-2';

  export type AgreementInput = {
    id_acuerdo?: string;
    descripcion: string;
    estatus: 'ABIERTO' | 'EN PROCESO' | 'COMPLETADO';
    fecha_creacion: string;
    id_incidencia: string;
  };

  let {
    initialData = undefined as AgreementInput | undefined,
    onSubmit = (_: AgreementInput) => {},
    enviando = false,
  }: {
    initialData?: AgreementInput;
    onSubmit?: (data: AgreementInput) => void;
    enviando?: boolean;
  } = $props();

  const estatusOptions = [
    { value: 'ABIERTO', label: 'Abierto' },
    { value: 'EN PROCESO', label: 'En Proceso' },
    { value: 'COMPLETADO', label: 'Completado' },
  ] as const;

  let descripcion = $state(initialData?.descripcion ?? '');
  let estatus = $state<string>(initialData?.estatus ?? 'ABIERTO');

  function handleSubmit(e: SubmitEvent) {
    e.preventDefault();
    const validEstatus = estatusOptions.some((o) => o.value === estatus)
      ? (estatus as AgreementInput['estatus'])
      : 'ABIERTO';

    onSubmit({
      descripcion,
      estatus: validEstatus,
      id_acuerdo: initialData?.id_acuerdo ?? '',
      fecha_creacion: new Date().toISOString(),
      id_incidencia: initialData?.id_incidencia ?? '',
    });
  }
</script>

<form onsubmit={handleSubmit} class="flex flex-col gap-5 border-t pt-6">
  <div class="flex items-center gap-4">
    <h3 class="text-primary font-semibold text-sm whitespace-nowrap">
      - Nuevo acuerdo
    </h3>
    <div class="flex-1 border-b border-gray-200"></div>
  </div>

  <div class="grid gap-1.5">
    <Label for="descripcion" class="text-xs text-gray-600">Descripción del Acuerdo</Label>
    <Textarea
      id="descripcion"
      bind:value={descripcion}
      placeholder="Descripción del acuerdo"
      required
      rows={4}
      class="bg-white"
    />
  </div>

  <div class="grid gap-1.5 max-w-xs">
    <Label for="estatus" class="text-xs text-gray-600">Estatus</Label>
    <Select.Root type="single" bind:value={estatus}>
      <Select.Trigger class="bg-white">
        {estatusOptions.find((o) => o.value === estatus)?.label ?? 'Selecciona'}
      </Select.Trigger>
      <Select.Content>
        {#each estatusOptions as o}
          <Select.Item value={o.value}>{o.label}</Select.Item>
        {/each}
      </Select.Content>
    </Select.Root>
  </div>

  <div class="flex justify-end">
    <Button type="submit" disabled={enviando} class="gap-2 px-6">
      {#if enviando}
        <Loader2 class="size-4 animate-spin" /> Guardando…
      {:else}
        Guardar Acuerdo
      {/if}
    </Button>
  </div>
</form>