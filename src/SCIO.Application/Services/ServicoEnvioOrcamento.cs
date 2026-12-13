using SCIO.Application.DTOs;
using SCIO.Application.Notifications;
using SCIO.Domain.Entities;

namespace SCIO.Application.Services;

public sealed class ServicoEnvioOrcamento(
    ServicoOrcamento servico, IPublicadorOrcamentoRecebido publicador)
{
    public async Task<Orcamento> EnviarAsync(DadosCadastroOrcamento dados, string usuarioId)
    {
        var evento = await servico.EnviarAsync(dados, usuarioId);
        await publicador.PublicarAsync(evento);
        return evento.Orcamento;
    }
}
