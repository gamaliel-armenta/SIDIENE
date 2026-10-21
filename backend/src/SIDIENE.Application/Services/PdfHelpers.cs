using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace SIDIENE.Application.Services;

public static class PdfHelpers
{
    // ============================================================
    // PALETA INSTITUCIONAL (oklch → hex equivalente)
    // ============================================================
    public static readonly string ColorPrimario   = "#7A1235"; // Guinda
    public static readonly string ColorSecundario = "#B84A1E"; // Naranja
    public static readonly string ColorDanger     = "#C81E1E"; // Rojo
    public static readonly string ColorWarning    = "#E5A100"; // Ámbar
    public static readonly string ColorTextoSuave = "#6B7280";
    public static readonly string ColorBordeSuave = "#E5E7EB";

    public static string EstadoCanalizacionColor(string tipo) => tipo switch
{
    "CREACION"     => ColorPrimario,
    "ACTUALIZACION" => ColorSecundario,
    "SEGUIMIENTO"  => ColorWarning,
    "CERRADO"      => "#059669",
    "REAPERTURA"   => ColorDanger,
    _              => ColorTextoSuave,
};

    // ============================================================
    // HEADER INSTITUCIONAL CON LOGOS
    // ============================================================
public static void Header(
    IContainer container,
    string tituloDocumento,
    string? folio,
    DateTime? fecha,
    byte[]? qrBytes = null)
{
    container.Column(col =>
    {
        col.Item().Background(Colors.White).Padding(10).Row(row =>
        {
            row.ConstantItem(70).Height(55).Element(c =>
                RenderLogo(c, "tec56-2026.png"));

            row.RelativeItem().AlignCenter().Column(c =>
            {
                c.Item().AlignCenter().Text("ESCUELA SECUNDARIA TÉCNICA No. 56")
                    .FontSize(14).Bold().FontColor(ColorPrimario);
                c.Item().AlignCenter().Text("\"José Luis Osuna Villa\"")
                    .FontSize(12).FontColor(ColorPrimario).Italic();
                c.Item().AlignCenter().PaddingTop(6).Text("CT. 26DST0056S")
                    .FontSize(8).FontColor(ColorSecundario).LetterSpacing(0.05f);
                c.Item().AlignCenter().PaddingTop(2).Text("Proyecto SIDIENE")
                    .FontSize(8).FontColor(ColorSecundario).LetterSpacing(0.05f);
                c.Item().AlignCenter().PaddingTop(2)
                    .Text("Sistema de Digitalización de Incidencias y Expedientes para la Nueva Escuela")
                    .FontSize(8).FontColor(ColorSecundario).LetterSpacing(0.05f);
            });

            row.ConstantItem(70).Height(55).Element(c =>
                RenderLogo(c, "sec-2026.png"));
        });

        col.Item().Height(3).Background(ColorSecundario);

        col.Item().PaddingTop(10).PaddingBottom(6).Row(row =>
        {
            row.RelativeItem().Column(c =>
            {
                c.Item().Text(tituloDocumento).FontSize(11).Bold().FontColor(ColorPrimario);
                if (!string.IsNullOrWhiteSpace(folio))
                    c.Item().Text($"Folio: {folio}")
                        .FontSize(8).FontColor(ColorTextoSuave).FontFamily("Lato");
            });

            if (fecha.HasValue)
            {
                row.ConstantItem(140).AlignRight().Column(c =>
                {
                    c.Item().AlignRight().Text("Fecha de emisión")
                        .FontSize(7).FontColor(ColorTextoSuave);
                    c.Item().AlignRight().Text(fecha.Value.ToString("dd/MM/yyyy HH:mm"))
                        .FontSize(8).Bold().FontColor(ColorPrimario);
                });
            }

            if (qrBytes is not null && qrBytes.Length > 0)
            {
                row.ConstantItem(70).Height(70).Element(c =>
                    c.Image(qrBytes).FitArea());
            }
        });

        col.Item().Height(1).Background(ColorBordeSuave);
    });
}

