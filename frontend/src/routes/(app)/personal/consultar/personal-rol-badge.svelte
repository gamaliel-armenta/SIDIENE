<script lang="ts">
  import {
    ShieldCheck,
    Eye,
    GraduationCap,
    HeartHandshake,
    UserCircle,
  } from '@lucide/svelte/icons';
  import type { Component } from 'svelte';

  let { rol }: { rol: string } = $props();

  const config: Record<string, { label: string; icon: Component; class: string }> = {
    DIRECTIVO: {
      label: 'Directivo',
      icon: ShieldCheck,
      class: 'text-indigo-700 bg-indigo-50 border-indigo-200',
    },
    PREFECTO: {
      label: 'Prefecto',
      icon: Eye,
      class: 'text-purple-700 bg-purple-50 border-purple-200',
    },
    DOCENTE: {
      label: 'Docente',
      icon: GraduationCap,
      class: 'text-blue-700 bg-blue-50 border-blue-200',
    },
    TRABAJADOR_SOCIAL: {
      label: 'Trabajador Social',
      icon: HeartHandshake,
      class: 'text-teal-700 bg-teal-50 border-teal-200',
    },
  };

  const c = $derived(
    config[rol] ?? {
      label: rol,
      icon: UserCircle,
      class: 'text-slate-700 bg-slate-50 border-slate-200',
    }
  );

  const Icon = $derived(c.icon);
</script>

<span
  class="inline-flex items-center gap-1.5 text-xs font-medium
         px-2.5 py-1 rounded-full border whitespace-nowrap
         {c.class}"
>
  <Icon class="size-3.5 shrink-0" />
  {c.label}
</span>