namespace SCIO.Application.Notifications;

public sealed class ObservadorNotificacaoPush(
    RegistroCanaisPush canais, INotificadorPush notificador)
    : IObservadorOrcamentoRecebido
{
    public Task AtualizarAsync(OrcamentoRecebido evento)
    {
        var topico = canais.Buscar(evento.SolicitanteId);
        return topico is null ? Task.CompletedTask : notificador.NotificarAsync(topico);
    }
}
