namespace SCIO.Application.Intelligence;

public sealed record OpcaoAnalise
{
    public required int Numero { get; init; }
    public required int Posicao { get; init; }
    public required decimal Preco { get; init; }
    public required int PrazoEntregaDias { get; init; }
    public required int GarantiaMeses { get; init; }
    public required decimal Pontuacao { get; init; }
}
