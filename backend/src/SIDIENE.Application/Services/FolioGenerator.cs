using SIDIENE.Domain.Entities;
using SIDIENE.Domain.Interfaces;

namespace SIDIENE.Application.Services;

public class FolioGenerator : IFolioGenerator
{
    private static readonly Dictionary<string, string> Talleres = new()
    {
        ["Informática"] = "INF",
        ["Industria del Vestido"] = "IND",
        ["Electrónica"] = "ELE",
        ["Carpintería"] = "CAR",
        ["Soldadura"] = "SOL",
        ["Ofimática"] = "OFI",
    };

    // ============================================================
    // EXPEDIENTE: LORU2427INFOS0
    // ============================================================
    public string GenerarFolioExpediente(Estudiante estudiante)
    {
        var prefijo = estudiante.Curp.Length >= 4
            ? estudiante.Curp[..4].ToUpperInvariant()
            : "XXXX";

        var generacion = $"{estudiante.AnioInicio % 100:D2}{estudiante.AnioFin % 100:D2}";
        var taller = Talleres.TryGetValue(estudiante.Tecnologia, out var c) ? c : "GEN";

        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var rnd = Random.Shared;
        var aleatorio = new string(Enumerable.Range(0, 3)
            .Select(_ => chars[rnd.Next(chars.Length)]).ToArray());

        return $"{prefijo}{generacion}{taller}{aleatorio}";
    }

    // ============================================================
    // INCIDENCIA: LORU-2609-001
    // ============================================================
    public string GenerarFolioIncidencia(string curpEstudiante, int secuencial)
    {
        var prefijo = curpEstudiante.Length >= 4
            ? curpEstudiante[..4].ToUpperInvariant()
            : "XXXX";

        var ahora = DateTime.UtcNow;
        var yymm = $"{ahora:yy}{ahora:MM}";

        if (secuencial < 1) secuencial = 1;
        if (secuencial > 999) secuencial = 999;

        return $"{prefijo}-{yymm}-{secuencial:D3}";
    }
}