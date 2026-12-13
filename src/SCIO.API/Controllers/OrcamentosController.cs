using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCIO.Application.DTOs;
using SCIO.Application.Services;

namespace SCIO.API.Controllers;

[ApiController]
[Authorize]
[Route("api/orcamentos")]
public sealed class OrcamentosController(ServicoOrcamento servico, ServicoEnvioOrcamento envio) : ControladorAutenticado
{
    [HttpPost("manual")]
    [Authorize(Roles = "Solicitante")]
    public async Task<IActionResult> CadastrarManual(DadosCadastroOrcamento dados)
    {
        var orcamento = await servico.CadastrarManualAsync(dados, UsuarioId);
        return StatusCode(StatusCodes.Status201Created, orcamento);
    }

    [HttpPost("envio")]
    [Authorize(Roles = "Fornecedor")]
    public async Task<IActionResult> Enviar(DadosCadastroOrcamento dados)
    {
        var orcamento = await envio.EnviarAsync(dados, UsuarioId);
        return StatusCode(StatusCodes.Status201Created, orcamento);
    }

    [HttpGet("cotacao/{cotacaoId:guid}")]
    [Authorize(Roles = "Solicitante")]
    public async Task<IActionResult> ListarDaCotacao(Guid cotacaoId)
    {
        return Ok(await servico.ListarDoSolicitanteAsync(cotacaoId, UsuarioId));
    }

    [HttpGet("cotacao/{cotacaoId:guid}/proprios")]
    [Authorize(Roles = "Fornecedor")]
    public async Task<IActionResult> ListarProprios(Guid cotacaoId)
    {
        return Ok(await servico.ListarDoFornecedorAsync(cotacaoId, UsuarioId));
    }
}
