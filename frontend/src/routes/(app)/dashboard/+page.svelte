<script lang="ts">
  import { Button } from '$lib/components/ui/button/index.js';
  import { Badge } from '$lib/components/ui/badge/index.js';
  import Loader2 from '@lucide/svelte/icons/loader-2';
  import {
    FileText, Users, GraduationCap, AlertTriangle, TrendingUp,
    Plus, ClipboardList, Send, UserPlus,
    CheckCircle2, Clock, AlertCircle, Calendar, ArrowRight, Activity,
    BookOpen, BarChart3, PieChart,
  } from '@lucide/svelte/icons';
  import { auth } from '../../../lib/stores/auth.ts';
  import {
    incidenciasApi, estudiantesApi, canalizacionesApi, expedientesApi,
  } from '../../../lib/api/endpoints.ts';
  import { ApiError } from '../../../lib/api/errors.ts';
  import type { Incidencia, Estudiante, Canalizacion, Expediente } from '../../../lib/types/api.ts';

  // ============================================================
  // Estado
  // ============================================================
  let incidencias = $state<Incidencia[]>([]);
  let estudiantes = $state<Estudiante[]>([]);
  let canalizaciones = $state<Canalizacion[]>([]);
  let expedientes = $state<Expediente[]>([]);
  let cargando = $state(true);
  let error = $state('');

  // ============================================================
  // Rol actual
  // ============================================================
  const rol = $derived($auth.rol ?? 'DOCENTE');
  const nombre = $derived($auth.nombre ?? 'Usuario');

  const saludo = $derived.by(() => {
    const h = new Date().getHours();
    if (h < 12) return 'Buenos días';
    if (h < 19) return 'Buenas tardes';
    return 'Buenas noches';
  });

  const rolLabel = $derived.by(() => {
    switch (rol) {
      case 'DIRECTIVO': return 'Directivo';
      case 'PREFECTO': return 'Prefecto';
      case 'DOCENTE': return 'Docente';
      case 'TRABAJADOR_SOCIAL': return 'Trabajador Social';
      default: return rol;
    }
  });

  // ============================================================
  // Métricas generales
  // ============================================================
  const totalIncidencias = $derived(incidencias.length);
  const incidenciasPendientes = $derived(incidencias.filter(i => i.estado === 'PENDIENTE').length);
  const incidenciasValidadas = $derived(incidencias.filter(i => i.estado === 'VALIDADO').length);
  const totalEstudiantes = $derived(estudiantes.length);
  const totalCanalizaciones = $derived(canalizaciones.length);
  const canalizacionesActivas = $derived(
    canalizaciones.filter(c => c.estado !== 'COMPLETADA' && c.estado !== 'CANCELADA').length
  );

  const porSeveridad = $derived.by(() => {
    const counts = { Leve: 0, Moderado: 0, Grave: 0, MuyGrave: 0 };
    for (const i of incidencias) {
      if (i.nivelSeveridad in counts) counts[i.nivelSeveridad as keyof typeof counts]++;
    }
    return counts;
  });

  const maxSeveridad = $derived(Math.max(1, ...Object.values(porSeveridad)));

  const porEstado = $derived.by(() => {
    const counts: Record<string, number> = {};
    for (const i of incidencias) {
      counts[i.estado] = (counts[i.estado] ?? 0) + 1;
    }
    return counts;
  });

  const porGrado = $derived.by(() => {
    const counts = { '1': 0, '2': 0, '3': 0 };
    for (const e of estudiantes) {
      if (e.grado in counts) counts[e.grado as keyof typeof counts]++;
    }
    return counts;
  });

  const incidenciasRecientes = $derived(
    [...incidencias]
      .sort((a, b) => new Date(b.fecha).getTime() - new Date(a.fecha).getTime())
      .slice(0, 5)
  );

  const alertas = $derived(
    incidencias.filter(
      i => (i.nivelSeveridad === 'Grave' || i.nivelSeveridad === 'MuyGrave') && i.estado === 'PENDIENTE'
    ).slice(0, 3)
  );

  // ============================================================
  // Carga paralela
  // ============================================================
  async function cargar() {
    cargando = true;
    error = '';
    try {
      const [incRes, estRes, canRes, expRes] = await Promise.allSettled([
        incidenciasApi.listar(),
        estudiantesApi.listar(),
        canalizacionesApi.listar(),
        expedientesApi.listar(),
      ]);

      if (incRes.status === 'fulfilled') incidencias = incRes.value.data ?? [];
      if (estRes.status === 'fulfilled') estudiantes = estRes.value.data ?? [];
      if (canRes.status === 'fulfilled') canalizaciones = canRes.value.data ?? [];
      if (expRes.status === 'fulfilled') expedientes = expRes.value.data ?? [];

      if (
        incRes.status === 'rejected' &&
        estRes.status === 'rejected' &&
        canRes.status === 'rejected' &&
        expRes.status === 'rejected'
      ) {
        error = 'No se pudieron cargar los datos del panel.';
      }
    } catch (err) {
      error = err instanceof ApiError ? err.message : 'Error al cargar el panel';
    } finally {
      cargando = false;
    }
  }

  $effect(() => {
    cargar();
  });

  // ============================================================
  // Accesos rápidos por rol
  // ============================================================
  type Acceso = {
    label: string;
    descripcion: string;
    href: string;
    icon: any;
    color: 'primary' | 'secondary' | 'emerald' | 'amber' | 'blue';
  };

  const accesos = $derived.by<Acceso[]>(() => {
    const comun: Acceso[] = [
      {
        label: 'Consultar incidencias',
        descripcion: 'Ver todas las incidencias registradas',
        href: '/incidencias',
        icon: FileText,
        color: 'primary',
      },
    ];

    if (rol === 'DIRECTIVO') {
      return [
        ...comun,
        {
          label: 'Personal',
          descripcion: 'Gestionar al personal escolar',
          href: '/personal',
          icon: Users,
          color: 'secondary',
        },
        {
          label: 'Estudiantes',
          descripcion: 'Registrar y consultar estudiantes',
          href: '/estudiantes',
          icon: GraduationCap,
          color: 'blue',
        },
        {
          label: 'Canalizaciones',
          descripcion: 'Seguimiento de casos',
          href: '/canalizaciones',
          icon: ClipboardList,
          color: 'amber',
        },
        {
          label: 'Expedientes',
          descripcion: 'Expedientes únicos',
          href: '/expedientes',
          icon: BookOpen,
          color: 'emerald',
        },
      ];
    }

    if (rol === 'PREFECTO') {
      return [
        {
          label: 'Crear incidencia',
          descripcion: 'Registrar una nueva incidencia',
          href: '/incidencias/crear',
          icon: Plus,
          color: 'primary',
        },
        {
          label: 'Validar incidencias',
          descripcion: 'Revisar y validar incidencias pendientes',
          href: '/incidencias/validar',
          icon: CheckCircle2,
          color: 'emerald',
        },
        ...comun,
        {
          label: 'Canalizaciones',
          descripcion: 'Seguimiento de casos',
          href: '/canalizaciones',
          icon: ClipboardList,
          color: 'amber',
        },
      ];
    }

    if (rol === 'DOCENTE') {
      return [
        {
          label: 'Crear incidencia',
          descripcion: 'Registrar una nueva incidencia',
          href: '/incidencias/crear',
          icon: Plus,
          color: 'primary',
        },
        ...comun,
        {
          label: 'Mis estudiantes',
          descripcion: 'Consultar el listado de estudiantes',
          href: '/estudiantes',
          icon: GraduationCap,
          color: 'blue',
        },
      ];
    }

    if (rol === 'TRABAJADOR_SOCIAL') {
      return [
        {
          label: 'Canalizaciones',
          descripcion: 'Gestionar casos canalizados',
          href: '/canalizaciones/seguimiento',
          icon: ClipboardList,
          color: 'primary',
        },
        {
          label: 'Nueva canalización',
          descripcion: 'Registrar una canalización',
          href: '/canalizaciones/crear',
          icon: Send,
          color: 'secondary',
        },
        ...comun,
        {
          label: 'Expedientes',
          descripcion: 'Expedientes únicos de estudiantes',
          href: '/expedientes',
          icon: BookOpen,
          color: 'emerald',
        },
      ];
    }

    return comun;
  });

  // ============================================================
  // Helpers
  // ============================================================
  function formatearFechaRelativa(iso: string | undefined) {
    if (!iso) return '—';
    const d = new Date(iso);
    const diff = Date.now() - d.getTime();
    const min = Math.floor(diff / 60000);
    const hrs = Math.floor(diff / 3600000);
    const dias = Math.floor(diff / 86400000);
    if (min < 1) return 'ahora mismo';
    if (min < 60) return `hace ${min} min`;
    if (hrs < 24) return `hace ${hrs} h`;
    if (dias < 7) return `hace ${dias} d`;
    return d.toLocaleDateString('es-MX', { day: '2-digit', month: 'short' });
  }

  function colorSeveridad(sev: string) {
    switch (sev) {
      case 'Leve': return { bg: 'bg-amber-400', text: 'text-amber-700', soft: 'bg-amber-50' };
      case 'Moderado': return { bg: 'bg-orange-500', text: 'text-orange-700', soft: 'bg-orange-50' };
      case 'Grave': return { bg: 'bg-rose-500', text: 'text-rose-700', soft: 'bg-rose-50' };
      case 'MuyGrave': return { bg: 'bg-primary', text: 'text-primary', soft: 'bg-primary/5' };
      default: return { bg: 'bg-slate-400', text: 'text-slate-700', soft: 'bg-slate-50' };
    }
  }

  function colorEstado(estado: string) {
    switch (estado) {
      case 'PENDIENTE': return 'bg-amber-100 text-amber-700';
      case 'VALIDADO': return 'bg-emerald-100 text-emerald-700';
      case 'CERRADO': return 'bg-slate-100 text-slate-600';
      default: return 'bg-slate-100 text-slate-600';
    }
  }

  const colorAcceso: Record<string, { bg: string; ring: string; icon: string }> = {
    primary:   { bg: 'bg-primary/10',   ring: 'ring-primary/15',   icon: 'text-primary' },
    secondary: { bg: 'bg-secondary/10', ring: 'ring-secondary/15', icon: 'text-secondary' },
    emerald:   { bg: 'bg-emerald-50',   ring: 'ring-emerald-200',  icon: 'text-emerald-600' },
    amber:     { bg: 'bg-amber-50',     ring: 'ring-amber-200',    icon: 'text-amber-600' },
    blue:      { bg: 'bg-blue-50',      ring: 'ring-blue-200',     icon: 'text-blue-600' },
  };
