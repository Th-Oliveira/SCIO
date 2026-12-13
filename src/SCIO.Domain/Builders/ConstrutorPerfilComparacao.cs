using SCIO.Domain.ValueObjects;

namespace SCIO.Domain.Builders;

public sealed class ConstrutorPerfilComparacao : IConstrutorPerfilComparacao
{
    private readonly List<PesoCriterio> criterios = [];
    private string nome = string.Empty;

    public void Iniciar(string nomePerfil)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nomePerfil);
        nome = nomePerfil;
        criterios.Clear();
    }

    public void AdicionarCriterio(PesoCriterio criterio)
    {
        ArgumentNullException.ThrowIfNull(criterio);
        ArgumentException.ThrowIfNullOrWhiteSpace(criterio.Criterio);
        ArgumentOutOfRangeException.ThrowIfNegative(criterio.Peso);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(criterio.Peso, 100m);

        var nomeCriterio = criterio.Criterio.Trim().ToLowerInvariant();
        if (criterios.Any(item => item.Criterio == nomeCriterio))
            throw new ArgumentException("Não é permitido repetir um critério.");

        criterios.Add(new PesoCriterio(nomeCriterio, criterio.Peso));
    }

    public PerfilComparacao Construir()
    {
        return new PerfilComparacao(nome, criterios);
    }
}
