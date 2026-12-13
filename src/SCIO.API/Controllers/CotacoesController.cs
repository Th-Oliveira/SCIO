using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCIO.Application.DTOs;
using SCIO.Application.Services;

namespace SCIO.API.Controllers;

[ApiController]
[Authorize]
[Route("api/cotacoes")]
public sealed class CotacoesController(ServicoCotacao servico) : ControladorAutenticado
{
    [HttpPost]
    [Authorize(Roles = "Solicitante")]
    public async Task<IActionResult> Cadastrar(DadosCadastroCotacao dados)
    {
        var cotacao = await servico.CadastrarAsync(UsuarioId, dados.Descricao);
        return StatusCode(StatusCodes.Status201Created, new { cotacao.Id, cotacao.Descricao, cotacao.DataCriacao });
    }

    [HttpGet]
    [Authorize(Roles = "Solicitante")]
    public async Task<IActionResult> ListarProprias()
    {
        var cotacoes = await servico.ListarDoSolicitanteAsync(UsuarioId);
        return Ok(cotacoes.Select(cotacao => new { cotacao.Id, cotacao.Descricao, cotacao.DataCriacao }));
    }

    [HttpGet("recebidas")]
    [Authorize(Roles = "Fornecedor")]
    public async Task<IActionResult> ListarRecebidas()
    {
        var cotacoes = await servico.ListarDoFornecedorAsync(UsuarioId);
        return Ok(cotacoes.Select(cotacao => new { cotacao.Id, cotacao.Descricao, cotacao.DataCriacao }));
    }

    [HttpPost("vinculos")]
    [Authorize(Roles = "Solicitante")]
    public async Task<IActionResult> VincularFornecedor(DadosVinculoFornecedor dados)
    {
        await servico.VincularFornecedorAsync(dados, UsuarioId);
        return NoContent();
    }
}
