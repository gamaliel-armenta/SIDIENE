using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SidieneApi.DTOs;

namespace SidieneApi.Services
{
    public class PdfService : IPdfService
    {
        public byte[] GenerateExpedientePDF(ExpedienteResponseDto expediente)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                    page.Header()
                        .Text("Expediente de Incidencias")
                        .SemiBold()
                        .FontSize(20)
                        .AlignCenter();

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(column =>
                        {
                            // Datos del estudiante
                            column.Item().Text($"Estudiante: {expediente.Estudiante?.Nombres} {expediente.Estudiante?.ApellidoPaterno} {expediente.Estudiante?.ApellidoMaterno}");
                            column.Item().Text($"CURP: {expediente.Estudiante?.Curp}");
                            column.Item().Text($"Grado y Grupo: {expediente.Estudiante?.Grado}° {expediente.Estudiante?.Grupo}");
                            column.Item().PaddingBottom(10);
                            column.Item().Text($"Fecha de creación del expediente: {expediente.FechaCreacion:dd/MM/yyyy}");
                            column.Item().PaddingBottom(20);

                            // Incidencias
                            column.Item().Text("Incidencias registradas:").Bold().FontSize(14);

                            foreach (var inc in expediente.Incidencias)
                            {
                                column.Item().PaddingTop(10);
                                column.Item().Text($"➤ {inc.Motivo} - {inc.Fecha:dd/MM/yyyy}").Bold();
                                column.Item().Text($"  Severidad: {inc.NivelSeveridad}");
                                column.Item().Text($"  Descripción: {inc.Descripcion}");
                                if (inc.Acuerdos.Any())
                                {
                                    column.Item().Text("  Acuerdos:").Italic();
                                    foreach (var ac in inc.Acuerdos)
                                    {
                                        column.Item().Text($"    • {ac.Descripcion} (Estatus: {ac.Estatus})");
                                    }
                                }
                                column.Item().PaddingBottom(5);
                            }
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Página ");
                            x.CurrentPageNumber();
                        });
                });
            });

            return document.GeneratePdf();
        }
    }
}