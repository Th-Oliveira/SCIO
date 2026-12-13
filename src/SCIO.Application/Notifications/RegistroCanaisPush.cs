using System.Collections.Concurrent;
using System.Security.Cryptography;

namespace SCIO.Application.Notifications;

public sealed class RegistroCanaisPush
{
    private readonly ConcurrentDictionary<string, string> canais = new();

    public string Ativar(string solicitanteId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(solicitanteId);
        return canais.GetOrAdd(solicitanteId, _ => GerarTopico());
    }

    public string? Buscar(string solicitanteId)
    {
        return canais.GetValueOrDefault(solicitanteId);
    }

    public void Desativar(string solicitanteId)
    {
        canais.TryRemove(solicitanteId, out _);
    }

    private static string GerarTopico()
    {
        return "scio-demo-" + Convert.ToHexString(RandomNumberGenerator.GetBytes(24)).ToLowerInvariant();
    }
}
