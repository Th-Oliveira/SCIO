using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace SCIO.API.Controllers;

public abstract class ControladorAutenticado : ControllerBase
{
    protected string UsuarioId => User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new InvalidOperationException("Identidade sem identificador.");
}