    // Fallback: si el archivo del logo no existe, dibuja un recuadro con iniciales
    private static void RenderLogo(IContainer container, string nombreArchivo)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Assets", nombreArchivo);

        if (File.Exists(path))
        {
            container.Image(path).FitArea();
        }
        else
        {
            // Placeholder elegante: cuadro blanco semitransparente con iniciales
            container.Background("#FFFFFF22")
                .Border(1).BorderColor("#FFFFFF55")
                .AlignCenter().AlignMiddle()
                .Text(nombreArchivo.Contains("izq") ? "ET56" : "SEP")
                .FontSize(10).Bold().FontColor(Colors.White);
        }
    }

    // ============================================================
    // Footer
    // ============================================================
    public static void Footer(IContainer container)
    {
        container.Column(col =>
        {
            col.Item().Height(1).Background(ColorBordeSuave);
            col.Item().PaddingTop(4).Row(row =>
            {
                row.RelativeItem().Text("SIDIENE · Escuela Secundaria Técnica No. 56")
                    .FontSize(7).FontColor(ColorTextoSuave);
                row.ConstantItem(200).AlignRight()
                    .Text(text =>
                    {
                        text.Span("Página ").FontSize(7).FontColor(ColorTextoSuave);
                        text.CurrentPageNumber().FontSize(7).Bold().FontColor(ColorPrimario);
                        text.Span(" de ").FontSize(7).FontColor(ColorTextoSuave);
                        text.TotalPages().FontSize(7).Bold().FontColor(ColorPrimario);
                    });
            });
        });
    }

    // ============================================================
    // Sección con título y borde guinda
    // ============================================================
    public static void Seccion(IContainer container, string titulo, Action<IContainer> contenido)
    {
        container.Column(col =>
        {
            col.Item().PaddingBottom(6).Row(row =>
            {
                row.ConstantItem(4).Height(14).Background(ColorPrimario);
                row.ConstantItem(6);
                row.RelativeItem().AlignMiddle().Text(titulo)
                    .FontSize(10).Bold().FontColor(ColorPrimario);
            });
            col.Item().Element(contenido);
        });
    }

    // ============================================================
    // Tabla de datos clave/valor
    // ============================================================
    public static void TablaDatos(IContainer container, params (string key, string value)[] datos)
    {
        container.Column(col =>
        {
            foreach (var (key, value) in datos)
            {
                col.Item().PaddingBottom(3).Row(row =>
                {
                    row.ConstantItem(110).Text(key)
                        .FontSize(8).FontColor(ColorTextoSuave).Bold();
                    row.RelativeItem().Text(value ?? "—")
                        .FontSize(9).FontColor("#1F2937");
                });
            }
        });
    }

    // ============================================================
    // Colores de severidad/estado
    // ============================================================
    public static string SeveridadColor(string sev) => sev switch
    {
        "Leve"     => ColorWarning,
        "Moderado" => ColorSecundario,
        "Grave"    => ColorDanger,
        "MuyGrave" => ColorPrimario,
        _          => ColorTextoSuave,
    };

    public static string EstadoColor(string estado) => estado switch
    {
        "PENDIENTE" => ColorWarning,
        "VALIDADO"  => "#059669",
        "CERRADO"   => ColorTextoSuave,
        _           => ColorTextoSuave,
    };

    public static string EstatusAcuerdoColor(string estatus) => estatus switch
    {
        "ABIERTO"    => ColorSecundario,
        "EN_PROCESO" => ColorWarning,
        "CERRADO"    => "#059669",
        _            => ColorTextoSuave,
    };

    // ============================================================
    // Firmas
    // ============================================================
    public static void Firmas(IContainer container, params string[] firmas)
    {
        container.PaddingTop(40).Row(row =>
        {
            foreach (var f in firmas)
            {
                row.RelativeItem().AlignCenter().Column(c =>
                {
                    c.Item().Width(140).Height(1).Background("#374151");
                    c.Item().PaddingTop(4).Text(f)
                        .FontSize(8).FontColor(ColorTextoSuave).AlignCenter();
                });
            }
        });
    }
}