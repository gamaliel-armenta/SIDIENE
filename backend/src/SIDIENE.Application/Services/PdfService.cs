using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SIDIENE.Application.DTOs;
using SIDIENE.Application.Interfaces;
using static SIDIENE.Application.Services.PdfHelpers;
using Microsoft.Extensions.Configuration;
using QRCoder;

namespace SIDIENE.Application.Services;

public class PdfService : IPdfService
{
    private readonly IConfiguration _config;

    public PdfService(IConfiguration config)
    {
        _config = config;
    }

    // ============================================================
    // 1. EXPEDIENTE COMPLETO
    // ============================================================
    public byte[] GenerarExpedientePdf(ExpedientePdfDto dto)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1.5f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Instrument Sans"));

                var qr = GenerarQr(dto.CodigoVerificacion);
                page.Header().Element(c =>
                    Header(c, "EXPEDIENTE ÚNICO DE INCIDENCIAS", dto.Folio, dto.FechaCreacion, qr));

                page.Content().PaddingVertical(15).Column(col =>
                {
                    // Datos del estudiante
                    col.Item().PaddingBottom(15).Element(c =>
                        Seccion(c, "Datos del Estudiante", inner =>
                            inner.Element(x => TablaDatos(x,
                                ("CURP", dto.Estudiante.Curp),
                                ("Nombre", dto.Estudiante.NombreCompleto),
                                ("Grado y Grupo", $"{dto.Estudiante.Grado}° {dto.Estudiante.Grupo}"),
                                ("Generación", dto.Estudiante.Generacion),
                                ("Tecnología", dto.Estudiante.Taller),
                                ("Total de incidencias", dto.Incidencias.Count.ToString())
                            ))
                        ));

                    // Resumen
                    var leves = dto.Incidencias.Count(i => i.NivelSeveridad == "Leve");
                    var moderadas = dto.Incidencias.Count(i => i.NivelSeveridad == "Moderado");
                    var graves = dto.Incidencias.Count(i => i.NivelSeveridad == "Grave" || i.NivelSeveridad == "MuyGrave");
                    var acuerdos = dto.Incidencias.Sum(i => i.Acuerdos.Count);

                    col.Item().PaddingBottom(15).Element(c =>
                        Seccion(c, "Resumen", inner =>
                            inner.Row(row =>
                            {
                                ResumenItem(row, dto.Incidencias.Count.ToString(), "Totales", ColorPrimario);
                                ResumenItem(row, leves.ToString(), "Leves", Colors.Green.Darken2);
                                ResumenItem(row, moderadas.ToString(), "Moderadas", Colors.Orange.Darken2);
                                ResumenItem(row, graves.ToString(), "Graves", Colors.Red.Darken2);
                                ResumenItem(row, acuerdos.ToString(), "Acuerdos", ColorSecundario);
                            })
                        ));

                    // Incidencias
                    col.Item().Element(c =>
                        Seccion(c, "Detalle de Incidencias", inner =>
                        {
                            if (dto.Incidencias.Count == 0)
                            {
                                inner.PaddingVertical(10).AlignCenter()
                                    .Text("Sin incidencias registradas")
                                    .FontSize(9).Italic().FontColor(Colors.Grey.Medium);
                                return;
                            }

                            inner.Column(colInc =>
                            {
                                foreach (var inc in dto.Incidencias)
                                {
                                    colInc.Item().PaddingBottom(10)
                                        .Border(1).BorderColor(Colors.Grey.Lighten2)
                                        .Padding(8)
                                        .Element(e => BloqueIncidencia(e, inc));
                                }
                            });
                        }));

                    // Firmas al final
                    col.Item().Element(c => Firmas(c, "Prefecto", "Director(a)"));
                });

