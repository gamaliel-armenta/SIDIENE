using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;
using SIDIENE.Application.DTOs;
using SIDIENE.Application.Interfaces;

namespace SIDIENE.Application.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration config, ILogger<EmailService> logger)
    {
        _config = config;
        _logger = logger;
    }

    // ─────────────────────────────────────────────────────────────
    //  ENVÍO GENÉRICO
    // ─────────────────────────────────────────────────────────────
    public async Task EnviarAsync(EmailMessageDto mensaje, CancellationToken ct = default)
    {
        try
        {
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(
                _config["Email:FromName"] ?? "SIDIENE",
                _config["Email:FromEmail"] ?? throw new InvalidOperationException("Email:FromEmail no configurado")));

            email.To.Add(MailboxAddress.Parse(mensaje.To));
            email.Subject = mensaje.Subject;

            var bodyBuilder = new BodyBuilder { HtmlBody = mensaje.HtmlBody };
            email.Body = bodyBuilder.ToMessageBody();

            var host = _config["Email:SmtpHost"]
                ?? throw new InvalidOperationException("Email:SmtpHost no configurado");
            var port = int.Parse(_config["Email:SmtpPort"] ?? "587");
            var useSsl = bool.Parse(_config["Email:UseSsl"] ?? "true");
            var username = _config["Email:Username"]
                ?? throw new InvalidOperationException("Email:Username no configurado");
            var password = _config["Email:Password"]
                ?? throw new InvalidOperationException("Email:Password no configurado");

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(host, port,
                useSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.None, ct);
            await smtp.AuthenticateAsync(username, password, ct);
            await smtp.SendAsync(email, ct);
            await smtp.DisconnectAsync(true, ct);

            _logger.LogInformation("Email enviado a {To}", mensaje.To);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error enviando email a {To}", mensaje.To);
            throw;
        }
    }

    // ─────────────────────────────────────────────────────────────
    //  NOTIFICACIÓN: INCIDENCIA
    // ─────────────────────────────────────────────────────────────
    public async Task NotificarIncidenciaAsync(IncidenciaEmailDto dto, CancellationToken ct = default)
    {
        var cuerpo = $@"
          <!-- Cuerpo del correo -->
          <tr>
            <td style='padding:36px 32px 32px;background-color:#ffffff;'>

              <p style='margin:0 0 8px;font-size:11px;line-height:1.5;
                        font-weight:bold;letter-spacing:1.5px;
                        text-transform:uppercase;color:#9c7544;'>
                Notificación oficial
              </p>

              <h2 style='margin:0 0 24px;font-size:22px;line-height:1.35;
                         font-weight:bold;color:#80163d;'>
                Incidencia registrada
              </h2>

              <p style='margin:0 0 16px;font-size:15px;line-height:1.7;
                        color:#343b46;'>
                Estimado(a)
                <strong style='color:#174d43;'>{dto.TutorNombre}</strong>:
              </p>

              <p style='margin:0 0 24px;font-size:14px;line-height:1.8;
                        color:#596575;'>
                Le informamos que se ha registrado y validado una incidencia
                para el/la estudiante
                <strong style='color:#174d43;'>{dto.EstudianteNombre}</strong>.
              </p>

              <!-- Bloque de datos -->
              <table role='presentation' width='100%' cellspacing='0'
                     cellpadding='0' border='0'
                     style='border-collapse:collapse;margin:0 0 24px;
                            background-color:#faf8f4;border:1px solid #e6dccd;'>
                <tr>
                  <td style='padding:20px 24px;'>

                    <p style='margin:0 0 4px;font-size:10px;line-height:1.5;
                              font-weight:bold;letter-spacing:2px;
                              color:#8a6a43;text-transform:uppercase;'>
                      Fecha
                    </p>
                    <p style='margin:0 0 16px;font-size:14px;line-height:1.6;
                              color:#343b46;'>
                      {dto.Fecha:dd/MM/yyyy HH:mm}
                    </p>

                    <p style='margin:0 0 4px;font-size:10px;line-height:1.5;
                              font-weight:bold;letter-spacing:2px;
                              color:#8a6a43;text-transform:uppercase;'>
                      Motivo
                    </p>
                    <p style='margin:0 0 16px;font-size:14px;line-height:1.6;
                              color:#343b46;'>
                      {dto.Motivo}
                    </p>

                    <p style='margin:0 0 4px;font-size:10px;line-height:1.5;
                              font-weight:bold;letter-spacing:2px;
                              color:#8a6a43;text-transform:uppercase;'>
                      Nivel de severidad
                    </p>
                    <p style='margin:0 0 16px;font-size:14px;line-height:1.6;'>
                      {BadgeSeveridad(dto.NivelSeveridad)}
                    </p>

                    <p style='margin:0 0 4px;font-size:10px;line-height:1.5;
                              font-weight:bold;letter-spacing:2px;
                              color:#8a6a43;text-transform:uppercase;'>
                      Descripción
                    </p>
                    <p style='margin:0 0 16px;font-size:14px;line-height:1.7;
                              color:#343b46;'>
                      {dto.Descripcion}
                    </p>

                    <p style='margin:0 0 4px;font-size:10px;line-height:1.5;
                              font-weight:bold;letter-spacing:2px;
                              color:#8a6a43;text-transform:uppercase;'>
                      Folio de expediente
                    </p>
                    <p style='margin:0;font-family:""Courier New"",monospace;
                              font-size:14px;line-height:1.6;font-weight:bold;
                              color:#80163d;'>
                      {dto.FolioExpediente}
                    </p>

                  </td>
                </tr>
              </table>

              <!-- Aviso -->
              <table role='presentation' width='100%' cellspacing='0'
                     cellpadding='0' border='0'
                     style='border-collapse:collapse;margin:0 0 24px;'>
                <tr>
                  <td width='5' style='background-color:#b58a50;
                                       font-size:0;line-height:0;'>&nbsp;</td>
                  <td style='padding:12px 16px;background-color:#f8f6f1;'>
                    <p style='margin:0;font-size:13px;line-height:1.7;
                              color:#596575;'>
                      <strong style='color:#174d43;'>Aclaraciones:</strong>
                      comuníquese directamente con la institución.
                    </p>
                  </td>
                </tr>
              </table>

              <p style='margin:0;font-size:13px;line-height:1.8;
                        color:#727b87;'>
                Conserve este correo como comprobante de la notificación.
              </p>

            </td>
          </tr>";

        var html = LayoutInstitucional(
            tituloDocumento: "Notificación de incidencia | SIDIENE",
            cuerpoHtml: cuerpo);

        await EnviarAsync(new EmailMessageDto(
            To: dto.TutorEmail,
            Subject: $"Incidencia registrada - {dto.EstudianteNombre}",
            HtmlBody: html
        ), ct);
    }

    // ─────────────────────────────────────────────────────────────
    //  NOTIFICACIÓN: RECUPERACIÓN DE CONTRASEÑA
    // ─────────────────────────────────────────────────────────────
    public async Task NotificarRecuperacionPasswordAsync(
        RecuperacionPasswordEmailDto dto, CancellationToken ct = default)
    {
        var cuerpo = $@"
          <!-- Cuerpo del correo -->
          <tr>
            <td style='padding:36px 32px 32px;background-color:#ffffff;'>

              <p style='margin:0 0 8px;font-size:11px;line-height:1.5;
                        font-weight:bold;letter-spacing:1.5px;
                        text-transform:uppercase;color:#9c7544;'>
                Seguridad de la cuenta
              </p>

              <h2 style='margin:0 0 24px;font-size:22px;line-height:1.35;
                         font-weight:bold;color:#80163d;'>
                Recuperación de contraseña
              </h2>

              <p style='margin:0 0 16px;font-size:15px;line-height:1.7;
                        color:#343b46;'>
                Estimado(a)
                <strong style='color:#174d43;'>{dto.DestinatarioNombre}</strong>:
              </p>

              <p style='margin:0 0 24px;font-size:14px;line-height:1.8;
                        color:#596575;'>
                Recibimos una solicitud para restablecer tu contraseña
                en SIDIENE. Para continuar con el proceso, ingresa el
                siguiente código de verificación:
              </p>

              <!-- Código de verificación -->
              <table role='presentation' width='100%' cellspacing='0'
                     cellpadding='0' border='0'
                     style='border-collapse:collapse;margin:0 0 24px;'>
                <tr>
                  <td align='center'
                      style='padding:24px 12px;background-color:#faf8f4;
                             border:1px solid #e6dccd;'>
                    <p style='margin:0 0 12px;font-size:10px;line-height:1.5;
                              font-weight:bold;letter-spacing:2px;
                              color:#8a6a43;text-transform:uppercase;'>
                      Código de verificación
                    </p>
                    <p style='margin:0;font-family:""Courier New"",monospace;
                              font-size:32px;line-height:1.4;font-weight:bold;
                              letter-spacing:7px;color:#80163d;'>
                      {dto.Codigo}
                    </p>
                  </td>
                </tr>
              </table>

              <!-- Vigencia -->
              <table role='presentation' width='100%' cellspacing='0'
                     cellpadding='0' border='0'
                     style='border-collapse:collapse;margin:0 0 24px;'>
                <tr>
                  <td width='5' style='background-color:#b58a50;
                                       font-size:0;line-height:0;'>&nbsp;</td>
                  <td style='padding:12px 16px;background-color:#f8f6f1;'>
                    <p style='margin:0;font-size:13px;line-height:1.7;
                              color:#596575;'>
                      <strong style='color:#174d43;'>
                        Vigencia del código:
                      </strong>
                      {dto.MinutosExpiracion} minutos.
                    </p>
                  </td>
                </tr>
              </table>

              <p style='margin:0;font-size:13px;line-height:1.8;
                        color:#727b87;'>
                Si no solicitaste este cambio, puedes ignorar este correo.
                Tu contraseña actual seguirá siendo válida.
              </p>

            </td>
          </tr>";

        var html = LayoutInstitucional(
            tituloDocumento: "Recuperación de contraseña | SIDIENE",
            cuerpoHtml: cuerpo);

        await EnviarAsync(new EmailMessageDto(
            To: dto.DestinatarioEmail,
            Subject: "Código de recuperación de contraseña - SIDIENE",
            HtmlBody: html
        ), ct);
    }

    // ─────────────────────────────────────────────────────────────
    //  HELPERS PRIVADOS
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Envuelve el contenido del cuerpo con el layout institucional común:
    /// encabezado, franja tricolor, cuerpo, pie y cierre cromático.
    /// </summary>
    private static string LayoutInstitucional(string tituloDocumento, string cuerpoHtml) => $@"
