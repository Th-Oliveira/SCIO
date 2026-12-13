using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCIO.API.Authentication;
using SCIO.Application.Authentication;

namespace SCIO.API.Controllers;

[ApiController]
[Route("api/autenticacao")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AutenticacaoController(IServicoContas contas, EmissorToken emissor)
    : ControladorAutenticado
{
    [AllowAnonymous]
    [HttpPost("registro")]
    public async Task<IActionResult> Registrar(DadosRegistro dados)
    {
        var usuario = await contas.RegistrarAsync(dados);
        return StatusCode(StatusCodes.Status201Created, usuario);
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Entrar(DadosLogin dados)
    {
        var usuario = await contas.AutenticarAsync(dados);
        if (usuario is null)
            return Unauthorized(new { mensagem = "Credenciais inválidas ou conta temporariamente bloqueada." });

        return Ok(emissor.Emitir(usuario));
    }

    [Authorize]
    [HttpGet("eu")]
    public async Task<IActionResult> ConsultarConta()
    {
        var usuario = await contas.BuscarAsync(UsuarioId);
        return usuario is null ? Unauthorized() : Ok(usuario);
    }
}
