<script lang="ts">
  import { Button } from '$lib/components/ui/button/index.js';
  import * as Table from '$lib/components/ui/table/index.js';
  import {Badge} from '$lib/components/ui/badge/index.js';
  import {Eye, Pencil, ChevronLeft, ChevronRight} from '@lucide/svelte/icons';
  import Filters from '$lib/components/ui/custom/filter-section.svelte';
  import * as Pagination from "$lib/components/ui/pagination/index.js";

  // Estado de la paginación activa
  let currentPage = $state(1);


    // Configuración de campos para Estudiantes
  const camposEstudiantes = [
    { key: 'curp', label: 'CURP', type: 'text', placeholder: 'Ej. COHJ020905HDFRRN02' },
    { key: 'nombre', label: 'Nombre', type: 'text', placeholder: 'Buscar por nombre' },
    { key: 'grado', label: 'Grado', type: 'select', options: [
      { value: '1', label: '1º' },
      { value: '2', label: '2º' },
      { value: '3', label: '3º' },
    ]},
    { key: 'grupo', label: 'Grupo', type: 'select', options: [
      { value: 'A', label: 'A' },
      { value: 'B', label: 'B' },
      { value: 'C', label: 'C' },
      { value: 'D', label: 'D' },
      { value: 'E', label: 'E' },
      { value: 'F', label: 'F' },
    ]},
    { key: 'status', label: 'Estado', type: 'select', options: [
      { value: 'ACTIVO', label: 'Activo' },
      { value: 'EGRESADO', label: 'Egresado'},
      { value: 'BAJA ADMINISTRATIVA', label: 'Baja Administrativa'}
    ]},
  ];

  // Datos mockeados idénticos a tu captura de pantalla
  const estudiantes = [
    { curp: 'LORU080315HSRPRRA1', nombre: 'Uriel López Rodríguez', gradoGrupo: '3°A', estado: 'Activo' },
    { curp: 'DOPT090721MSRMDRA2', nombre: 'Teresa Padilla Domínguez', gradoGrupo: '2°F', estado: 'Activo' },
    { curp: 'PERR100214MSRRSSA3', nombre: 'Rosa María Pérez', gradoGrupo: '2°D', estado: 'Activo' },
    { curp: 'TONE090508HSRRVRA4', nombre: 'Ernesto Torres Navarro', gradoGrupo: '1°A', estado: 'Inactivo' },
    { curp: 'MEYT181023MSRRETS2', nombre: 'Tulio Enrique Méndez Yaniguí', gradoGrupo: '3°A', estado: 'Activo' },
    { curp: 'CAPY091017MSRHRDA6', nombre: 'Yadira Chávez Parra', gradoGrupo: '2°C', estado: 'Activo' },
    { curp: 'GORF080930HSRNLNA7', nombre: 'Fernando Ignacio González Ramírez', gradoGrupo: '2°B', estado: 'Activo' },
    { curp: 'FEMP110412MSRRRLA8', nombre: 'Pamela Fernández Morales', gradoGrupo: '1°E', estado: 'Activo' }
  ];

  const paginas = [1, 2, 3, 4, 5, 6, 7, 8];
</script>

<div class="w-full max-w-7xl mx-auto p-2 flex flex-col gap-4">
  
  <h2 class="text-2xl font-bold text-primary text-center sm:text-left">
    Consultar Estudiantes
  </h2>

  <Filters fields={camposEstudiantes}/>

  <div class="w-full border border-gray-200 rounded-lg shadow-sm bg-white overflow-hidden">
    <Table.Root>
      <Table.Header class="bg-[#be6939] hover:bg-[#be6939]">
        <Table.Row class="hover:bg-transparent border-none">
          <Table.Head class="text-white font-bold text-center h-11 bg-secondary">CURP</Table.Head>
          <Table.Head class="text-white font-bold text-center h-11 bg-secondary">Nombre completo</Table.Head>
          <Table.Head class="text-white font-bold text-center h-11 bg-secondary">Grado y Grupo</Table.Head>
          <Table.Head class="text-white font-bold text-center h-11 bg-secondary">Estado</Table.Head>
          <Table.Head class="text-white font-bold text-center h-11 bg-secondary">Acciones</Table.Head>
        </Table.Row>
      </Table.Header>
      
      <Table.Body>
        {#each estudiantes as item}
          <Table.Row class="border-b border-gray-100 hover:bg-gray-50/80 transition-colors">
            <Table.Cell class="font-mono text-xs text-gray-700 text-center py-3">{item.curp}</Table.Cell>
            <Table.Cell class="text-sm text-gray-800 text-center py-3">{item.nombre}</Table.Cell>
            <Table.Cell class="text-sm text-gray-800 text-center py-3">{item.gradoGrupo}</Table.Cell>
            
            <Table.Cell class="py-3">
              <div class="flex justify-center">
                <Badge 
                  variant={item.estado === 'Activo' ? 'default' : 'danger'}
                  class={item.estado === 'Activo' ? 'bg-[#43a047] hover:bg-[#43a047]/80' : ''}
                >
                  {item.estado}
                </Badge>
              </div>
            </Table.Cell>
            
            <Table.Cell class="py-1.5">
              <div class="flex items-center justify-center gap-0">
                <Button       
                  variant="ghost" 
                  class=" text-primary hover:bg-red-50 px-6" 
                  href="../informacion">
                    <Eye class="w-4 h-4" />
                </Button>
                <Button       
                  variant="ghost" 
                  class=" text-secondary hover:bg-red-50 px-6" 
                  href="../informacion">
                    <Pencil class="w-4 h-4" />
                </Button>
              </div>
            </Table.Cell>
          </Table.Row>
        {/each}
      </Table.Body>
    </Table.Root>
  </div>

<div class="w-full flex justify-center mt-2">
  <Pagination.Root count={100} perPage={10} bind:page={currentPage}>
    {#snippet children({ pages, currentPage: snippetPage })}
      <Pagination.Content>
        <Pagination.Item>
          <Pagination.Previous />
        </Pagination.Item>
        {#each pages as page (page.key)}
          {#if page.type === "ellipsis"}
            <Pagination.Item>
              <Pagination.Ellipsis />
            </Pagination.Item>
          {:else}
            <Pagination.Item>
              <Pagination.Link {page} isActive={currentPage === page.value}>
                {page.value}
              </Pagination.Link>
            </Pagination.Item>
          {/if}
        {/each}
        <Pagination.Item>
          <Pagination.Next />
        </Pagination.Item>
      </Pagination.Content>
    {/snippet}
  </Pagination.Root>
</div>

  <div class="flex justify-end mt-4">
    <Button 
      variant="outline" 
      class="border-primary text-primary hover:bg-red-50 px-6" 
      href="/estudiantes"
    >
      Regresar
    </Button>
  </div>

</div>