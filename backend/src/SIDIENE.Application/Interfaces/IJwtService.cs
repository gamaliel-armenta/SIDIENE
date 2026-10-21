using SIDIENE.Domain.Entities;

namespace SIDIENE.Application.Interfaces;

public interface IJwtService
{
    (string token, DateTime expira) GenerarToken(Personal personal);
}