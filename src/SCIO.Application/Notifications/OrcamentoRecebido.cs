using SCIO.Domain.Entities;
namespace SCIO.Application.Notifications;

public sealed record OrcamentoRecebido(Orcamento Orcamento, string SolicitanteId);
