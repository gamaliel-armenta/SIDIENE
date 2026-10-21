<script lang="ts">
  import { page } from '$app/stores';
  import { goto } from '$app/navigation';
  import { Button } from '$lib/components/ui/button/index.js';
  import { Badge } from '$lib/components/ui/badge/index.js';
  import {
    Eye, Pencil, UserCircle, Phone, Mail, Briefcase,
    ShieldCheck, Calendar, FileText, BellRing, Loader2,
    IdCard, UserCog, Lock, Clock,
  } from '@lucide/svelte/icons';
  import EmptyState from '$lib/components/EmptyState.svelte';
  import { personalApi } from '../../../../../lib/api/endpoints.ts';
  import { ApiError } from '../../../../../lib/api/errors.ts';
  import { ROL_LABELS, FUNCIONES_POR_ROL } from '../../../../../lib/utils/personal.ts';
  import type { Personal } from '../../../../../lib/types/api.ts';

  const curp = $derived($page.params.curp);

  let personal = $state<Personal | null>(null);
  let cargando = $state(true);
  let error = $state('');

  const nombreCompleto = $derived(
    personal
      ? `${personal.nombres} ${personal.apellidoPaterno} ${personal.apellidoMaterno ?? ''}`.trim()
      : ''
  );

  const iniciales = $derived(
    personal ? `${personal.nombres[0] ?? ''}${personal.apellidoPaterno[0] ?? ''}`.toUpperCase() : '?'
  );

  const funciones = $derived(personal ? FUNCIONES_POR_ROL[personal.rol] : []);

  const estadoBadge: Record<string, string> = {
    ACTIVO: 'bg-emerald-100 text-emerald-700 border border-emerald-200 dark:bg-emerald-950 dark:text-emerald-300 dark:border-emerald-900',
    INACTIVO: 'bg-amber-100 text-amber-700 border border-amber-200 dark:bg-amber-950 dark:text-amber-300 dark:border-amber-900',
    JUBILADO: 'bg-slate-100 text-slate-600 border border-slate-200 dark:bg-slate-800 dark:text-slate-300 dark:border-slate-700',
  };

  function formatearFecha(iso: string | undefined) {
    if (!iso) return '—';
    return new Date(iso).toLocaleDateString('es-MX', {
      day: '2-digit', month: 'short', year: 'numeric'
    });
  }

  function formatearFechaHora(iso: string | undefined) {
    if (!iso) return '—';
    return new Date(iso).toLocaleString('es-MX', {
      day: '2-digit', month: 'short', year: 'numeric',
      hour: '2-digit', minute: '2-digit',
    });
  }

  $effect(() => {
    if (!curp) return;
    cargando = true;
    error = '';
    personalApi.obtener(curp)
      .then((res) => (personal = res.data))
      .catch((err) => {
        error = err instanceof ApiError ? err.message : 'Error al cargar';
      })
      .finally(() => (cargando = false));
  });
</script>

