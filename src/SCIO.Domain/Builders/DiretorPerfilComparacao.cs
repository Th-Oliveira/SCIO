using SCIO.Domain.ValueObjects;

namespace SCIO.Domain.Builders;

public sealed class DiretorPerfilComparacao(IConstrutorPerfilComparacao construtor)
{
    private static readonly IReadOnlyDictionary<string, PesoCriterio[]> Perfis =
        new Dictionary<string, PesoCriterio[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["equilibrado"] = [new("preco", 50), new("prazo", 30), new("garantia", 20)],
            ["economia"] = [new("preco", 100), new("prazo", 0), new("garantia", 0)],
            ["rapidez"] = [new("preco", 0), new("prazo", 100), new("garantia", 0)],
            ["garantia"] = [new("preco", 0), new("prazo", 0), new("garantia", 100)]
        };

    public PerfilComparacao ConstruirPredefinido(string nome)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);
        if (!Perfis.TryGetValue(nome.Trim(), out var criterios))
            throw new ArgumentException("Perfil de comparação desconhecido.");

        return Construir(nome.Trim().ToLowerInvariant(), criterios);
    }

    public PerfilComparacao ConstruirPersonalizado(IReadOnlyList<PesoCriterio> criterios)
    {
        return Construir("personalizado", criterios);
    }

    private PerfilComparacao Construir(string nome, IReadOnlyList<PesoCriterio> criterios)
    {
        ArgumentNullException.ThrowIfNull(criterios);
        construtor.Iniciar(nome);
        foreach (var criterio in criterios)
            construtor.AdicionarCriterio(criterio);

        return construtor.Construir();
    }
}
