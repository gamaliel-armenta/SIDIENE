/**
 * Exporta un array de objetos a CSV (Excel-friendly)
 * - Agrega BOM UTF-8 para acentos
 * - Escapa comillas dobles
 */
export function exportarCsv<T extends Record<string, any>>(
  filas: T[],
  columnas: { key: keyof T | string; label: string; format?: (v: any, row: T) => string }[],
  nombreArchivo: string
) {
  if (filas.length === 0) return;

  const headers = columnas.map((c) => `"${c.label.replace(/"/g, '""')}"`);

  const rows = filas.map((row) =>
    columnas.map((c) => {
      const raw = typeof c.key === 'string'
        ? (row as any)[c.key]
        : (c.key as any);
      const value = c.format ? c.format(raw, row) : raw;
      return `"${String(value ?? '').replace(/"/g, '""')}"`;
    })
  );

  const csv = [headers, ...rows].map((r) => r.join(',')).join('\r\n');
  const blob = new Blob(['\uFEFF' + csv], { type: 'text/csv;charset=utf-8' });
  const url = URL.createObjectURL(blob);
  const a = document.createElement('a');
  a.href = url;
  a.download = `${nombreArchivo}_${new Date().toISOString().slice(0, 10)}.csv`;
  a.click();
  URL.revokeObjectURL(url);
}