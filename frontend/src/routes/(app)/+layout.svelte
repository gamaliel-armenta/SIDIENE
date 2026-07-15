<script lang="ts">
  import AppSidebar from '$lib/components/ui/sidebar/app-sidebar.svelte';
  import * as Breadcrumb from '$lib/components/ui/breadcrumb/index.js';
  import { Separator } from '$lib/components/ui/separator/index.js';
  import * as Sidebar from '$lib/components/ui/sidebar/index.js';
  import { page } from '$app/stores';

  // Estado del sidebar
  let open = $state(true);

  // Breadcrumbs dinámicos (Svelte 5 con runes)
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
  <div class="min-h-screen flex flex-col bg-gray-50 text-gray-800 font-sans w-full  ">

    <div class="flex flex-1 w-full overflow-hidden">

      <div class="hidden lg:block h-full flex-shrink-0 z-20">
        <Sidebar.Root class="border-r border-gray-200 bg-white h-full" collapsible="icon">
          <AppSidebar />
        </Sidebar.Root>
      </div>

      <Sidebar.Inset class="flex flex-col flex-1 w-full bg-gray-50 overflow-hidden">

        <div class="sticky top-0 z-30 flex flex-col w-full shadow-sm">
          
          <header class="w-full bg-primary text-primary-foreground px-6 py-3 flex items-center justify-between transition-all duration-300">
            <img src="/tec56.svg" alt="Escuela 56" class="h-10 object-contain brightness-0 invert" />
            <div>
              <h1 class="text-sm font-bold tracking-wide leading-tight hidden sm:block">
                Escuela Secundaria Técnica No. 56 “José Luis Osuna Villa”
              </h1>
              <p class="text-xs opacity-80">Proyecto SIDIENE</p>
            </div>
            <div class="flex items-center space-x-4">
              <img src="/gobSonora.svg" alt="Gobierno de Sonora" class="h-8 object-contain brightness-0 invert" />
            </div>
          </header>

          <header class="flex w-full bg-white h-16 shrink-0 items-center gap-2 border-b px-4">
            <Sidebar.Trigger class="-ms-1" />
            <Separator orientation="vertical" class="me-2 h-4" />
            <Breadcrumb.Root>
              <Breadcrumb.List>
                {#each breadcrumbItems as item, index}
                  <Breadcrumb.Item class={index === 0 ? 'hidden md:block' : ''}>
                    {#if item.href}
                      <Breadcrumb.Link href={item.href}>{item.label}</Breadcrumb.Link>
                    {:else}
                      <Breadcrumb.Page>{item.label}</Breadcrumb.Page>
                    {/if}
                  </Breadcrumb.Item>
                  {#if index < breadcrumbItems.length - 1}
                    <Breadcrumb.Separator class="hidden md:block" />
                  {/if}
                {/each}
              </Breadcrumb.List>
            </Breadcrumb.Root>
          </header>

        </div>

        <main class="flex-1 overflow-y-auto p-4 flex flex-col gap-4 pl-8 pt-8">
          <slot />
        </main>

      </Sidebar.Inset>
    </div>
  </div>
</Sidebar.Provider>