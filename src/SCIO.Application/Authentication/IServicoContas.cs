namespace SCIO.Application.Authentication;

public interface IServicoContas
{
    Task<ContaAutenticada> RegistrarAsync(DadosRegistro dados);

    Task<ContaAutenticada?> AutenticarAsync(DadosLogin dados);

    Task<ContaAutenticada> AutenticarGoogleAsync(IdentidadeGoogle identidade);

    Task<ContaAutenticada?> BuscarAsync(string usuarioId);
}
