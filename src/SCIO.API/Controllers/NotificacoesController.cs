using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCIO.Application.Notifications;

namespace SCIO.API.Controllers;

[ApiController]
[Authorize(Roles = "Solicitante")]
[Route("api/notificacoes/canal")]
public sealed class NotificacoesController(RegistroCanaisPush canais, IWebHostEnvironment ambiente)
    : ControladorAutenticado
{
    [HttpPost]
    public IActionResult Ativar()
    {
        if (!ambiente.IsDevelopment())
            return NotFound();
        return Ok(new { topico = canais.Ativar(UsuarioId) });
    }

    [HttpDelete]
    public IActionResult Desativar()
    {
        if (!ambiente.IsDevelopment())
            return NotFound();
        canais.Desativar(UsuarioId);
        return NoContent();
    }
}
