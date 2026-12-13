namespace SCIO.Domain.ValueObjects;

public sealed class PerfilComparacao
{
    public string Nome { get; }
    public IReadOnlyList<PesoCriterio> Criterios { get; }

    internal PerfilComparacao(string nome, IReadOnlyList<PesoCriterio> criterios)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);
        ArgumentNullException.ThrowIfNull(criterios);
        if (!criterios.Any(criterio => criterio.Peso > 0))
            throw new ArgumentException("Informe pelo menos um peso positivo.");

        Nome = nome;
        Criterios = Array.AsReadOnly(criterios.ToArray());
    }
}
