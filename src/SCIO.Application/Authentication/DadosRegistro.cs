using System.ComponentModel.DataAnnotations;

namespace SCIO.Application.Authentication;

public sealed class DadosRegistro
{
    [Required, EmailAddress, MaxLength(254)]
    public string Email { get; init; } = string.Empty;

    [Required, StringLength(128, MinimumLength = 8)]
    public string Senha { get; init; } = string.Empty;

    [Required]
    public string Perfil { get; init; } = string.Empty;
}
