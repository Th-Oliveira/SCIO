namespace SCIO.Application.Notifications;

public interface IObservadorOrcamentoRecebido
{
    Task AtualizarAsync(OrcamentoRecebido evento);
}
