namespace SCIO.Application.Notifications;

public sealed class PublicadorOrcamentoRecebido(
    IEnumerable<IObservadorOrcamentoRecebido> observadores)
    : IPublicadorOrcamentoRecebido
{
    public async Task PublicarAsync(OrcamentoRecebido evento)
    {
        ArgumentNullException.ThrowIfNull(evento);
        foreach (var observador in observadores)
            await observador.AtualizarAsync(evento);
    }
}
