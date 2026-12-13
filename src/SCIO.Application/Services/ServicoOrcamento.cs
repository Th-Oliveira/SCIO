using SCIO.Application.DTOs;
using SCIO.Application.Notifications;
using SCIO.Domain.Entities;
using SCIO.Domain.Exceptions;
using SCIO.Domain.Repositories;

namespace SCIO.Application.Services;

public sealed class ServicoOrcamento(
    IRepositorioOrcamento orcamentos,
    IRepositorioCotacao cotacoes)
{
    public async Task<Orcamento> CadastrarManualAsync(DadosCadastroOrcamento dados, string solicitanteId)
    {
        await cotacoes.ExigirProprietarioAsync(new DadosAcessoCotacao(dados.CotacaoId, solicitanteId));
        await BuscarFornecedorVinculadoAsync(dados);
        return await RegistrarAsync(dados);
    }

    internal async Task<OrcamentoRecebido> EnviarAsync(DadosCadastroOrcamento dados, string usuarioId)
    {
        var fornecedor = await BuscarFornecedorVinculadoAsync(dados);
        if (fornecedor.UsuarioId != usuarioId)
            throw new RecursoNaoEncontradoException("Fornecedor vinculado não encontrado para sua conta.");

        var cotacao = await cotacoes.BuscarAsync(dados.CotacaoId)
            ?? throw new RecursoNaoEncontradoException("Cotação não encontrada.");
        var orcamento = await RegistrarAsync(dados);
        return new OrcamentoRecebido(orcamento, cotacao.SolicitanteId);
    }

    public async Task<IReadOnlyList<Orcamento>> ListarDoSolicitanteAsync(Guid cotacaoId, string solicitanteId)
    {
        await cotacoes.ExigirProprietarioAsync(new DadosAcessoCotacao(cotacaoId, solicitanteId));
        return await orcamentos.ListarDaCotacaoAsync(cotacaoId);
    }

    public Task<IReadOnlyList<Orcamento>> ListarDoFornecedorAsync(Guid cotacaoId, string usuarioId)
    {
        return orcamentos.ListarDoFornecedorAsync(cotacaoId, usuarioId);
    }

    private async Task<Orcamento> RegistrarAsync(DadosCadastroOrcamento dados)
    {
        var orcamento = new Orcamento(dados.CotacaoId, dados.ParaDadosDominio());
        await orcamentos.AdicionarAsync(orcamento);
        return orcamento;
    }

    private async Task<Fornecedor> BuscarFornecedorVinculadoAsync(DadosCadastroOrcamento dados)
    {
        return await cotacoes.BuscarFornecedorVinculadoAsync(dados.CotacaoId, dados.FornecedorId)
            ?? throw new RecursoNaoEncontradoException("Fornecedor não vinculado à cotação.");
    }
}
