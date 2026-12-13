using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCIO.API.Authentication;
using SCIO.Application.Authentication;

namespace SCIO.API.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/autenticacao/google")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class GoogleController(IServicoContas contas, EmissorToken emissor) : ControllerBase
{
    [HttpGet("iniciar")]
    public async Task<IActionResult> Iniciar([FromServices] IAuthenticationSchemeProvider esquemas)
    {
        if (await esquemas.GetSchemeAsync(ConfiguracaoAutenticacao.Google) is null)
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { mensagem = "Google ainda não configurado." });

        await HttpContext.SignOutAsync(ConfiguracaoAutenticacao.CookieExterno);
        return Challenge(new AuthenticationProperties
        {
            RedirectUri = "/api/autenticacao/google/concluir"
        }, ConfiguracaoAutenticacao.Google);
    }

    [HttpGet("concluir")]
    public async Task<IActionResult> Concluir()
    {
        var resultado = await HttpContext.AuthenticateAsync(ConfiguracaoAutenticacao.CookieExterno);
        await HttpContext.SignOutAsync(ConfiguracaoAutenticacao.CookieExterno);
        if (!resultado.Succeeded || resultado.Principal is null)
            return Unauthorized();

        var identidade = ExtrairIdentidade(resultado.Principal);
        if (identidade is null)
            return Unauthorized(new { mensagem = "Identidade Google sem e-mail verificado." });

        var usuario = await contas.AutenticarGoogleAsync(identidade);
        Response.Headers["Referrer-Policy"] = "no-referrer";
        return Ok(emissor.Emitir(usuario));
    }

    private static IdentidadeGoogle? ExtrairIdentidade(System.Security.Claims.ClaimsPrincipal principal)
    {
        var id = principal.FindFirst("sub")?.Value;
        var email = principal.FindFirst("email")?.Value;
        var verificado = principal.FindFirst("email_verified")?.Value;
        if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(email))
            return null;

        return bool.TryParse(verificado, out var confirmado) && confirmado
            ? new IdentidadeGoogle(id, email) : null;
    }
}
