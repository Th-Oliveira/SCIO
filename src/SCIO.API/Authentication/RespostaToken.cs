using SCIO.Application.Authentication;

namespace SCIO.API.Authentication;

public sealed record RespostaToken
{
    public required string Token { get; init; }

    public required DateTime ExpiraEm { get; init; }

    public required ContaAutenticada Usuario { get; init; }
}
