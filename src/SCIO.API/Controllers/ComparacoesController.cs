using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCIO.Application.DTOs;
using SCIO.Application.Services;

namespace SCIO.API.Controllers;

[ApiController]
[Authorize(Roles = "Solicitante")]
[Route("api/comparacoes")]
public sealed class ComparacoesController(ServicoComparacao servico) : ControladorAutenticado
{
    [HttpPost]
    public async Task<IActionResult> Comparar(DadosComparacao dados)
    {
        return Ok(await servico.CompararAsync(dados, UsuarioId));
    }
}
