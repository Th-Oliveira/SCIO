namespace SCIO.Application.Authentication;

public sealed record ContaAutenticada
{
    public required string Id { get; init; }

    public required string Email { get; init; }

    public required IReadOnlyList<string> Perfis { get; init; }
}