                page.Footer().Element(Footer);
            });
        }).GeneratePdf();
    }

    // ============================================================
    // 2. INCIDENCIA INDIVIDUAL (para imprimir y firmar)
    // ============================================================
    public byte[] GenerarIncidenciaPdf(IncidenciaIndividualPdfDto dto)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Instrument Sans"));

                var qr = GenerarQr(dto.CodigoVerificacion);
                page.Header().Element(c =>
                    Header(c, $"REGISTRO DE INCIDENCIA #{dto.Folio}", dto.FolioExpediente, dto.Fecha, qr));

                page.Content().PaddingVertical(15).Column(col =>
                {
                    // Estudiante
                    col.Item().PaddingBottom(15).Element(c =>
                        Seccion(c, "Datos del Estudiante", inner =>
                            inner.Element(x => TablaDatos(x,
                                ("CURP", dto.Estudiante.Curp),
                                ("Nombre", dto.Estudiante.NombreCompleto),
                                ("Grado y Grupo", $"{dto.Estudiante.Grado}° {dto.Estudiante.Grupo}"),
                                ("Tecnología", dto.Estudiante.Taller)
                            ))
                        ));

                    // Incidencia
                    col.Item().PaddingBottom(15).Element(c =>
                        Seccion(c, "Datos de la Incidencia", inner =>
                            inner.Element(x => TablaDatos(x,
                                ("Folio", $"#{dto.Id}"),
                                ("Fecha", dto.Fecha.ToString("dd/MM/yyyy HH:mm")),
                                ("Motivo", dto.Motivo),
                                ("Severidad", dto.NivelSeveridad),
                                ("Estado", dto.Estado),
                                ("Registró", dto.PersonalRegistro)
                            ))
                        ));

                    // Descripción
                    col.Item().PaddingBottom(15).Element(c =>
                        Seccion(c, "Descripción de los Hechos", inner =>
                            inner.Element(x => TablaDatos(x,
                                ("Descripción", dto.Descripcion)
                            ))
                        ));

                    // Acuerdos
                    if (dto.Acuerdos.Count > 0)
                    {
                        col.Item().PaddingBottom(15).Element(c =>
                            Seccion(c, "Acuerdos Establecidos", inner =>
                            {
                                inner.Column(colAc =>
                                {
                                    foreach (var ac in dto.Acuerdos)
                                    {
                                        colAc.Item().PaddingBottom(6).Row(row =>
                                        {
                                            row.ConstantItem(90).Text(text =>
                                            {
                                                text.Span($"[{ac.Estatus}]")
                                                    .FontSize(8).Bold()
                                                    .FontColor(EstatusAcuerdoColor(ac.Estatus));
                                            });
                                            row.RelativeItem().Column(c2 =>
                                            {
                                                c2.Item().Text(ac.Descripcion).FontSize(9);
                                                c2.Item().Text($"Creado el {ac.FechaCreacion:dd/MM/yyyy}")
                                                    .FontSize(7).Italic().FontColor(Colors.Grey.Medium);
                                            });
                                        });
                                    }
                                });
                            }));
                    }

                    // Nota importante
                    col.Item().PaddingTop(20).Element(c =>
                        c.Background(Colors.Grey.Lighten4)
                         .Padding(10)
                         .Text("Este documento es una constancia oficial de la incidencia registrada. Se solicita al tutor firmar de enterado.")
                         .FontSize(8).Italic().FontColor(Colors.Grey.Darken2)
                    );

                    // Firmas
                    col.Item().Element(c => Firmas(c,
                        "Firma del Tutor",
                        "Nombre y firma del Prefecto"));
                });

                page.Footer().Element(Footer);
            });
        }).GeneratePdf();
    }

    // ============================================================
    // 3. LISTA DE TUTORES
    // ============================================================
    public byte[] GenerarTutoresPdf(TutorListaPdfDto dto)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1.5f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Instrument Sans"));

                page.Header().Element(c =>
                    Header(c, "LISTADO DE TUTORES", null, dto.FechaGeneracion));

                page.Content().PaddingVertical(15).Column(col =>
                {
                    col.Item().PaddingBottom(10).Text($"Total de tutores: {dto.Tutores.Count}")
                        .FontSize(10).Bold();

                    // Tabla general
                    col.Item().Table(tabla =>
                    {
                        tabla.ColumnsDefinition(cols =>
                        {
                            cols.ConstantColumn(80);
                            cols.RelativeColumn(2);
                            cols.RelativeColumn();
                            cols.RelativeColumn();
                            cols.RelativeColumn(2);
                            cols.ConstantColumn(35);
                        });

                        tabla.Header(header =>
                        {
                            header.Cell().Background(ColorPrimario).Padding(4)
                                .Text("CURP").FontColor(Colors.White).Bold().FontSize(8);
                            header.Cell().Background(ColorPrimario).Padding(4)
                                .Text("Nombre completo").FontColor(Colors.White).Bold().FontSize(8);
                            header.Cell().Background(ColorPrimario).Padding(4)
                                .Text("Parentesco").FontColor(Colors.White).Bold().FontSize(8);
                            header.Cell().Background(ColorPrimario).Padding(4)
                                .Text("Teléfono").FontColor(Colors.White).Bold().FontSize(8);
                            header.Cell().Background(ColorPrimario).Padding(4)
                                .Text("Email").FontColor(Colors.White).Bold().FontSize(8);
                            header.Cell().Background(ColorPrimario).Padding(4)
                                .AlignCenter().Text("Alum.").FontColor(Colors.White).Bold().FontSize(8);
                        });

                        foreach (var t in dto.Tutores)
                        {
                            tabla.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                                .Padding(4).Text(t.Curp).FontSize(7).FontFamily("Lato");
                            tabla.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                                .Padding(4).Text(t.NombreCompleto).FontSize(8);
                            tabla.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                                .Padding(4).Text(t.Parentesco).FontSize(8);
                            tabla.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                                .Padding(4).Text(t.Telefono).FontSize(8);
                            tabla.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                                .Padding(4).Text(t.Email ?? "—").FontSize(8);
                            tabla.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                                .Padding(4).AlignCenter().Text(t.EstudiantesACargo.Count.ToString())
                                .FontSize(8).Bold();
                        }
                    });

                    // Detalle de estudiantes por tutor
                    col.Item().PaddingTop(20).Element(c =>
                        Seccion(c, "Detalle de Estudiantes a Cargo", inner =>
                        {
                            inner.Column(colT =>
                            {
                                foreach (var t in dto.Tutores)
                                {
                                    if (t.EstudiantesACargo.Count == 0) continue;

                                    colT.Item().PaddingBottom(10).Column(c2 =>
                                    {
                                        c2.Item().PaddingBottom(3).Text($"{t.NombreCompleto} ({t.Parentesco})")
                                            .FontSize(9).Bold().FontColor(ColorPrimario);

                                        foreach (var e in t.EstudiantesACargo)
                                        {
                                            c2.Item().PaddingLeft(10).PaddingBottom(2)
                                                .Text($"· {e.NombreCompleto} — {e.Grado}°{e.Grupo} — {e.Curp}")
                                                .FontSize(8).FontColor(Colors.Grey.Darken3);
                                        }
                                    });
                                }
                            });
                        }));
                });

                page.Footer().Element(Footer);
            });
        }).GeneratePdf();
    }

    // ============================================================
    // 4. CANALIZACIÓN
    // ============================================================
    public byte[] GenerarCanalizacionPdf(CanalizacionPdfDto dto)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1.5f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Instrument Sans"));

                var qr = GenerarQr(dto.CodigoVerificacion);
                page.Header().Element(c =>
                    Header(c, "CANALIZACIÓN", dto.Folio, dto.FechaCreacion, qr));

                page.Content().PaddingVertical(15).Column(col =>
                {
                    // Estudiante
                    col.Item().PaddingBottom(15).Element(c =>
                        Seccion(c, "Datos del Estudiante", inner =>
                            inner.Element(x => TablaDatos(x,
                                ("CURP", dto.Estudiante.Curp),
                                ("Nombre", dto.Estudiante.NombreCompleto),
                                ("Grado y Grupo", $"{dto.Estudiante.Grado}° {dto.Estudiante.Grupo}"),
                                ("Taller", dto.Estudiante.Taller)
                            ))
                        ));

                    // Datos de la canalización
                    col.Item().PaddingBottom(15).Element(c =>
                        Seccion(c, "Datos de la Canalización", inner =>
                            inner.Element(x => TablaDatos(x,
                                ("Folio", dto.Folio),
                                ("Fecha", dto.FechaCreacion.ToString("dd/MM/yyyy HH:mm")),
                                ("Motivo", dto.Motivo),
                                ("Departamento", dto.Departamento),
                                ("Persona que recibe", dto.PersonaRecibe),
                                ("Estado actual", dto.Estado)
                            ))
                        ));

                    // Timeline de seguimiento
                    col.Item().PaddingBottom(15).Element(c =>
                        Seccion(c, "Historial de Actividades", inner =>
                        {
                            if (dto.Timeline.Count == 0)
                            {
                                inner.Text("Sin eventos registrados")
                                    .FontSize(9).Italic().FontColor(Colors.Grey.Medium);
                                return;
                            }

                            inner.Column(colTl =>
                            {
                                foreach (var ev in dto.Timeline.OrderBy(e => e.Fecha))
                                {
                                    colTl.Item().PaddingBottom(8).Row(row =>
                                    {
                                        row.ConstantItem(20).AlignTop().Column(c2 =>
                                        {
                                            c2.Item().Width(8).Height(8)
                                                .Background(EstadoCanalizacionColor(ev.Tipo.ToUpper()))
                                                .Border(1).BorderColor(Colors.White);
                                        });

                                        row.RelativeItem().Column(c2 =>
                                        {
                                            c2.Item().Text(text =>
                                            {
                                                text.Span(ev.Fecha.ToString("dd/MM/yyyy HH:mm"))
                                                    .FontSize(7).FontColor(Colors.Grey.Medium);
                                            });
                                            c2.Item().Text(ev.Titulo)
                                                .FontSize(9).Bold().FontColor(ColorPrimario);
                                            c2.Item().Text(ev.Descripcion)
                                                .FontSize(8).FontColor(Colors.Grey.Darken3);
                                        });
                                    });
                                }
                            });
                        }));

                    // Acuerdos
                    if (dto.Acuerdos.Count > 0)
                    {
                        col.Item().PaddingBottom(15).Element(c =>
                            Seccion(c, "Acuerdos Establecidos", inner =>
                            {
                                inner.Column(colAc =>
                                {
                                    foreach (var ac in dto.Acuerdos)
                                    {
                                        colAc.Item().PaddingBottom(6).Row(row =>
                                        {
                                            row.ConstantItem(90).Text($"[{ac.Estatus}]")
                                                .FontSize(8).Bold()
                                                .FontColor(EstatusAcuerdoColor(ac.Estatus));
                                            row.RelativeItem().Column(c2 =>
                                            {
                                                c2.Item().Text(ac.Descripcion).FontSize(9);
                                                c2.Item().Text($"Creado el {ac.FechaCreacion:dd/MM/yyyy}")
                                                    .FontSize(7).Italic().FontColor(Colors.Grey.Medium);
                                            });
                                        });
                                    }
                                });
                            }));
                    }

                    // Firmas
                    col.Item().Element(c => Firmas(c,
                        "Trabajador(a) Social",
                        "Prefecto(a)",
                        "Tutor(a)"));
                });

                page.Footer().Element(Footer);
            });
        }).GeneratePdf();
    }

    // ============================================================
    // HELPERS PRIVADOS
    // ============================================================

    private static void ResumenItem(RowDescriptor row, string valor, string label, string color)
    {
        row.RelativeItem().AlignCenter().Column(c =>
        {
            c.Item().Text(valor).FontSize(20).Bold().FontColor(color);
            c.Item().Text(label).FontSize(8).FontColor(Colors.Grey.Darken1);
        });
    }

    private static void BloqueIncidencia(IContainer container, IncidenciaPdfItemDto inc)
    {
        container.Column(colInc =>
        {
            colInc.Item().Row(row =>
            {
                row.RelativeItem().Text($"#{inc.Id} · {inc.Motivo}")
                    .FontSize(10).Bold().FontColor(ColorPrimario);
                row.ConstantItem(90).AlignRight()
                    .Text(inc.Fecha.ToString("dd/MM/yyyy"))
                    .FontSize(8).FontColor(Colors.Grey.Darken1);
            });

            colInc.Item().PaddingTop(2).Row(row =>
            {
                row.RelativeItem().Text(text =>
                {
                    text.Span("Severidad: ").FontSize(8).FontColor(Colors.Grey.Darken1);
                    text.Span(inc.NivelSeveridad).FontSize(8).Bold()
                        .FontColor(SeveridadColor(inc.NivelSeveridad));
                });
                row.ConstantItem(120).AlignRight().Text(text =>
                {
                    text.Span("Estado: ").FontSize(8).FontColor(Colors.Grey.Darken1);
                    text.Span(inc.Estado).FontSize(8).Bold()
                        .FontColor(EstadoColor(inc.Estado));
                });
            });

            colInc.Item().PaddingTop(4).Text(inc.Descripcion)
                .FontSize(9).FontColor(Colors.Grey.Darken3);

            colInc.Item().PaddingTop(4)
                .Text($"Registró: {inc.PersonalRegistro}")
                .FontSize(7).Italic().FontColor(Colors.Grey.Medium);

            if (inc.Acuerdos.Count > 0)
            {
                colInc.Item().PaddingTop(6).PaddingLeft(10)
                    .BorderLeft(2).BorderColor(ColorSecundario)
                    .PaddingLeft(6)
                    .Column(colAc =>
                    {
                        colAc.Item().Text("Acuerdos:")
                            .FontSize(8).Bold().FontColor(ColorSecundario);

                        foreach (var ac in inc.Acuerdos)
                        {
                            colAc.Item().PaddingTop(3).Row(row =>
                            {
                                row.ConstantItem(90).Text($"[{ac.Estatus}]")
                                    .FontSize(7).Bold()
                                    .FontColor(EstatusAcuerdoColor(ac.Estatus));
                                row.RelativeItem().Text(ac.Descripcion)
                                    .FontSize(8).FontColor(Colors.Grey.Darken3);
                            });
                        }
                    });
            }
        });
    }

    // ============================================================
    // 5. LISTADO DE EXPEDIENTES
    // ============================================================
    public byte[] GenerarListaExpedientesPdf(ExpedienteListaPdfDto dto)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(1.2f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Lato"));

                page.Header().Element(c =>
                    Header(c, "LISTADO DE EXPEDIENTES", null, dto.FechaGeneracion));

                page.Content().PaddingVertical(12).Column(col =>
                {
                    col.Item().PaddingBottom(10).Row(row =>
                    {
                        row.RelativeItem().Text(text =>
                        {
                            text.Span("Total de expedientes: ").FontSize(9).FontColor(ColorTextoSuave);
                            text.Span(dto.Expedientes.Count.ToString()).FontSize(11).Bold().FontColor(ColorPrimario);
                        });

                        if (!string.IsNullOrWhiteSpace(dto.FiltroDescripcion))
                        {
                            row.RelativeItem().AlignRight().Text(text =>
                            {
                                text.Span("Filtros: ").FontSize(8).FontColor(ColorTextoSuave);
                                text.Span(dto.FiltroDescripcion).FontSize(8).Italic().FontColor(ColorSecundario);
                            });
                        }
                    });

                    if (dto.Expedientes.Count == 0)
                    {
                        col.Item().PaddingVertical(40).AlignCenter()
                            .Text("No hay expedientes para mostrar")
                            .FontSize(10).Italic().FontColor(ColorTextoSuave);
                        return;
                    }

                    col.Item().Table(tabla =>
                    {
                        tabla.ColumnsDefinition(cols =>
                        {
                            cols.ConstantColumn(110);
                            cols.ConstantColumn(130);
                            cols.RelativeColumn(3);
                            cols.ConstantColumn(50);
                            cols.ConstantColumn(50);
                            cols.ConstantColumn(60);
                            cols.ConstantColumn(90);
                        });

                        tabla.Header(header =>
                        {
                            void Th(string txt, bool center = false)
                            {
                                var cell = header.Cell().Background(ColorPrimario).Padding(6);
                                var t = (center ? cell.AlignCenter() : cell)
                                    .Text(txt).FontColor(Colors.White).Bold().FontSize(8);
                            }
                            Th("Folio");
                            Th("CURP");
                            Th("Nombre completo");
                            Th("Grado", true);
                            Th("Grupo", true);
                            Th("Incid.", true);
                            Th("Creado", true);
                        });

                        int idx = 0;
                        foreach (var e in dto.Expedientes)
                        {
                            var bg = idx % 2 == 0 ? "#FFFFFF" : "#F9FAFB";
                            idx++;

                            void Td(string txt, bool mono = false, bool center = false, bool bold = false, string? color = null)
                            {
                                var cell = tabla.Cell()
                                    .Background(bg)
                                    .BorderBottom(1).BorderColor(ColorBordeSuave)
                                    .Padding(5);
                                var t = (center ? cell.AlignCenter() : cell)
                                    .Text(txt).FontSize(8);
                                if (mono) t.FontFamily("Lato");
                                if (bold) t.Bold();
                                if (color != null) t.FontColor(color);
                            }

                            Td(e.Folio, mono: true, color: ColorPrimario, bold: true);
                            Td(e.EstudianteCurp, mono: true);
                            Td(e.EstudianteNombre);
                            Td($"{e.Grado}°", center: true);
                            Td(e.Grupo, center: true);
                            Td(e.TotalIncidencias.ToString(), center: true, bold: true, color: ColorSecundario);
                            Td(e.FechaCreacion.ToString("dd/MM/yyyy"), center: true, color: ColorTextoSuave);
                        }
                    });

                    col.Item().PaddingTop(15)
                        .BorderTop(1).BorderColor(ColorBordeSuave)
                        .PaddingTop(8)
                        .Text("Este listado es un reporte generado automáticamente por SIDIENE. " +
                              "La información mostrada es de carácter confidencial y de uso interno de la institución.")
                        .FontSize(7).Italic().FontColor(ColorTextoSuave);
                });

                page.Footer().Element(Footer);
            });
        }).GeneratePdf();
    }


    // ============================================================
    // 6. LISTADO DE ESTUDIANTES
    // ============================================================
    public byte[] GenerarListaEstudiantesPdf(EstudianteListaPdfDto dto)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(1.2f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Lato"));

                page.Header().Element(c =>
                    Header(c, "LISTADO DE ESTUDIANTES", null, dto.FechaGeneracion));

                page.Content().PaddingVertical(12).Column(col =>
                {
                    col.Item().PaddingBottom(10).Row(row =>
                    {
                        row.RelativeItem().Text(text =>
                        {
                            text.Span("Total de estudiantes: ").FontSize(9).FontColor(ColorTextoSuave);
                            text.Span(dto.Estudiantes.Count.ToString()).FontSize(11).Bold().FontColor(ColorPrimario);
                        });

                        if (!string.IsNullOrWhiteSpace(dto.FiltroDescripcion))
                        {
                            row.RelativeItem().AlignRight().Text(text =>
                            {
                                text.Span("Filtros: ").FontSize(8).FontColor(ColorTextoSuave);
                                text.Span(dto.FiltroDescripcion).FontSize(8).Italic().FontColor(ColorSecundario);
                            });
                        }
                    });

                    if (dto.Estudiantes.Count == 0)
                    {
                        col.Item().PaddingVertical(40).AlignCenter()
                            .Text("No hay estudiantes para mostrar")
                            .FontSize(10).Italic().FontColor(ColorTextoSuave);
                        return;
                    }

                    col.Item().Table(tabla =>
                    {
                        tabla.ColumnsDefinition(cols =>
                        {
                            cols.ConstantColumn(130);  // CURP
                            cols.RelativeColumn(3);    // Nombre
                            cols.ConstantColumn(50);   // Grado
                            cols.ConstantColumn(50);   // Grupo
                            cols.ConstantColumn(80);   // Estado
                            cols.RelativeColumn(2);    // Tecnología
                            cols.ConstantColumn(90);   // Ingreso
                        });

                        tabla.Header(header =>
                        {
                            void Th(string txt, bool center = false)
                            {
                                var cell = header.Cell().Background(ColorPrimario).Padding(6);
                                var t = (center ? cell.AlignCenter() : cell)
                                    .Text(txt).FontColor(Colors.White).Bold().FontSize(8);
                            }
                            Th("CURP");
                            Th("Nombre completo");
                            Th("Grado", true);
                            Th("Grupo", true);
                            Th("Estado");
                            Th("Tecnología");
                            Th("Ingreso", true);
                        });

                        int idx = 0;
                        foreach (var e in dto.Estudiantes)
                        {
                            var bg = idx % 2 == 0 ? "#FFFFFF" : "#F9FAFB";
                            idx++;

                            void Td(string txt, bool mono = false, bool center = false, bool bold = false, string? color = null)
                            {
                                var cell = tabla.Cell()
                                    .Background(bg)
                                    .BorderBottom(1).BorderColor(ColorBordeSuave)
                                    .Padding(5);
                                var t = (center ? cell.AlignCenter() : cell)
                                    .Text(txt).FontSize(8);
                                if (mono) t.FontFamily("Lato");
                                if (bold) t.Bold();
                                if (color != null) t.FontColor(color);
                            }

                            Td(e.Curp, mono: true, color: ColorPrimario, bold: true);
                            Td(e.NombreCompleto);
                            Td($"{e.Grado}°", center: true);
                            Td(e.Grupo, center: true);
                            Td(e.Estado);
                            Td(e.Tecnologia ?? "—");
                            Td(e.FechaIngreso.ToString("dd/MM/yyyy"), center: true, color: ColorTextoSuave);
                        }
                    });

                    col.Item().PaddingTop(15)
                        .BorderTop(1).BorderColor(ColorBordeSuave)
                        .PaddingTop(8)
                        .Text("Este listado es un reporte generado automáticamente por SIDIENE. " +
                              "La información mostrada es de carácter confidencial.")
                        .FontSize(7).Italic().FontColor(ColorTextoSuave);
                });

                page.Footer().Element(Footer);
            });
        }).GeneratePdf();
    }

    // ============================================================
    // 7. LISTADO DE PERSONAL
    // ============================================================
    public byte[] GenerarListaPersonalPdf(PersonalListaPdfDto dto)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(1.2f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Lato"));

                page.Header().Element(c =>
                    Header(c, "LISTADO DE PERSONAL", null, dto.FechaGeneracion));

                page.Content().PaddingVertical(12).Column(col =>
                {
                    col.Item().PaddingBottom(10).Row(row =>
                    {
                        row.RelativeItem().Text(text =>
                        {
                            text.Span("Total de registros: ").FontSize(9).FontColor(ColorTextoSuave);
                            text.Span(dto.Personal.Count.ToString()).FontSize(11).Bold().FontColor(ColorPrimario);
                        });

                        if (!string.IsNullOrWhiteSpace(dto.FiltroDescripcion))
                        {
                            row.RelativeItem().AlignRight().Text(text =>
                            {
                                text.Span("Filtros: ").FontSize(8).FontColor(ColorTextoSuave);
                                text.Span(dto.FiltroDescripcion).FontSize(8).Italic().FontColor(ColorSecundario);
                            });
                        }
                    });

                    if (dto.Personal.Count == 0)
                    {
                        col.Item().PaddingVertical(40).AlignCenter()
                            .Text("No hay personal para mostrar")
                            .FontSize(10).Italic().FontColor(ColorTextoSuave);
                        return;
                    }

                    col.Item().Table(tabla =>
                    {
                        tabla.ColumnsDefinition(cols =>
                        {
                            cols.ConstantColumn(130);  // CURP
                            cols.RelativeColumn(3);    // Nombre
                            cols.RelativeColumn(2);    // Rol
                            cols.ConstantColumn(80);   // Estado
                            cols.ConstantColumn(90);   // Teléfono
                            cols.RelativeColumn(3);    // Correo
                        });

                        tabla.Header(header =>
                        {
                            void Th(string txt)
                            {
                                header.Cell().Background(ColorPrimario).Padding(6)
                                    .Text(txt).FontColor(Colors.White).Bold().FontSize(8);
                            }
                            Th("CURP");
                            Th("Nombre completo");
                            Th("Rol");
                            Th("Estado");
                            Th("Teléfono");
                            Th("Correo");
                        });

                        int idx = 0;
                        foreach (var p in dto.Personal)
                        {
                            var bg = idx % 2 == 0 ? "#FFFFFF" : "#F9FAFB";
                            idx++;

                            void Td(string txt, bool mono = false, bool bold = false, string? color = null)
                            {
                                var cell = tabla.Cell()
                                    .Background(bg)
                                    .BorderBottom(1).BorderColor(ColorBordeSuave)
                                    .Padding(5);
                                var t = cell.Text(txt).FontSize(8);
                                if (mono) t.FontFamily("Lato");
                                if (bold) t.Bold();
                                if (color != null) t.FontColor(color);
                            }

                            Td(p.Curp, mono: true, color: ColorPrimario, bold: true);
                            Td(p.NombreCompleto);
                            Td(p.Rol);
                            Td(p.Estado);
                            Td(p.Telefono ?? "—", mono: true);
                            Td(p.Correo ?? "—");
                        }
                    });

                    col.Item().PaddingTop(15)
                        .BorderTop(1).BorderColor(ColorBordeSuave)
                        .PaddingTop(8)
                        .Text("Este listado es un reporte generado automáticamente por SIDIENE. " +
                              "La información mostrada es de carácter confidencial.")
                        .FontSize(7).Italic().FontColor(ColorTextoSuave);
                });

                page.Footer().Element(Footer);
            });
        }).GeneratePdf();
    }

    // ============================================================
    // 8. LISTADO DE INCIDENCIAS
    // ============================================================
    public byte[] GenerarListaIncidenciasPdf(IncidenciaListaPdfDto dto)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(1.2f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Lato"));

                page.Header().Element(c =>
                    Header(c, "LISTADO DE INCIDENCIAS", null, dto.FechaGeneracion));

                page.Content().PaddingVertical(12).Column(col =>
                {
                    col.Item().PaddingBottom(10).Row(row =>
                    {
                        row.RelativeItem().Text(text =>
                        {
                            text.Span("Total de incidencias: ").FontSize(9).FontColor(ColorTextoSuave);
                            text.Span(dto.Incidencias.Count.ToString()).FontSize(11).Bold().FontColor(ColorPrimario);
                        });

                        if (!string.IsNullOrWhiteSpace(dto.FiltroDescripcion))
                        {
                            row.RelativeItem().AlignRight().Text(text =>
                            {
                                text.Span("Filtros: ").FontSize(8).FontColor(ColorTextoSuave);
                                text.Span(dto.FiltroDescripcion).FontSize(8).Italic().FontColor(ColorSecundario);
                            });
                        }
                    });

                    if (dto.Incidencias.Count == 0)
                    {
                        col.Item().PaddingVertical(40).AlignCenter()
                            .Text("No hay incidencias para mostrar")
                            .FontSize(10).Italic().FontColor(ColorTextoSuave);
                        return;
                    }

                    col.Item().Table(tabla =>
                    {
                        tabla.ColumnsDefinition(cols =>
                        {
                            cols.ConstantColumn(110);  // Folio
                            cols.ConstantColumn(130);  // CURP
                            cols.RelativeColumn(3);    // Motivo
                            cols.RelativeColumn(2);    // Categoría
                            cols.ConstantColumn(70);   // Severidad
                            cols.ConstantColumn(70);   // Estado
                            cols.ConstantColumn(90);   // Fecha
                        });

                        tabla.Header(header =>
                        {
                            void Th(string txt, bool center = false)
                            {
                                var cell = header.Cell().Background(ColorPrimario).Padding(6);
                                var t = (center ? cell.AlignCenter() : cell)
                                    .Text(txt).FontColor(Colors.White).Bold().FontSize(8);
                            }
                            Th("Folio");
                            Th("CURP");
                            Th("Motivo");
                            Th("Categoría");
                            Th("Severidad", true);
                            Th("Estado", true);
                            Th("Fecha", true);
                        });

                        int idx = 0;
                        foreach (var i in dto.Incidencias)
                        {
                            var bg = idx % 2 == 0 ? "#FFFFFF" : "#F9FAFB";
                            idx++;

                            void Td(string txt, bool mono = false, bool center = false, bool bold = false, string? color = null)
                            {
                                var cell = tabla.Cell()
                                    .Background(bg)
                                    .BorderBottom(1).BorderColor(ColorBordeSuave)
                                    .Padding(5);
                                var t = (center ? cell.AlignCenter() : cell)
                                    .Text(txt).FontSize(8);
                                if (mono) t.FontFamily("Lato");
                                if (bold) t.Bold();
                                if (color != null) t.FontColor(color);
                            }

                            Td(i.Folio, mono: true, color: ColorPrimario, bold: true);
                            Td(i.EstudianteCurp, mono: true);
                            Td(i.Motivo);
                            Td(i.Categoria ?? "—");
                            Td(i.Severidad, center: true, bold: true, color: SeveridadColor(i.Severidad));
                            Td(i.Estado, center: true, color: EstadoColor(i.Estado));
                            Td(i.Fecha.ToString("dd/MM/yyyy"), center: true, color: ColorTextoSuave);
                        }
                    });

                    col.Item().PaddingTop(15)
                        .BorderTop(1).BorderColor(ColorBordeSuave)
                        .PaddingTop(8)
                        .Text("Este listado es un reporte generado automáticamente por SIDIENE. " +
                              "La información mostrada es de carácter confidencial.")
                        .FontSize(7).Italic().FontColor(ColorTextoSuave);
                });

                page.Footer().Element(Footer);
            });
        }).GeneratePdf();
    }

    // ============================================================
    // 9. LISTADO DE CANALIZACIONES
    // ============================================================
    public byte[] GenerarListaCanalizacionesPdf(CanalizacionListaPdfDto dto)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(1.2f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Lato"));

                page.Header().Element(c =>
                    Header(c, "LISTADO DE CANALIZACIONES", null, dto.FechaGeneracion));

                page.Content().PaddingVertical(12).Column(col =>
                {
                    col.Item().PaddingBottom(10).Row(row =>
                    {
                        row.RelativeItem().Text(text =>
                        {
                            text.Span("Total de canalizaciones: ").FontSize(9).FontColor(ColorTextoSuave);
                            text.Span(dto.Canalizaciones.Count.ToString()).FontSize(11).Bold().FontColor(ColorPrimario);
                        });

                        if (!string.IsNullOrWhiteSpace(dto.FiltroDescripcion))
                        {
                            row.RelativeItem().AlignRight().Text(text =>
                            {
                                text.Span("Filtros: ").FontSize(8).FontColor(ColorTextoSuave);
                                text.Span(dto.FiltroDescripcion).FontSize(8).Italic().FontColor(ColorSecundario);
                            });
                        }
                    });

                    if (dto.Canalizaciones.Count == 0)
                    {
                        col.Item().PaddingVertical(40).AlignCenter()
                            .Text("No hay canalizaciones para mostrar")
                            .FontSize(10).Italic().FontColor(ColorTextoSuave);
                        return;
                    }

                    col.Item().Table(tabla =>
                    {
                        tabla.ColumnsDefinition(cols =>
                        {
                            cols.ConstantColumn(110);  // Folio
                            cols.ConstantColumn(130);  // CURP
                            cols.RelativeColumn(2);    // Estudiante
                            cols.RelativeColumn(2);    // Departamento
                            cols.RelativeColumn(3);    // Motivo
                            cols.ConstantColumn(80);   // Estado
                            cols.ConstantColumn(90);   // Fecha
                        });

                        tabla.Header(header =>
                        {
                            void Th(string txt, bool center = false)
                            {
                                var cell = header.Cell().Background(ColorPrimario).Padding(6);
                                var t = (center ? cell.AlignCenter() : cell)
                                    .Text(txt).FontColor(Colors.White).Bold().FontSize(8);
                            }
                            Th("Folio");
                            Th("CURP");
                            Th("Estudiante");
                            Th("Departamento");
                            Th("Motivo");
                            Th("Estado", true);
                            Th("Actualizada", true);
                        });

                        int idx = 0;
                        foreach (var c in dto.Canalizaciones)
                        {
                            var bg = idx % 2 == 0 ? "#FFFFFF" : "#F9FAFB";
                            idx++;

                            void Td(string txt, bool mono = false, bool center = false, bool bold = false, string? color = null)
                            {
                                var cell = tabla.Cell()
                                    .Background(bg)
                                    .BorderBottom(1).BorderColor(ColorBordeSuave)
                                    .Padding(5);
                                var t = (center ? cell.AlignCenter() : cell)
                                    .Text(txt).FontSize(8);
                                if (mono) t.FontFamily("Lato");
                                if (bold) t.Bold();
                                if (color != null) t.FontColor(color);
                            }

                            Td(c.Folio, mono: true, color: ColorPrimario, bold: true);
                            Td(c.EstudianteCurp, mono: true);
                            Td(c.EstudianteNombre);
                            Td(c.Departamento);
                            Td(c.Motivo);
                            Td(c.Estado, center: true);
                            Td(c.FechaUltimaActualizacion.ToString("dd/MM/yyyy"), center: true, color: ColorTextoSuave);
                        }
                    });

                    col.Item().PaddingTop(15)
                        .BorderTop(1).BorderColor(ColorBordeSuave)
                        .PaddingTop(8)
                        .Text("Este listado es un reporte generado automáticamente por SIDIENE. " +
                              "La información mostrada es de carácter confidencial.")
                        .FontSize(7).Italic().FontColor(ColorTextoSuave);
                });

                page.Footer().Element(Footer);
            });
        }).GeneratePdf();
    }

    // ============================================================
    // QR
    // ============================================================
    private byte[]? GenerarQr(string codigoVerificacion)
    {
        if (string.IsNullOrWhiteSpace(codigoVerificacion)) return null;

        var baseUrl = _config["App:PublicUrl"] ?? "http://localhost:5173";
        var url = $"{baseUrl.TrimEnd('/')}/verificar/{codigoVerificacion}";

        using var qrGenerator = new QRCodeGenerator();
        using var qrData = qrGenerator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
        var pngQr = new PngByteQRCode(qrData);
        return pngQr.GetGraphic(20);
    }
}