</script>

<div class="w-full max-w-7xl mx-auto p-2 flex flex-col gap-5">

  <!-- ENCABEZADO -->
  <div class="flex items-start justify-between gap-4 flex-wrap">
    <div>
      <h1 class="text-2xl font-bold text-primary">
        {saludo}, {nombre.split(' ')[0]}
      </h1>
      <p class="text-sm text-slate-500 mt-0.5 flex items-center gap-2 flex-wrap">
        <Badge class="bg-primary/10 text-primary border-transparent">
          {rolLabel}
        </Badge>
        <span class="flex items-center gap-1 text-xs">
          <Calendar class="size-3" />
          {new Date().toLocaleDateString('es-MX', {
            weekday: 'long', day: 'numeric', month: 'long', year: 'numeric'
          })}
        </span>
      </p>
    </div>

    <div class="flex items-center gap-2">
      {#if rol === 'PREFECTO' || rol === 'DOCENTE'}
        <Button href="/incidencias/crear" class="gap-2">
          <Plus class="size-4" /> Nueva incidencia
        </Button>
      {:else if rol === 'TRABAJADOR_SOCIAL'}
        <Button href="/canalizaciones/crear" class="gap-2">
          <Send class="size-4" /> Nueva canalización
        </Button>
      {:else if rol === 'DIRECTIVO'}
        <Button href="/personal" class="gap-2">
          <UserPlus class="size-4" /> Gestionar personal
        </Button>
      {/if}
    </div>
  </div>

  {#if error}
    <div class="rounded-md border border-destructive/30 bg-destructive/10 px-4 py-3 text-sm text-destructive flex items-center gap-2">
      <AlertTriangle class="size-4" />
      {error}
    </div>
  {/if}

  {#if cargando}
    <div class="flex items-center justify-center gap-2 py-20 text-sm text-muted-foreground">
      <Loader2 class="size-4 animate-spin" /> Cargando panel…
    </div>
  {:else}
    <!-- KPIs -->
    <div class="grid grid-cols-2 lg:grid-cols-4 gap-3">

      <div class="rounded-xl border border-slate-200 bg-white shadow-sm p-4 flex flex-col gap-3">
        <div class="flex items-center justify-between">
          <div class="flex items-center justify-center size-10 rounded-lg bg-primary/10">
            <FileText class="size-5 text-primary" />
          </div>
          <span class="text-[10px] font-semibold uppercase tracking-wider text-slate-400">
            Incidencias
          </span>
        </div>
        <div>
          <p class="text-2xl font-bold text-slate-800">{totalIncidencias}</p>
          <p class="text-xs text-slate-500 mt-0.5">
            <span class="text-amber-600 font-semibold">{incidenciasPendientes}</span> pendientes
            · <span class="text-emerald-600 font-semibold">{incidenciasValidadas}</span> validadas
          </p>
        </div>
      </div>

      <div class="rounded-xl border border-slate-200 bg-white shadow-sm p-4 flex flex-col gap-3">
        <div class="flex items-center justify-between">
          <div class="flex items-center justify-center size-10 rounded-lg bg-secondary/10">
            <GraduationCap class="size-5 text-secondary" />
          </div>
          <span class="text-[10px] font-semibold uppercase tracking-wider text-slate-400">
            Estudiantes
          </span>
        </div>
        <div>
          <p class="text-2xl font-bold text-slate-800">{totalEstudiantes}</p>
          <p class="text-xs text-slate-500 mt-0.5">
            1° {porGrado['1']} · 2° {porGrado['2']} · 3° {porGrado['3']}
          </p>
        </div>
      </div>

      <div class="rounded-xl border border-slate-200 bg-white shadow-sm p-4 flex flex-col gap-3">
        <div class="flex items-center justify-between">
          <div class="flex items-center justify-center size-10 rounded-lg bg-amber-50">
            <ClipboardList class="size-5 text-amber-600" />
          </div>
          <span class="text-[10px] font-semibold uppercase tracking-wider text-slate-400">
            Canalizaciones
          </span>
        </div>
        <div>
          <p class="text-2xl font-bold text-slate-800">{totalCanalizaciones}</p>
          <p class="text-xs text-slate-500 mt-0.5">
            <span class="text-amber-600 font-semibold">{canalizacionesActivas}</span> activas
          </p>
        </div>
      </div>

      <div class="rounded-xl border border-slate-200 bg-white shadow-sm p-4 flex flex-col gap-3">
        <div class="flex items-center justify-between">
          <div class="flex items-center justify-center size-10 rounded-lg bg-emerald-50">
            <BookOpen class="size-5 text-emerald-600" />
          </div>
          <span class="text-[10px] font-semibold uppercase tracking-wider text-slate-400">
            Expedientes
          </span>
        </div>
        <div>
          <p class="text-2xl font-bold text-slate-800">{expedientes.length}</p>
          <p class="text-xs text-slate-500 mt-0.5">
            {totalIncidencias > 0 && expedientes.length > 0
              ? ((totalIncidencias / expedientes.length).toFixed(1)) + ' prom. por alumno'
              : 'Sin registros'}
          </p>
        </div>
      </div>
    </div>

    <!-- GRÁFICAS -->
    <div class="grid grid-cols-1 lg:grid-cols-3 gap-4">

      <!-- Por severidad -->
      <div class="rounded-xl border border-slate-200 bg-white shadow-sm p-5 flex flex-col gap-4">
        <div class="flex items-center gap-2">
          <BarChart3 class="size-4 text-primary" />
          <h3 class="text-sm font-bold text-primary">Por severidad</h3>
        </div>

        {#if totalIncidencias === 0}
          <div class="text-xs text-muted-foreground text-center py-6">
            Sin incidencias registradas.
          </div>
        {:else}
          <div class="flex flex-col gap-3">
            {#each Object.entries(porSeveridad) as [sev, count]}
              {@const c = colorSeveridad(sev)}
              <div class="flex flex-col gap-1.5">
                <div class="flex items-center justify-between text-xs">
                  <span class="font-medium text-slate-600">{sev}</span>
                  <span class="font-bold text-slate-800">{count}</span>
                </div>
                <div class="h-2 w-full rounded-full bg-slate-100 overflow-hidden">
                  <div
                    class="h-full rounded-full transition-all duration-500 {c.bg}"
                    style="width: {(count / maxSeveridad) * 100}%"
                  ></div>
                </div>
              </div>
            {/each}
          </div>
        {/if}
      </div>

      <!-- Dona SVG -->
      <div class="rounded-xl border border-slate-200 bg-white shadow-sm p-5 flex flex-col gap-4">
        <div class="flex items-center gap-2">
          <PieChart class="size-4 text-primary" />
          <h3 class="text-sm font-bold text-primary">Alumnos por grado</h3>
        </div>

        {#if totalEstudiantes === 0}
          <div class="text-xs text-muted-foreground text-center py-6">
            Sin estudiantes registrados.
          </div>
        {:else}
          {@const total = Math.max(1, totalEstudiantes)}
          {@const p1 = porGrado['1'] / total}
          {@const p2 = porGrado['2'] / total}
          {@const p3 = porGrado['3'] / total}

          <div class="flex items-center gap-4">
            <svg viewBox="0 0 42 42" class="size-28 -rotate-90 shrink-0">
              <circle
                cx="21" cy="21" r="15.915"
                fill="transparent" stroke="#E5E7EB" stroke-width="6"
              ></circle>

              {#if porGrado['1'] > 0}
                <circle
                  cx="21" cy="21" r="15.915"
                  fill="transparent" stroke="#7A1235" stroke-width="6"
                  stroke-dasharray="{p1 * 100} {100 - p1 * 100}"
                  stroke-dashoffset="0"
                ></circle>
              {/if}

              {#if porGrado['2'] > 0}
                <circle
                  cx="21" cy="21" r="15.915"
                  fill="transparent" stroke="#B84A1E" stroke-width="6"
                  stroke-dasharray="{p2 * 100} {100 - p2 * 100}"
                  stroke-dashoffset="{-p1 * 100}"
                ></circle>
              {/if}

              {#if porGrado['3'] > 0}
                <circle
                  cx="21" cy="21" r="15.915"
                  fill="transparent" stroke="#E5A100" stroke-width="6"
                  stroke-dasharray="{p3 * 100} {100 - p3 * 100}"
                  stroke-dashoffset="{-(p1 + p2) * 100}"
                ></circle>
              {/if}
            </svg>

            <div class="flex flex-col gap-2 text-sm flex-1">
              <div class="flex items-center justify-between gap-2">
                <div class="flex items-center gap-2">
                  <span class="size-2.5 rounded-full" style="background-color: #7A1235"></span>
                  <span class="text-xs text-slate-600">1° grado</span>
                </div>
                <span class="text-xs font-bold text-slate-800">{porGrado['1']}</span>
              </div>
              <div class="flex items-center justify-between gap-2">
                <div class="flex items-center gap-2">
                  <span class="size-2.5 rounded-full" style="background-color: #B84A1E"></span>
                  <span class="text-xs text-slate-600">2° grado</span>
                </div>
                <span class="text-xs font-bold text-slate-800">{porGrado['2']}</span>
              </div>
              <div class="flex items-center justify-between gap-2">
                <div class="flex items-center gap-2">
                  <span class="size-2.5 rounded-full" style="background-color: #E5A100"></span>
                  <span class="text-xs text-slate-600">3° grado</span>
                </div>
                <span class="text-xs font-bold text-slate-800">{porGrado['3']}</span>
              </div>
            </div>
          </div>
        {/if}
      </div>

      <!-- Estado de incidencias -->
      <div class="rounded-xl border border-slate-200 bg-white shadow-sm p-5 flex flex-col gap-4">
        <div class="flex items-center gap-2">
          <Activity class="size-4 text-primary" />
          <h3 class="text-sm font-bold text-primary">Estado de incidencias</h3>
        </div>

        {#if totalIncidencias === 0}
          <div class="text-xs text-muted-foreground text-center py-6">
            Sin incidencias registradas.
          </div>
        {:else}
          <div class="flex flex-col gap-3">
            {#each Object.entries(porEstado) as [estado, count]}
              <div class="flex items-center justify-between rounded-lg bg-slate-50/60 px-3 py-2">
                <div class="flex items-center gap-2">
                  <span class="inline-block text-[10px] font-semibold uppercase tracking-wider
                               px-2 py-0.5 rounded-full {colorEstado(estado)}">
                    {estado}
                  </span>
                </div>
                <span class="text-sm font-bold text-slate-800">{count}</span>
              </div>
            {/each}
          </div>
        {/if}
      </div>
    </div>

    <!-- ACCESOS RÁPIDOS -->
    <div class="flex flex-col gap-3">
      <div class="flex items-center gap-3">
        <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
          <TrendingUp class="size-4 text-primary" />
        </div>
        <h2 class="text-sm font-bold text-slate-700">Accesos rápidos</h2>
        <div class="flex-1 border-b border-slate-200"></div>
      </div>

      <div class="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-3">
        {#each accesos as a (a.href)}
          {@const c = colorAcceso[a.color]}
          <a
            href={a.href}
            class="group rounded-xl border border-slate-200 bg-white shadow-sm
                   p-4 flex flex-col gap-3 hover:shadow-md hover:border-primary/30
                   transition-all duration-150"
          >
            <div class="flex items-center justify-center size-10 rounded-lg
                        ring-1 {c.bg} {c.ring}">
              <a.icon class="size-5 {c.icon}" />
            </div>
            <div class="flex flex-col">
              <span class="text-sm font-semibold text-slate-800 leading-tight
                           group-hover:text-primary transition-colors">
                {a.label}
              </span>
              <span class="text-[11px] text-slate-400 leading-tight mt-0.5">
                {a.descripcion}
              </span>
            </div>
          </a>
        {/each}
      </div>
    </div>

    <!-- ACTIVIDAD + ALERTAS -->
    <div class="grid grid-cols-1 lg:grid-cols-3 gap-4">

      <!-- Actividad reciente -->
      <div class="lg:col-span-2 rounded-xl border border-slate-200 bg-white shadow-sm p-5 flex flex-col gap-4">
        <div class="flex items-center justify-between">
          <div class="flex items-center gap-2">
            <Clock class="size-4 text-primary" />
            <h3 class="text-sm font-bold text-primary">Actividad reciente</h3>
          </div>
          <Button variant="ghost" size="sm" href="/incidencias" class="text-xs gap-1 text-primary hover:bg-primary/5">
            Ver todas <ArrowRight class="size-3" />
          </Button>
        </div>

        {#if incidenciasRecientes.length === 0}
          <div class="text-xs text-muted-foreground text-center py-6">
            Sin actividad registrada.
          </div>
        {:else}
          <div class="flex flex-col gap-1">
            {#each incidenciasRecientes as inc, i (inc.id)}
              {@const c = colorSeveridad(inc.nivelSeveridad)}
              <a
                href="/incidencias/informacion/{inc.folio}"
                class="flex items-center gap-3 rounded-lg px-3 py-2.5 hover:bg-slate-50 transition-colors"
              >
                <div class="flex items-center justify-center size-8 rounded-lg shrink-0 {c.soft}">
                  <FileText class="size-4 {c.text}" />
                </div>
                <div class="flex-1 min-w-0">
                  <div class="flex items-center gap-2 mb-0.5">
                    <span class="font-mono text-[10px] text-primary bg-primary/5 px-1.5 py-0.5 rounded">
                      {inc.folio}
                    </span>
                    <span class="text-[10px] font-semibold uppercase tracking-wider
                                 px-1.5 py-0.5 rounded-full {colorEstado(inc.estado)}">
                      {inc.estado}
                    </span>
                  </div>
                  <p class="text-xs text-slate-700 font-medium truncate">
                    {inc.motivoDescripcion}
                  </p>
                </div>
                <span class="text-[10px] text-slate-400 shrink-0">
                  {formatearFechaRelativa(inc.fecha)}
                </span>
              </a>

              {#if i !== incidenciasRecientes.length - 1}
                <div class="border-b border-slate-100"></div>
              {/if}
            {/each}
          </div>
        {/if}
      </div>

      <!-- Alertas -->
      <div class="rounded-xl border border-slate-200 bg-white shadow-sm p-5 flex flex-col gap-4">
        <div class="flex items-center gap-2">
          <AlertCircle class="size-4 text-rose-500" />
          <h3 class="text-sm font-bold text-slate-800">Requieren atención</h3>
          {#if alertas.length > 0}
            <span class="inline-flex items-center justify-center min-w-5 h-5 px-1.5
                         rounded-full bg-rose-100 text-rose-700 text-[10px] font-bold">
              {alertas.length}
            </span>
          {/if}
        </div>

        {#if alertas.length === 0}
          <div class="flex flex-col items-center justify-center gap-2 py-6 text-center">
            <div class="rounded-full bg-emerald-50 p-2.5">
              <CheckCircle2 class="size-5 text-emerald-600" />
            </div>
            <p class="text-xs text-slate-500">
              Sin alertas. Todo en orden.
            </p>
          </div>
        {:else}
          <div class="flex flex-col gap-2">
            {#each alertas as inc (inc.id)}
              <a
                href="/incidencias/informacion/{inc.folio}"
                class="rounded-lg border border-rose-100 bg-rose-50/50 px-3 py-2.5
                       hover:bg-rose-50 transition-colors flex flex-col gap-1"
              >
                <div class="flex items-center gap-2">
                  <span class="size-1.5 rounded-full bg-rose-500"></span>
                  <span class="font-mono text-[10px] text-rose-700 font-medium">
                    {inc.folio}
                  </span>
                  <span class="text-[10px] font-bold uppercase tracking-wider text-rose-600 ml-auto">
                    {inc.nivelSeveridad}
                  </span>
                </div>
                <p class="text-xs text-slate-700 font-medium line-clamp-1">
                  {inc.motivoDescripcion}
                </p>
              </a>
            {/each}
          </div>

          {#if rol === 'PREFECTO'}
            <Button href="/incidencias/validar" class="gap-2 w-full" size="sm">
              <CheckCircle2 class="size-3.5" /> Ir a validar
            </Button>
          {/if}
        {/if}
      </div>
    </div>
  {/if}
</div>