<!DOCTYPE html>
<html>
<head>
  <meta charset='utf-8'>
  <meta name='viewport' content='width=device-width, initial-scale=1.0'>
  <meta name='color-scheme' content='light'>
  <title>{tituloDocumento}</title>
</head>
<body style='margin:0;padding:0;background-color:#f5f4f1;
             font-family:Arial,Helvetica,sans-serif;color:#343b46;'>

  <table role='presentation' width='100%' cellspacing='0' cellpadding='0'
         border='0' style='border-collapse:collapse;background-color:#f5f4f1;'>
    <tr>
      <td align='center' style='padding:32px 12px;'>

        <table role='presentation' width='600' cellspacing='0' cellpadding='0'
               border='0' style='width:100%;max-width:600px;
                      border-collapse:collapse;background-color:#ffffff;'>

          <!-- Encabezado institucional -->
          <tr>
            <td style='padding:28px 32px 24px;background-color:#ffffff;
                       border-bottom:1px solid #e5dfd6;'>
              <p style='margin:0 0 6px;font-size:11px;line-height:1.4;
                        font-weight:bold;letter-spacing:2px;color:#9c7544;
                        text-transform:uppercase;'>
                Sistema institucional educativo
              </p>
              <h1 style='margin:0;font-size:23px;line-height:1.3;
                         font-weight:bold;color:#80163d;'>
                SIDIENE
              </h1>
              <p style='margin:5px 0 0;font-size:13px;line-height:1.5;
                        color:#596575;'>
                Escuela Secundaria Técnica No. 56
              </p>
              <p style='margin:3px 0 0;font-size:11px;line-height:1.5;
                        color:#8a6a43;letter-spacing:0.5px;'>
                JOSÉ LUIS OSUNA VILLA
              </p>
            </td>
          </tr>

          <!-- Franja tricolor -->
          <tr>
            <td style='padding:0;font-size:0;line-height:0;'>
              <table role='presentation' width='100%' cellspacing='0'
                     cellpadding='0' border='0' style='border-collapse:collapse;'>
                <tr>
                  <td width='38%' height='6' style='background-color:#80163d;
                      font-size:0;line-height:0;'>&nbsp;</td>
                  <td width='24%' height='6' style='background-color:#b58a50;
                      font-size:0;line-height:0;'>&nbsp;</td>
                  <td width='38%' height='6' style='background-color:#174d43;
                      font-size:0;line-height:0;'>&nbsp;</td>
                </tr>
              </table>
            </td>
          </tr>

          {cuerpoHtml}

          <!-- Pie institucional -->
          <tr>
            <td style='padding:24px 32px 20px;background-color:#faf9f6;
                       border-top:1px solid #e5dfd6;'>
              <p style='margin:0 0 8px;font-size:14px;line-height:1.5;
                        font-weight:bold;color:#80163d;'>
                SIDIENE
              </p>
              <p style='margin:0 0 14px;font-size:12px;line-height:1.7;
                        color:#596575;'>
                Escuela Secundaria Técnica No. 56<br>
                &quot;José Luis Osuna Villa&quot;
              </p>
              <p style='margin:0;font-size:10px;line-height:1.7;
                        color:#858b93;'>
                Este mensaje fue generado automáticamente por el sistema.
                Por favor, no respondas a este correo.
              </p>
            </td>
          </tr>

          <!-- Cierre cromático -->
          <tr>
            <td style='padding:0;font-size:0;line-height:0;'>
              <table role='presentation' width='100%' cellspacing='0'
                     cellpadding='0' border='0' style='border-collapse:collapse;'>
                <tr>
                  <td width='38%' height='8' style='background-color:#80163d;
                      font-size:0;line-height:0;'>&nbsp;</td>
                  <td width='24%' height='8' style='background-color:#b58a50;
                      font-size:0;line-height:0;'>&nbsp;</td>
                  <td width='38%' height='8' style='background-color:#174d43;
                      font-size:0;line-height:0;'>&nbsp;</td>
                </tr>
              </table>
            </td>
          </tr>

        </table>

      </td>
    </tr>
  </table>

</body>
</html>";

    /// <summary>
    /// Genera un badge HTML con el color según el nivel de severidad.
    /// </summary>
    private static string BadgeSeveridad(string nivel)
    {
        var (bg, fg) = nivel.Trim().ToLowerInvariant() switch
        {
            "leve"      => ("#e8f5e9", "#2e7d32"),
            "moderado"  => ("#fff8e1", "#f57f17"),
            "grave"     => ("#ffebee", "#c62828"),
            "muy grave" => ("#b71c1c", "#ffffff"),
            _           => ("#f0f0f0", "#666666")
        };

        return $@"<span style='display:inline-block;padding:5px 12px;
                     border-radius:12px;font-size:12px;font-weight:bold;
                     letter-spacing:0.3px;background-color:{bg};color:{fg};'>
                     {nivel}</span>";
    }
}