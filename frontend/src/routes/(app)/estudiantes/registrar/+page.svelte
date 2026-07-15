<script lang="ts">
  import { Button } from '$lib/components/ui/button/index.js';
  import { Input } from '$lib/components/ui/input/index.js';
  import { Label } from '$lib/components/ui/label/index.js';
  import * as Select from '$lib/components/ui/select/index.js';
  import FormSection from '$lib/components/ui/custom/form-section.svelte';
  import { Info } from '@lucide/svelte/icons';

  // Estados del formulario con Runes de Svelte 5
  let curp = $state('');
  let nombres = $state('Tulio Enrique');
  let apellidoPaterno = $state('Méndez');
  let apellidoMaterno = $state('Yaniguí');
  let grado = $state('');
  let grupo = $state('');
</script>

<div class="w-full max-w-7xl mx-auto p-2">
  <h2 class="text-2xl font-bold text-primary mb-8 text-center sm:text-left">
    Registrar Estudiantes
  </h2>

  <div class="flex flex-col lg:flex-row gap-8 items-start w-full">
    <div class="flex-1 w-full flex flex-col gap-6">
      
      <FormSection title="Datos del estudiante">
        <div class="flex flex-col gap-4 w-full">
          <div class="grid w-full items-center gap-1.5">
            <Label for="curp" class="text-xs text-gray-600">CURP</Label>
            <Input type="text" id="curp" placeholder="XXXX000000XXXXXXX0" bind:value={curp} class="w-full bg-white uppercase" />
          </div>

          <div class="grid grid-cols-1 md:grid-cols-3 gap-4 w-full">
            <div class="grid items-center gap-1.5">
              <Label for="nombres" class="text-xs text-gray-600">Nombres</Label>
              <Input type="text" id="nombres" bind:value={nombres} class="bg-white" />
            </div>
            <div class="grid items-center gap-1.5">
              <Label for="paterno" class="text-xs text-gray-600">Apellido Paterno</Label>
              <Input type="text" id="paterno" bind:value={apellidoPaterno} class="bg-white" />
            </div>
            <div class="grid items-center gap-1.5">
              <Label for="materno" class="text-xs text-gray-600">Apellido Materno</Label>
              <Input type="text" id="materno" bind:value={apellidoMaterno} class="bg-white" />
            </div>
          </div>
        </div>
      </FormSection>

      <FormSection title="Datos institucionales">
        <div class="grid grid-cols-1 md:grid-cols-2 gap-4 w-full">
          <div class="grid items-center gap-1.5">
            <Label for="grado" class="text-xs text-gray-600">Grado</Label>
            <Select.Root type="single" bind:value={grado}>
              <Select.Trigger class="bg-white">
                {grado || "Seleccione un grado"}
              </Select.Trigger>
              <Select.Content>
                <Select.Item value="1">1° Año</Select.Item>
                <Select.Item value="2">2° Año</Select.Item>
                <Select.Item value="3">3° Año</Select.Item>
              </Select.Content>
            </Select.Root>
          </div>

          <div class="grid items-center gap-1.5">
            <Label for="grupo" class="text-xs text-gray-600">Grupo</Label>
            <Select.Root type="single" bind:value={grupo}>
              <Select.Trigger class="bg-white">
                {grupo || "Seleccione un grupo"}
              </Select.Trigger>
              <Select.Content>
                <Select.Item value="A">Grupo A</Select.Item>
                <Select.Item value="B">Grupo B</Select.Item>
                <Select.Item value="C">Grupo C</Select.Item>
              </Select.Content>
            </Select.Root>
          </div>
        </div>
      </FormSection>

      <FormSection 
        title="Subir de manera masiva" 
        icon={Info}
        tooltip="En caso de tener un archivo PDF, Excel o CSV, puedes ignorar el formulario de arriba."
      >
        <div class="flex flex-col md:flex-row items-stretch gap-4 w-full mt-2">
          <div class="flex-1 flex gap-2 items-end">
            <Input type="file" class="bg-white flex-1 cursor-pointer" />
            
            <Button class="bg-info hover:opacity-90 text-info-foreground px-6 transition-opacity">
              Subir archivo
            </Button>
          </div>
        </div>
      </FormSection>

      <div class="flex justify-end gap-4 mt-8 w-full border-t pt-4">
        <Button variant="outline" class="border-primary text-primary hover:bg-red-50 px-6" href="/estudiantes">
          Regresar
        </Button>
        <Button class="bg-primary hover:bg-primary/90 text-white px-6">
          Registrar estudiantes
        </Button>
      </div>

    </div>
  </div>
</div>