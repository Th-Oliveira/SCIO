using System.ComponentModel.DataAnnotations;

namespace SCIO.Application.Authentication;

public sealed class DadosLogin
{
    [Required, EmailAddress, MaxLength(254)]
    public string Email { get; init; } = string.Empty;

    [Required, MaxLength(128)]
    public string Senha { get; init; } = string.Empty;
}
