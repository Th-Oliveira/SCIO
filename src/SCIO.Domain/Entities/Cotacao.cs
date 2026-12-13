namespace SCIO.Domain.Entities;

public class Cotacao
{
    public Guid Id { get; private set; }

    public string SolicitanteId { get; private set; } = string.Empty;

    public string Descricao { get; private set; } = string.Empty;

    public DateTimeOffset DataCriacao { get; private set; }

    private Cotacao()
    {
    }

    public Cotacao(string solicitanteId, string descricao)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(solicitanteId);
        ArgumentException.ThrowIfNullOrWhiteSpace(descricao);

        Id = Guid.NewGuid();
        SolicitanteId = solicitanteId;
        Descricao = descricao.Trim();
        DataCriacao = DateTimeOffset.UtcNow;
    }
}