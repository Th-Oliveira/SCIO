namespace SCIO.Application.Intelligence;

public sealed record ResultadoAnalise(bool Disponivel, string Texto)
{
    public static ResultadoAnalise Indisponivel() => new(false,
        "A análise por IA está indisponível. A classificação calculada continua válida.");
}
