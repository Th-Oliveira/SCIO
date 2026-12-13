using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using SCIO.Application.Notifications;

namespace SCIO.Infrastructure.Notifications;

public sealed class AdaptadorNtfy(HttpClient cliente, ILogger<AdaptadorNtfy> logger)
    : INotificadorPush
{
    public async Task NotificarAsync(string topico)
    {
        try
        {
            using var resposta = await cliente.PostAsJsonAsync("https://ntfy.sh/", CriarMensagem(topico));
            resposta.EnsureSuccessStatusCode();
            logger.LogInformation("Notificacao Push de demonstracao aceita pelo ntfy.");
        }
        catch (HttpRequestException)
        {
            logger.LogWarning("Falha no envio Push. O orcamento permanece cadastrado.");
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Tempo de envio Push excedido. O orcamento permanece cadastrado.");
        }
    }

    private static object CriarMensagem(string topico)
    {
        return new
        {
            topic = topico,
            title = "SCIO - Demonstracao",
            message = "Novo orcamento recebido. Consulte o SCIO."
        };
    }
}
