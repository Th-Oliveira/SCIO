namespace SCIO.Application.Authentication;

public static class PerfisUsuario
{
    public const string Solicitante = "Solicitante";
    public const string Fornecedor = "Fornecedor";

    public static string Validar(string perfil)
    {
        return perfil switch
        {
            Solicitante => Solicitante,
            Fornecedor => Fornecedor,
            _ => throw new ArgumentException("Perfil de usuário inválido.")
        };
    }
}
