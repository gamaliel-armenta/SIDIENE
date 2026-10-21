using System.Security.Claims;

namespace SIDIENE.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static string GetCurp(this ClaimsPrincipal user)
        => user.FindFirst("curp")?.Value
           ?? throw new UnauthorizedAccessException("Token sin CURP");

    public static string GetRol(this ClaimsPrincipal user)
        => user.FindFirst("rol")?.Value
           ?? throw new UnauthorizedAccessException("Token sin rol");

    public static string GetNombre(this ClaimsPrincipal user)
        => user.Identity?.Name ?? "Desconocido";
}