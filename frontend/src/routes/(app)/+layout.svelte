<script lang="ts">
  import AppSidebar from '$lib/components/ui/sidebar/app-sidebar.svelte';
  import * as Breadcrumb from '$lib/components/ui/breadcrumb/index.js';
  import { Separator } from '$lib/components/ui/separator/index.js';
  import * as Sidebar from '$lib/components/ui/sidebar/index.js';
  import * as DropdownMenu from '$lib/components/ui/dropdown-menu/index.js';
  import { Button } from '$lib/components/ui/button/index.js';
  import { page } from '$app/stores';
  import { theme } from '../../lib/stores/theme.ts';
  import { Sun, Moon, Monitor, Palette } from '@lucide/svelte/icons';

  // Estado del sidebar
  let open = $state(true);

  // Breadcrumbs dinámicos
  let pathSegments = $derived($page.url.pathname.split('/').filter(Boolean));
  let breadcrumbItems = $derived.by(() => {
    if (pathSegments.length === 0) {
      return [{ label: 'Dashboard', href: undefined, active: true }];
    }
    return pathSegments.map((seg, i) => {
      const label = seg.charAt(0).toUpperCase() + seg.slice(1);
      const href = i < pathSegments.length - 1
        ? '/' + pathSegments.slice(0, i + 1).join('/')
        : undefined;
      return { label, href, active: i === pathSegments.length - 1 };
    });
  });
</script>

<Sidebar.Provider open={open} onOpenChange={(value) => open = value}>
  <div class="min-h-screen flex flex-col bg-slate-50 dark:bg-slate-950 text-slate-800 dark:text-slate-100 font-sans w-full transition-colors duration-300">

    <div class="flex flex-1 w-full overflow-hidden">

      <div class="hidden lg:block h-full flex-shrink-0 z-20">
        <Sidebar.Root
          class="border-r border-slate-200 dark:border-slate-800
                 bg-white dark:bg-slate-900 h-full transition-colors duration-300"
          collapsible="icon"
        >
          <AppSidebar />
        </Sidebar.Root>
      </div>

      <Sidebar.Inset class="flex flex-col flex-1 w-full bg-slate-50 dark:bg-slate-950 overflow-hidden transition-colors duration-300">

        <div class="sticky top-0 z-30 flex flex-col w-full shadow-sm">

          <!-- Banner institucional -->
          <header class="w-full bg-primary dark:bg-primary text-primary-foreground px-6 py-3 flex items-center justify-between transition-all duration-300">
            <img
              src="/tec56.svg"
              alt="Escuela 56"
              class="h-10 object-contain brightness-0 invert"
            />
            <div>
              <h1 class="text-sm font-bold tracking-wide leading-tight hidden sm:block">
                Escuela Secundaria Técnica No. 56 "José Luis Osuna Villa"
              </h1>
              <p class="text-xs opacity-80">Proyecto SIDIENE</p>
            </div>
            <div class="flex items-center space-x-4">
              <img
                src="/gobSonora.svg"
                alt="Gobierno de Sonora"
                class="h-8 object-contain brightness-0 invert"
              />
            </div>
          </header>

          <!-- Barra de navegación -->
          <header class="flex w-full bg-white dark:bg-slate-900 h-16 shrink-0 items-center gap-2
                         border-b border-slate-200 dark:border-slate-800 px-4
                         transition-colors duration-300">
            <Sidebar.Trigger class="-ms-1" />
            <Separator orientation="vertical" class="me-2 h-4 dark:bg-slate-700" />

            <Breadcrumb.Root class="flex-1">
              <Breadcrumb.List>
                {#each breadcrumbItems as item, index}
                  <Breadcrumb.Item class={index === 0 ? 'hidden md:block' : ''}>
                    {#if item.href}
                      <Breadcrumb.Link href={item.href} class="dark:text-slate-300">
                        {item.label}
                      </Breadcrumb.Link>
                    {:else}
                      <Breadcrumb.Page class="dark:text-slate-100">
                        {item.label}
                      </Breadcrumb.Page>
                    {/if}
                  </Breadcrumb.Item>
                  {#if index < breadcrumbItems.length - 1}
                    <Breadcrumb.Separator class="hidden md:block dark:text-slate-600" />
                  {/if}
                {/each}
              </Breadcrumb.List>
            </Breadcrumb.Root>

            <!-- Toggle de tema -->
            <DropdownMenu.Root>
              <DropdownMenu.Trigger>
                {#snippet child({ props })}
                  <Button
                    {...props}
                    variant="ghost"
                    size="icon"
                    class="size-9 rounded-lg text-slate-500 hover:text-slate-800
                           hover:bg-slate-100
                           dark:text-slate-400 dark:hover:text-slate-100 dark:hover:bg-slate-800"
                    aria-label="Cambiar tema"
                  >
                    <!-- Ícono según tema actual -->
                    <Sun class="size-4 hidden dark:block" />
                    <Moon class="size-4 block dark:hidden" />
                  </Button>
                {/snippet}
              </DropdownMenu.Trigger>

              <DropdownMenu.Content align="end" class="w-40">
                <DropdownMenu.Item
                  class="gap-2 cursor-pointer"
                  onclick={() => theme.set('light')}
                >
                  <Sun class="size-4 text-amber-500" />
                  Claro
                </DropdownMenu.Item>
                <DropdownMenu.Item
                  class="gap-2 cursor-pointer"
                  onclick={() => theme.set('dark')}
                >
                  <Moon class="size-4 text-indigo-400" />
                  Oscuro
                </DropdownMenu.Item>
                <DropdownMenu.Item
                  class="gap-2 cursor-pointer"
                  onclick={() => theme.set('system')}
                >
                  <Monitor class="size-4 text-slate-400" />
                  Sistema
                </DropdownMenu.Item>
              </DropdownMenu.Content>
            </DropdownMenu.Root>
          </header>

        </div>

        <main class="flex-1 overflow-y-auto p-4 flex flex-col gap-4 pl-8 pt-8">
          <slot />
        </main>

      </Sidebar.Inset>
    </div>
  </div>
</Sidebar.Provider>