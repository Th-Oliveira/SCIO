using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCIO.Application.DTOs;
using SCIO.Application.Services;

namespace SCIO.API.Controllers;

[ApiController]
[Authorize(Roles = "Solicitante")]
[Route("api/recomendacoes")]
public sealed class RecomendacoesController(ServicoRecomendacao servico) : ControladorAutenticado
{
    [HttpPost]
    public async Task<IActionResult> Recomendar(DadosComparacao dados)
    {
        return Ok(await servico.RecomendarAsync(dados, UsuarioId));
    }
}
