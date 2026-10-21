<script lang="ts">
  import { page } from '$app/stores';
  import { Badge } from '$lib/components/ui/badge/index.js';
  import Loader2 from '@lucide/svelte/icons/loader-2';
  import {
    CheckCircle2, XCircle, ShieldCheck, FileText, Calendar, User,
  } from '@lucide/svelte/icons';
  import { verificacionApi } from '../../../lib/api/endpoints.ts';

  const codigo = $derived($page.params.codigo);

  let cargando = $state(true);
  let resultado = $state<{
    codigo: string;
    tipo: string;
    folio: string;
    fechaEmision: string;
    estado: string;
    estudianteNombre: string;
    estudianteCurp: string;
  } | null>(null);
  let error = $state('');

  const tipoLabel = $derived(
    resultado?.tipo === 'INCIDENCIA' ? 'Incidencia'
      : resultado?.tipo === 'CANALIZACION' ? 'Canalización'
      : resultado?.tipo === 'EXPEDIENTE' ? 'Expediente'
      : '—'
  );

  $effect(() => {
    if (!codigo) return;
    cargando = true;
    error = '';

    verificacionApi
      .verificar(codigo)
      .then((res) => (resultado = res.data))
      .catch(() => { error = 'El código no es válido o el documento no existe.'; })
      .finally(() => (cargando = false));
  });

  function formatearFecha(iso: string | undefined) {
    if (!iso) return '—';
    return new Date(iso).toLocaleString('es-MX', {
      day: '2-digit', month: 'long', year: 'numeric',
      hour: '2-digit', minute: '2-digit',
    });
  }
</script>

<svelte:head>
  <title>Verificación SIDIENE</title>
  <meta name="robots" content="noindex" />
</svelte:head>

<div class="min-h-screen bg-slate-50 flex items-center justify-center p-4">
  <div class="w-full max-w-lg">

    <!-- Header -->
    <div class="flex flex-col items-center gap-3 mb-6">
      <div class="flex items-center justify-center size-14 rounded-full bg-primary/10 text-primary">
        <ShieldCheck class="size-7" />
      </div>
      <div class="text-center">
        <h1 class="text-xl font-bold text-primary">Verificación de Documento</h1>
        <p class="text-xs text-muted-foreground mt-1">
          Escuela Secundaria Técnica No. 56 · SIDIENE
        </p>
      </div>
    </div>

    <!-- Card -->
    <div class="rounded-2xl border border-slate-200 bg-white shadow-sm p-6">

      {#if cargando}
        <div class="flex items-center justify-center gap-2 py-10 text-sm text-muted-foreground">
          <Loader2 class="size-4 animate-spin" /> Verificando documento…
        </div>

      {:else if error || !resultado}
        <div class="flex flex-col items-center gap-4 py-4 text-center">
          <div class="rounded-full bg-destructive/10 p-4">
            <XCircle class="size-10 text-destructive" />
          </div>
          <div>
            <h2 class="text-lg font-bold text-destructive">Documento no válido</h2>
            <p class="text-sm text-muted-foreground mt-1">
              {error || 'El código escaneado no corresponde a ningún documento emitido por esta institución.'}
            </p>
          </div>
          <div class="rounded-md bg-slate-50 px-3 py-2 text-[10px] font-mono text-slate-500 break-all">
            Código: {codigo}
          </div>
        </div>

      {:else}
        <div class="flex flex-col items-center gap-4 mb-6">
          <div class="rounded-full bg-emerald-100 p-4">
            <CheckCircle2 class="size-10 text-emerald-600" />
          </div>
          <div class="text-center">
            <h2 class="text-lg font-bold text-emerald-700">Documento auténtico</h2>
            <p class="text-xs text-muted-foreground mt-1">
              Emitido y registrado por la institución
            </p>
          </div>
        </div>

        <div class="flex flex-col gap-3 border-t pt-4">
          <div class="flex items-center justify-between">
            <span class="text-xs text-slate-500 flex items-center gap-1.5">
              <FileText class="size-3" /> Tipo
            </span>
            <Badge class="bg-primary/10 text-primary border-transparent">
              {tipoLabel}
            </Badge>
          </div>

          <div class="flex items-center justify-between">
            <span class="text-xs text-slate-500">Folio</span>
            <span class="font-mono text-xs font-medium text-primary">{resultado.folio}</span>
          </div>

          <div class="flex items-center justify-between">
            <span class="text-xs text-slate-500 flex items-center gap-1.5">
              <Calendar class="size-3" /> Emisión
            </span>
            <span class="text-xs">{formatearFecha(resultado.fechaEmision)}</span>
          </div>

          <div class="flex items-center justify-between">
            <span class="text-xs text-slate-500">Estado</span>
            <span class="text-[10px] font-semibold uppercase tracking-wider
                         px-2 py-0.5 rounded-full
                         {resultado.estado === 'VALIDADO' || resultado.estado === 'ACTIVO' || resultado.estado === 'COMPLETADA'
                           ? 'bg-emerald-100 text-emerald-700'
                           : 'bg-amber-100 text-amber-700'}">
              {resultado.estado}
            </span>
          </div>

          <div class="flex items-center justify-between">
            <span class="text-xs text-slate-500 flex items-center gap-1.5">
              <User class="size-3" /> Estudiante
            </span>
            <span class="font-mono text-xs text-slate-700">{resultado.estudianteCurp}</span>
          </div>
        </div>

        <div class="mt-6 rounded-md bg-slate-50 px-4 py-3 text-[10px] text-slate-500 leading-relaxed">
          Este documento fue verificado a través del sistema SIDIENE.
          Si el folio o los datos no coinciden con el documento físico que tiene en mano,
          por favor repórtelo a la institución.
        </div>
      {/if}
    </div>

    <div class="mt-6 text-center text-[10px] text-slate-400">
      SIDIENE · Escuela Secundaria Técnica No. 56 "José Luis Osuna Villa"
    </div>
  </div>
</div>