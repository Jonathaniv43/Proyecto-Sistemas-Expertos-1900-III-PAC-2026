using System.Text.Json;
using Microsoft.Extensions.Logging;
using Norvia.Application.Common.Correo;

namespace Norvia.E2E;

/// <summary>Sustituto de Resend solo en el host E2E: escribe JSONL para que Playwright lea el código de activación.</summary>
internal sealed class CorreoJsonlCaptura(ILogger<CorreoJsonlCaptura> log) : IEnvioCorreo
{
    private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public Task<ResultadoEnvioCorreo> EnviarAsync(MensajeCorreo mensaje, CancellationToken cancellationToken)
    {
        try
        {
            var ruta = E2eStackSettings.CorreosJsonlPath;
            var linea = JsonSerializer.Serialize(new
            {
                destino = mensaje.Destino,
                asunto = mensaje.Asunto,
                cuerpoHtml = mensaje.CuerpoHtml,
            }, Json);
            File.AppendAllText(ruta, linea + Environment.NewLine);
            log.LogInformation("Correo E2E capturado para {Destino}", mensaje.Destino);
            return Task.FromResult(ResultadoEnvioCorreo.Exito);
        }
        catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
        {
            log.LogError(ex, "No se pudo escribir el correo E2E para {Destino}", mensaje.Destino);
            return Task.FromResult(ResultadoEnvioCorreo.Fallo(ex.Message));
        }
    }
}