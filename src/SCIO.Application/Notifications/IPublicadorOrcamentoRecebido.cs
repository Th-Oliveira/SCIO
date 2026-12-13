namespace SCIO.Application.Notifications;

public interface IPublicadorOrcamentoRecebido
{
    Task PublicarAsync(OrcamentoRecebido evento);
}
