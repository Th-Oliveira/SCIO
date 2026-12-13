using SCIO.Application.DTOs;
using SCIO.Domain.Entities;
using SCIO.Domain.Exceptions;
using SCIO.Domain.Repositories;

namespace SCIO.Application.Services;

public sealed class ServicoCotacao(
    IRepositorioCotacao cotacoes,
    IRepositorioFornecedor fornecedores)
{
    public async Task<Cotacao> CadastrarAsync(string solicitanteId, string descricao)
    {
        var cotacao = new Cotacao(solicitanteId, descricao);
        await cotacoes.AdicionarAsync(cotacao);
        return cotacao;
    }

    public Task<IReadOnlyList<Cotacao>> ListarDoSolicitanteAsync(string solicitanteId)
    {
        return cotacoes.ListarDoSolicitanteAsync(solicitanteId);
    }

    public Task<IReadOnlyList<Cotacao>> ListarDoFornecedorAsync(string usuarioId)
    {
        return cotacoes.ListarDoFornecedorAsync(usuarioId);
    }

    public async Task VincularFornecedorAsync(DadosVinculoFornecedor dados, string solicitanteId)
    {
        await cotacoes.ExigirProprietarioAsync(new DadosAcessoCotacao(dados.CotacaoId, solicitanteId));
        await ExigirFornecedorAsync(dados.FornecedorId);
        await ExigirVinculoInexistenteAsync(dados);

        var vinculo = new CotacaoFornecedor(dados.CotacaoId, dados.FornecedorId);
        await cotacoes.VincularAsync(vinculo);
    }


    private async Task ExigirFornecedorAsync(Guid fornecedorId)
    {
        if (await fornecedores.BuscarAsync(fornecedorId) is null)
            throw new RecursoNaoEncontradoException("Fornecedor não encontrado.");
    }

    private async Task ExigirVinculoInexistenteAsync(DadosVinculoFornecedor dados)
    {
        var fornecedor = await cotacoes.BuscarFornecedorVinculadoAsync(
            dados.CotacaoId, dados.FornecedorId);

        if (fornecedor is not null)
            throw new ConflitoDeNegocioException("Fornecedor já vinculado à cotação.");
    }
}
