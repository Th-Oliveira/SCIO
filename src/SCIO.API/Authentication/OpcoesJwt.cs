using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace SCIO.API.Authentication;

public sealed class OpcoesJwt
{
    public const string Emissor = "SCIO";
    public const string Publico = "SCIO.API";
    public const int ValidadeMinutos = 30;

    public SymmetricSecurityKey Chave { get; }

    public OpcoesJwt(IConfiguration configuracao)
    {
        var segredo = configuracao["Jwt:Chave"];
        if (string.IsNullOrWhiteSpace(segredo) || Encoding.UTF8.GetByteCount(segredo) < 32)
            throw new InvalidOperationException("Configure Jwt:Chave com pelo menos 32 bytes em User Secrets.");

        Chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(segredo));
    }
}
