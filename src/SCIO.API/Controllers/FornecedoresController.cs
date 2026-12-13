using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCIO.Application.DTOs;
using SCIO.Application.Services;

namespace SCIO.API.Controllers;

[ApiController]
[Authorize]
[Route("api/fornecedores")]
public sealed class FornecedoresController(ServicoFornecedor servico) : ControladorAutenticado
{
    [HttpPost]
    [Authorize(Roles = "Solicitante")]
    public async Task<IActionResult> CadastrarManual(DadosCadastroFornecedor dados)
    {
        var fornecedor = await servico.CadastrarAsync(dados.Nome);
        return StatusCode(StatusCodes.Status201Created, new { fornecedor.Id, fornecedor.Nome });
    }

    [HttpPost("proprio")]
    [Authorize(Roles = "Fornecedor")]
    public async Task<IActionResult> CadastrarProprio(DadosCadastroFornecedor dados)
    {
        var fornecedor = await servico.CadastrarAsync(dados.Nome, UsuarioId);
        return StatusCode(StatusCodes.Status201Created, new { fornecedor.Id, fornecedor.Nome });
    }

    [HttpGet]
    [Authorize(Roles = "Solicitante")]
    public async Task<IActionResult> Listar()
    {
        var fornecedores = await servico.ListarAsync();
        return Ok(fornecedores.Select(fornecedor => new { fornecedor.Id, fornecedor.Nome }));
    }
}
