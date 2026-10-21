<script lang="ts">
  import { page } from '$app/stores';
  import { Button } from '$lib/components/ui/button/index.js';

  const tabs = [
    { label: 'Consultar',  href: '/expedientes' },
    { label: 'Actualizar', href: '/expedientes/actualizar' },
    { label: 'Exportar',   href: '/expedientes/exportar' },
  ];

  let path = $derived($page.url.pathname);
</script>