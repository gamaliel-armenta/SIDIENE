using SidieneApi.DTOs;

namespace SidieneApi.Services
{
    public interface IPdfService
    {
        byte[] GenerateExpedientePDF(ExpedienteResponseDto expediente);
    }
}