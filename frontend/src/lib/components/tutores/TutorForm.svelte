<script lang="ts" module>
  import type { Student, Tutor } from '$lib/mocks/tutores';
</script>

<script lang="ts">
  import { Button } from '$lib/components/ui/button/index.js';
  import { Input } from '$lib/components/ui/input/index.js';
  import { Label } from '$lib/components/ui/label/index.js';
  import * as Select from '$lib/components/ui/select/index.js';
  import { get } from 'svelte/store';
  import { parentescos, mockFetchStudents } from '$lib/mocks/tutores';
  import StudentSearchModal from './StudentSearchModal.svelte';
  import Loader2 from '@lucide/svelte/icons/loader-2';
  import X from '@lucide/svelte/icons/x';

  let {
    tutor = null as Tutor | null,
    onSave = async (_: any) => {},
    onCancel = () => {},
  }: {
    tutor?: Tutor | null;
    onSave?: (data: any) => void | Promise<void>;
    onCancel?: () => void;
  } = $props();

  const esEdicion = $derived(!!tutor?.curp);

  let curp = $state(tutor?.curp ?? '');
  let nombres = $state(tutor?.nombres ?? '');
  let apellidoPaterno = $state(tutor?.apellidoPaterno ?? '');
  let apellidoMaterno = $state(tutor?.apellidoMaterno ?? '');
  let telefono = $state(tutor?.telefono ?? '');
  let email = $state(tutor?.email ?? '');
  let parentescoId = $state(String(tutor?.parentescoId ?? '1'));

  // Estudiantes asociados
  let selectedStudents = $state<Student[]>([]);
  let modalAbierto = $state(false);
  let filtroGrado = $state('');
  let filtroGrupo = $state('');
  let cargandoBusqueda = $state(false);

  let enviando = $state(false);
  let errorMsg = $state<string | null>(null);

  async function buscarEstudiantes() {
    cargandoBusqueda = true;
    try {
      const res = await mockFetchStudents({ grado: filtroGrado, grupo: filtroGrupo });
      // merge con los ya seleccionados
      const map = new Map<string, Student>();
      for (const s of [...selectedStudents, ...res]) map.set(s.curp, s);
      modalAbierto = true;
      // pasamos todos, el modal filtra los ya seleccionados visualmente
      // (mock simple)
    } finally {
      cargandoBusqueda = false;
    }
  }

  function onStudentToggle(s: Student) {
    const exists = selectedStudents.some((x) => x.curp === s.curp);
    if (exists) selectedStudents = selectedStudents.filter((x) => x.curp !== s.curp);
    else selectedStudents = [...selectedStudents, s];
  }

  function removerEstudiante(curp: string) {
    selectedStudents = selectedStudents.filter((s) => s.curp !== curp);
  }

  function handleSubmit(e: SubmitEvent) {
    e.preventDefault();
    errorMsg = null;

    const curpRegex = /^[A-Z]{4}\d{6}[A-Z]{6}[\dA-Z]{2}$/;
    const phoneRegex = /^\d{10}$/;
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

    if (!curpRegex.test(curp)) return (errorMsg = 'CURP inválido. Ej: BABI041023MSRRYGH0');
    if (!phoneRegex.test(telefono)) return (errorMsg = 'Teléfono debe tener 10 dígitos');
    if (email && !emailRegex.test(email)) return (errorMsg = 'Formato de email inválido');
    if (selectedStudents.length === 0) return (errorMsg = 'Selecciona al menos un estudiante');

    enviando = true;
    Promise.resolve(
      onSave({
        curp,
        nombres,
        apellidoPaterno,
        apellidoMaterno,
        telefono,
        email,
        parentescoId: parseInt(parentescoId, 10),
        estudiantes: selectedStudents.map((s) => s.curp),
      })
    )
      .catch((err: any) => (errorMsg = err?.message ?? 'Error al guardar tutor'))
      .finally(() => (enviando = false));
  }
</script>

