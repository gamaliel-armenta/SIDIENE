<script lang="ts">
  import * as Popover from '$lib/components/ui/popover/index.js';
  import { Button } from '$lib/components/ui/button/index.js';
  import { Input } from '$lib/components/ui/input/index.js';
  import { Label } from '$lib/components/ui/label/index.js';
  import * as Select from '$lib/components/ui/select/index.js';
  import { Filter, X, Check } from '@lucide/svelte/icons';

  type Field = {
    key: string;
    label: string;
    type: 'text' | 'select';
    placeholder?: string;
    options?: { value: string; label: string }[];
  };

  let {
    fields = [],
    value = $bindable<Record<string, string>>({}),
    onChange = undefined as ((values: Record<string, string>) => void) | undefined,
  }: {
    fields?: Field[];
    /** Estado aplicado (bindable) — el padre puede resetearlo con `value = {}` */
    value?: Record<string, string>;
    onChange?: (values: Record<string, string>) => void;
  } = $props();

  // Draft local: solo vive dentro del popover mientras se edita
  let draft = $state<Record<string, string>>({});
  let abierto = $state(false);

  // Sincronización explícita: al ABRIR copiamos `value` → `draft`
  function handleOpenChange(open: boolean) {
    abierto = open;
    if (open) {
      draft = { ...value };
    }
  }

  const activos = $derived.by(() => {
    let count = 0;
    for (const v of Object.values(value)) {
      if (v && String(v).trim()) count++;
    }
    return count;
  });

  const hayCambiosSinAplicar = $derived.by(() => {
    const keys = new Set([...Object.keys(value), ...Object.keys(draft)]);
    for (const k of keys) {
      if ((value[k] ?? '') !== (draft[k] ?? '')) return true;
    }
    return false;
  });

  function setDraft(key: string, v: string) {
    draft = { ...draft, [key]: v };
  }

  function aplicar() {
    // Escribimos en `value` (que es `filtros` del padre por el bind)
    value = { ...draft };
    onChange?.(value);
    abierto = false;
  }

  function limpiarDraft() {
    draft = {};
  }

  function limpiarAplicado(key: string) {
    const next = { ...value, [key]: '' };
    value = next;
    onChange?.(next);
  }

  function limpiarTodo() {
    draft = {};
    value = {};
    onChange?.({});
    abierto = false;
  }

  function onKeydown(e: KeyboardEvent) {
    if (e.key === 'Enter') {
      e.preventDefault();
      aplicar();
    }
  }

  // Chips derivados del estado `value` (bindable)
  const chipsActivos = $derived.by(() => {
    const chips: { key: string; label: string; display: string }[] = [];
    for (const f of fields) {
      const v = value[f.key];
      if (!v || !String(v).trim()) continue;

      let display = v;
      if (f.type === 'select' && f.options) {
        const found = f.options.find((o) => o.value === v);
        if (found) display = found.label;
      }
      chips.push({ key: f.key, label: f.label, display });
    }
    return chips;
  });
</script>

<div class="flex flex-wrap items-center gap-2">
  <Popover.Root open={abierto} onOpenChange={handleOpenChange}>
    <Popover.Trigger>
      {#snippet child({ props })}
        <Button
          {...props}
          variant="outline"
          size="sm"
          class="gap-2 {activos > 0 ? 'border-primary text-primary hover:bg-primary/5' : ''}"
        >
          <Filter class="size-4" />
          Filtros
          {#if activos > 0}
            <span
              class="inline-flex items-center justify-center min-w-5 h-5 px-1.5
                     rounded-full bg-primary text-white text-[10px] font-bold"
            >
              {activos}
            </span>
          {/if}
        </Button>
      {/snippet}
    </Popover.Trigger>

    <Popover.Content align="end" class="w-80 p-0">
      <div class="flex items-center justify-between px-4 py-3 border-b">
        <span class="text-sm font-semibold text-slate-700">Filtros</span>
        {#if hayCambiosSinAplicar}
          <span class="text-[10px] text-amber-600 font-medium">Cambios sin aplicar</span>
        {:else if activos > 0}
          <button type="button" onclick={limpiarTodo} class="text-xs text-primary hover:underline">
            Limpiar todo
          </button>
        {/if}
      </div>

      <div class="flex flex-col gap-3 p-4 max-h-[400px] overflow-y-auto">
        {#each fields as field (field.key)}
          <div class="grid gap-1.5">
            <Label for="popover-{field.key}" class="text-xs text-gray-600">
              {field.label}
            </Label>

            {#if field.type === 'text'}
              <Input
                id="popover-{field.key}"
                type="text"
                value={draft[field.key] ?? ''}
                oninput={(e) => setDraft(field.key, e.currentTarget.value)}
                onkeydown={onKeydown}
                placeholder={field.placeholder ?? ''}
                class="bg-white h-9"
              />
            {:else if field.type === 'select'}
              <Select.Root
                type="single"
                value={draft[field.key] ?? ''}
                onValueChange={(v) => setDraft(field.key, v)}
              >
                <Select.Trigger class="bg-white h-9">
                  {field.options?.find((o) => o.value === draft[field.key])?.label ?? 'Todos'}
                </Select.Trigger>
                <Select.Content>
                  {#each field.options ?? [] as opt}
                    <Select.Item value={opt.value}>{opt.label}</Select.Item>
                  {/each}
                </Select.Content>
              </Select.Root>
            {/if}
          </div>
        {/each}
      </div>

      <div class="flex items-center justify-between gap-2 px-4 py-3 border-t bg-slate-50/50">
        <Button
          variant="ghost"
          size="sm"
          onclick={limpiarDraft}
          disabled={Object.keys(draft).length === 0}
        >
          Limpiar
        </Button>

        <div class="flex items-center gap-2">
          <Button variant="outline" size="sm" onclick={() => (abierto = false)}>
            Cancelar
          </Button>
          <Button size="sm" onclick={aplicar} disabled={!hayCambiosSinAplicar} class="gap-2">
            <Check class="size-4" />
            Aplicar
          </Button>
        </div>
      </div>
    </Popover.Content>
  </Popover.Root>

  {#each chipsActivos as chip (chip.key)}
    <button
      type="button"
      onclick={() => limpiarAplicado(chip.key)}
      class="inline-flex items-center gap-1.5 text-xs
             bg-primary/10 text-primary
             px-2.5 py-1 rounded-full
             hover:bg-primary/20 transition-colors"
    >
      <span class="font-medium">{chip.label}:</span>
      <span class="text-primary/80">{chip.display}</span>
      <X class="size-3" />
    </button>
  {/each}
</div>