<div class="w-full max-w-7xl mx-auto p-2 flex flex-col gap-5">

  <!-- HEADER -->
  <div class="flex items-center gap-3">
    <div class="flex items-center justify-center size-9 rounded-xl bg-primary/10">
      <UserCog class="size-5 text-primary" />
    </div>
    <div>
      <h2 class="text-xl font-bold text-primary">Información del Personal</h2>
      <p class="text-xs text-slate-500 dark:text-slate-400">
        Consulta los datos personales, institucionales y funciones del rol
      </p>
    </div>
  </div>

  {#if cargando}
    <div class="flex items-center justify-center gap-2 py-16 text-sm text-muted-foreground">
      <Loader2 class="size-4 animate-spin" /> Cargando información…
    </div>
  {:else if error || !personal}
    <EmptyState icono="documento" variante="error"
      titulo="No pudimos cargar la información"
      descripcion={error || 'No se encontró al integrante del personal.'}
      accionLabel="Reintentar" onAccion={() => goto('/dashboard')} />
  {:else}
    <div class="flex flex-col lg:flex-row gap-6 items-start w-full">
      <div class="flex-1 w-full flex flex-col gap-5 lg:w-2/3">

        <!-- ============================================================
             CARD: DATOS PERSONALES
             ============================================================ -->
        <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
            <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
              <UserCircle class="size-4 text-primary" />
            </div>
            <div class="flex-1">
              <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100">Datos personales</h3>
              <p class="text-[11px] text-slate-500 dark:text-slate-400">
                Información de identidad del integrante
              </p>
            </div>
          </div>

          <div class="p-6 flex flex-col gap-6">
            <div class="rounded-xl border border-primary/20 bg-primary/5 p-4">
              <div class="flex items-center gap-3">
                <div class="flex items-center justify-center size-12 rounded-full shrink-0
                            bg-linear-to-br from-primary to-primary/70
                            text-white font-bold ring-2 ring-white dark:ring-slate-900">
                  {iniciales}
                </div>
                <div class="flex-1 min-w-0">
                  <p class="text-sm font-semibold text-slate-800 dark:text-slate-100 truncate">
                    {nombreCompleto}
                  </p>
                  <p class="text-[10px] font-mono text-muted-foreground truncate">
                    {personal.curp}
                  </p>
                </div>
                <div class="flex flex-wrap gap-1.5 justify-end">
                  <Badge class="bg-primary/10 text-primary border-transparent">
                    {ROL_LABELS[personal.rol]}
                  </Badge>
                  <Badge class={estadoBadge[personal.estado]}>{personal.estado}</Badge>
                </div>
              </div>
            </div>

            <div class="flex flex-col gap-3">
              <div class="flex items-center gap-2">
                <IdCard class="size-3.5 text-slate-400" />
                <span class="text-[10px] font-bold uppercase tracking-widest text-slate-400 dark:text-slate-500">
                  Identidad
                </span>
                <div class="flex-1 border-b border-slate-100 dark:border-slate-800"></div>
              </div>

              <div class="grid grid-cols-1 md:grid-cols-2 gap-x-8 gap-y-1">
                <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                  <span class="text-xs text-slate-500 dark:text-slate-400">CURP</span>
                  <span class="text-xs font-mono font-medium text-slate-700 dark:text-slate-200">
                    {personal.curp}
                  </span>
                </div>
                <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                  <span class="text-xs text-slate-500 dark:text-slate-400">Nombres</span>
                  <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                    {personal.nombres}
                  </span>
                </div>
                <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                  <span class="text-xs text-slate-500 dark:text-slate-400">Apellido Paterno</span>
                  <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                    {personal.apellidoPaterno}
                  </span>
                </div>
                <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                  <span class="text-xs text-slate-500 dark:text-slate-400">Apellido Materno</span>
                  <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                    {personal.apellidoMaterno || '—'}
                  </span>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- ============================================================
             CARD: CONTACTO
             ============================================================ -->
        <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
            <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
              <Phone class="size-4 text-primary" />
            </div>
            <div class="flex-1">
              <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100">Contacto</h3>
              <p class="text-[11px] text-slate-500 dark:text-slate-400">
                Datos de contacto institucional
              </p>
            </div>
          </div>

          <div class="p-6">
            <div class="grid grid-cols-1 md:grid-cols-2 gap-x-8 gap-y-1">
              <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                  <Phone class="size-3" /> Teléfono
                </span>
                <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                  {personal.telefono || '—'}
                </span>
              </div>
              <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                  <Mail class="size-3" /> Correo institucional
                </span>
                <span class="text-xs font-medium text-slate-700 dark:text-slate-200 truncate max-w-55">
                  {personal.correo || '—'}
                </span>
              </div>
            </div>
          </div>
        </div>

        <!-- ============================================================
             CARD: DATOS INSTITUCIONALES
             ============================================================ -->
        <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
            <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
              <Briefcase class="size-4 text-primary" />
            </div>
            <div class="flex-1">
              <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100">Datos institucionales</h3>
              <p class="text-[11px] text-slate-500 dark:text-slate-400">
                Rol, estado y acceso al sistema
              </p>
            </div>
          </div>

          <div class="p-6">
            <div class="grid grid-cols-1 md:grid-cols-2 gap-x-8 gap-y-1">
              <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                  <ShieldCheck class="size-3" /> Rol
                </span>
                <Badge class="bg-primary/10 text-primary border-transparent">
                  {ROL_LABELS[personal.rol]}
                </Badge>
              </div>
              <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                <span class="text-xs text-slate-500 dark:text-slate-400">Estado</span>
                <Badge class={estadoBadge[personal.estado]}>{personal.estado}</Badge>
              </div>
              <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                  <Calendar class="size-3" /> Fecha de ingreso
                </span>
                <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                  {formatearFecha(personal.fechaIngreso)}
                </span>
              </div>
              {#if personal.ultimoLogin}
                <div class="flex justify-between items-center py-2 border-b border-slate-100 dark:border-slate-800">
                  <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                    <Clock class="size-3" /> Último acceso
                  </span>
                  <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                    {formatearFechaHora(personal.ultimoLogin)}
                  </span>
                </div>
              {/if}
            </div>
          </div>
        </div>

        <!-- ============================================================
             CARD: FUNCIONES DEL ROL
             ============================================================ -->
        <div class="rounded-2xl border border-slate-200 dark:border-slate-800 bg-white dark:bg-slate-900 shadow-sm overflow-hidden">

          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30">
            <div class="flex items-center justify-center size-8 rounded-lg bg-primary/10">
              <ShieldCheck class="size-4 text-primary" />
            </div>
            <div class="flex-1">
              <h3 class="text-sm font-bold text-slate-800 dark:text-slate-100">Funciones del rol</h3>
              <p class="text-[11px] text-slate-500 dark:text-slate-400">
                Permisos y responsabilidades asignadas al rol {ROL_LABELS[personal.rol]}
              </p>
            </div>
          </div>

          <div class="p-6">
            <div class="grid grid-cols-1 md:grid-cols-2 gap-3">
              {#each funciones as f}
                <div class="rounded-xl border border-slate-200 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30 p-4 flex flex-col gap-2">
                  <div class="flex items-center gap-2">
                    {#if f.icono === 'bell'}<BellRing class="size-4 text-primary" />
                    {:else if f.icono === 'file'}<FileText class="size-4 text-primary" />
                    {:else}<ShieldCheck class="size-4 text-primary" />{/if}
                    <p class="font-semibold text-sm text-slate-800 dark:text-slate-100">{f.titulo}</p>
                  </div>
                  <p class="text-xs text-muted-foreground leading-relaxed">{f.descripcion}</p>
                </div>
              {/each}
            </div>
          </div>
        </div>
      </div>

      <!-- SIDEBAR -->
      <div class="w-full lg:w-1/3 rounded-2xl border border-slate-200 dark:border-slate-800
                  bg-white dark:bg-slate-900 shadow-sm lg:sticky lg:top-4 self-start overflow-hidden">

        <div class="px-5 py-4 border-b border-slate-100 dark:border-slate-800 bg-slate-50/50 dark:bg-slate-800/30 flex items-center gap-2.5">
          <div class="flex items-center justify-center size-7 rounded-lg bg-primary/10">
            <UserCog class="size-3.5 text-primary" />
          </div>
          <h3 class="text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider">
            Ficha rápida
          </h3>
        </div>

        <div class="p-5 flex flex-col gap-4">
          <div class="flex items-center gap-3">
            <div class="flex items-center justify-center size-12 rounded-full shrink-0
                        bg-linear-to-br from-primary to-primary/70
                        text-white font-bold ring-2 ring-slate-100 dark:ring-slate-800">
              {iniciales}
            </div>
            <div class="flex-1 min-w-0">
              <p class="text-sm font-semibold text-slate-800 dark:text-slate-100 truncate">
                {nombreCompleto}
              </p>
              <p class="text-[10px] font-mono text-muted-foreground truncate">
                {personal.curp}
              </p>
            </div>
          </div>

          <div class="flex flex-wrap gap-1.5">
            <Badge class="bg-primary/10 text-primary border-transparent">
              {ROL_LABELS[personal.rol]}
            </Badge>
            <Badge class={estadoBadge[personal.estado]}>{personal.estado}</Badge>
          </div>

          <div class="flex flex-col gap-2.5 text-sm pt-3 border-t border-slate-100 dark:border-slate-800">
            <div class="flex justify-between items-center">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <Phone class="size-3" /> Teléfono
              </span>
              <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                {personal.telefono || '—'}
              </span>
            </div>
            <div class="flex justify-between items-center">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <Mail class="size-3" /> Correo
              </span>
              <span class="text-[11px] font-medium text-slate-700 dark:text-slate-200 truncate max-w-37.5 text-right">
                {personal.correo || '—'}
              </span>
            </div>
            <div class="flex justify-between items-center">
              <span class="text-xs text-slate-500 dark:text-slate-400 flex items-center gap-1.5">
                <Calendar class="size-3" /> Ingreso
              </span>
              <span class="text-xs font-medium text-slate-700 dark:text-slate-200">
                {formatearFecha(personal.fechaIngreso)}
              </span>
            </div>
          </div>

          <div class="flex flex-col gap-2 pt-3 border-t border-slate-100 dark:border-slate-800">
            <Button class="gap-2 w-full bg-primary hover:bg-primary/90 text-white"
              href="/personal/actualizar/{personal.curp}">
              <Pencil class="size-4" /> Editar personal
            </Button>
            <Button variant="outline"
              class="border-slate-200 dark:border-slate-800 hover:bg-slate-50 dark:hover:bg-slate-800 w-full gap-2"
              href="/personal/consultar">
              <Eye class="size-4" /> Ver en listado
            </Button>
          </div>
        </div>
      </div>
    </div>

    <div class="flex justify-end pt-2">
      <Button variant="outline"
        class="border-slate-200 dark:border-slate-800 hover:bg-slate-50 dark:hover:bg-slate-800 px-6"
        href="/personal/consultar">
        Regresar
      </Button>
    </div>
  {/if}
</div>