<form onsubmit={handleSubmit} class="w-full flex flex-col gap-6">

  {#if errorMsg}
    <div class="rounded-md border border-destructive/30 bg-destructive/10 text-destructive px-4 py-2 text-sm">
      {errorMsg}
    </div>
  {/if}

  <!-- Datos del tutor + Contacto -->
  <div class="grid grid-cols-1 md:grid-cols-2 gap-8">
    <div class="flex flex-col gap-4">

      <div class="grid gap-1.5">
        <Label for="curp" class="text-xs text-gray-600">CURP</Label>
        <Input id="curp" bind:value={curp} disabled={esEdicion}
               placeholder="Ej: BABI041023MSRRYGH0" maxlength={18} class="bg-white uppercase" />
      </div>

      <div class="grid gap-1.5">
        <Label for="nombres" class="text-xs text-gray-600">Nombres</Label>
        <Input id="nombres" bind:value={nombres} disabled={esEdicion} class="bg-white" />
      </div>

      <div class="grid gap-1.5">
        <Label for="paterno" class="text-xs text-gray-600">Apellido Paterno</Label>
        <Input id="paterno" bind:value={apellidoPaterno} disabled={esEdicion} class="bg-white" />
      </div>

      <div class="grid gap-1.5">
        <Label for="materno" class="text-xs text-gray-600">Apellido Materno</Label>
        <Input id="materno" bind:value={apellidoMaterno} disabled={esEdicion} class="bg-white" />
      </div>
    </div>

    <div class="flex flex-col gap-4">

      <div class="grid gap-1.5">
        <Label for="telefono" class="text-xs text-gray-600">Teléfono</Label>
        <Input id="telefono" bind:value={telefono} maxlength={10} type="tel" class="bg-white" />
      </div>

      <div class="grid gap-1.5">
        <Label for="email" class="text-xs text-gray-600">Email</Label>
        <Input id="email" bind:value={email} type="email" placeholder="ejemplo@dominio.com" class="bg-white" />
      </div>

      <div class="grid gap-1.5 w-full">
        <Label for="parentesco" class="text-xs text-gray-600">Parentesco</Label>
        <Select.Root type="single" bind:value={parentescoId}>
          <Select.Trigger class="bg-white">
            {parentescos.find((p) => String(p.id) === parentescoId)?.tipo ?? 'Selecciona'}
          </Select.Trigger>
          <Select.Content>
            {#each parentescos as p}
              <Select.Item value={String(p.id)}>{p.tipo}</Select.Item>
            {/each}
          </Select.Content>
        </Select.Root>
      </div>
    </div>
  </div>

  <!-- Estudiantes a cargo -->
  <div class="flex flex-col gap-4 border-t pt-6">
    <div class="flex flex-col md:flex-row md:items-center md:justify-between gap-4">
      <h3 class="text-primary font-semibold text-sm">Estudiantes a Cargo</h3>

      <div class="flex flex-wrap items-center gap-3">
        <Select.Root type="single" bind:value={filtroGrado}>
          <Select.Trigger class="bg-white w-[130px]">{filtroGrado ? `${filtroGrado}°` : 'Grado'}</Select.Trigger>
          <Select.Content>
            <Select.Item value="">Grado</Select.Item>
            <Select.Item value="1">1°</Select.Item>
            <Select.Item value="2">2°</Select.Item>
            <Select.Item value="3">3°</Select.Item>
          </Select.Content>
        </Select.Root>

        <Select.Root type="single" bind:value={filtroGrupo}>
          <Select.Trigger class="bg-white w-[130px]">{filtroGrupo || 'Grupo'}</Select.Trigger>
          <Select.Content>
            <Select.Item value="">Grupo</Select.Item>
            {#each 'ABCDEF'.split('') as g}
              <Select.Item value={g}>{g}</Select.Item>
            {/each}
          </Select.Content>
        </Select.Root>

        <Button type="button" onclick={buscarEstudiantes} disabled={cargandoBusqueda}>
          {#if cargandoBusqueda}
            <Loader2 class="size-4 animate-spin" /> Buscando…
          {:else}
            Buscar Estudiantes
          {/if}
        </Button>

        {#if selectedStudents.length > 0}
          <span class="text-xs text-muted-foreground">
            {selectedStudents.length} {selectedStudents.length === 1 ? 'estudiante' : 'estudiantes'} seleccionado{selectedStudents.length === 1 ? '' : 's'}
          </span>
        {/if}
      </div>
    </div>

    {#if selectedStudents.length === 0}
      <div class="rounded-md border border-dashed py-8 text-center text-sm text-muted-foreground">
        <p>No hay estudiantes seleccionados</p>
        <p class="text-xs mt-1">Elige grado y grupo, y presiona "Buscar Estudiantes".</p>
      </div>
    {:else}
      <ul class="flex flex-col gap-2">
        {#each selectedStudents as s (s.curp)}
          <li class="flex items-center justify-between gap-4 rounded-md border px-4 py-2">
            <div class="flex flex-col">
              <span class="text-sm font-medium">{s.nombres} {s.apellidoPaterno} {s.apellidoMaterno}</span>
              <span class="text-xs text-muted-foreground">{s.grado}°-{s.grupo} · {s.curp}</span>
            </div>
            <button
              type="button"
              onclick={() => removerEstudiante(s.curp)}
              class="rounded-full p-1 hover:bg-destructive/10 text-destructive"
              aria-label="Remover estudiante"
            >
              <X class="size-4" />
            </button>
          </li>
        {/each}
      </ul>
    {/if}
  </div>

  <!-- Acciones -->
  <div class="flex justify-end gap-4 mt-4 border-t pt-4">
    <Button type="button" variant="outline" class="border-primary text-primary hover:bg-red-50 px-6" onclick={onCancel}>
      Regresar
    </Button>
    <Button type="submit" disabled={enviando} class="gap-2">
      {#if enviando}
        <Loader2 class="size-4 animate-spin" /> Guardando…
      {:else if esEdicion}
        Actualizar Tutor
      {:else}
        Registrar Tutor
      {/if}
    </Button>
  </div>
</form>

<!-- Modal de búsqueda -->
<StudentSearchModal
  bind:isOpen={modalAbierto}
  multiple
  selectedCurps={selectedStudents.map((s) => s.curp)}
  onSelect={onStudentToggle}
/>