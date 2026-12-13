using SCIO.Domain.ValueObjects;

namespace SCIO.Domain.Builders;

public interface IConstrutorPerfilComparacao
{
    void Iniciar(string nome);
    void AdicionarCriterio(PesoCriterio criterio);
    PerfilComparacao Construir();
}
