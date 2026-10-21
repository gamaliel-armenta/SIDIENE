using SIDIENE.Application.DTOs;

namespace SIDIENE.Application.Interfaces;

public interface IPdfService
{
    /// <summary>Expediente completo de un estudiante (con todas sus incidencias y acuerdos)</summary>
    byte[] GenerarExpedientePdf(ExpedientePdfDto dto);

    /// <summary>Incidencia individual para imprimir y firmar</summary>
    byte[] GenerarIncidenciaPdf(IncidenciaIndividualPdfDto dto);

    /// <summary>Listado de tutores (opcionalmente filtrado)</summary>
    byte[] GenerarTutoresPdf(TutorListaPdfDto dto);

    /// <summary>Canalización con timeline de seguimiento</summary>
    byte[] GenerarCanalizacionPdf(CanalizacionPdfDto dto);
    byte[] GenerarListaExpedientesPdf(ExpedienteListaPdfDto dto);


    byte[] GenerarListaEstudiantesPdf(EstudianteListaPdfDto dto);
    byte[] GenerarListaPersonalPdf(PersonalListaPdfDto dto);
    byte[] GenerarListaIncidenciasPdf(IncidenciaListaPdfDto dto);
    byte[] GenerarListaCanalizacionesPdf(CanalizacionListaPdfDto dto);
}