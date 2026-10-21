using SIDIENE.Domain.Entities;

namespace SIDIENE.Domain.Interfaces;

public interface IFolioGenerator
{
    string GenerarFolioExpediente(Estudiante estudiante);
    string GenerarFolioIncidencia(string curpEstudiante, int secuencial);
}