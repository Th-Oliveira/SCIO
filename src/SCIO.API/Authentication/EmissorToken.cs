using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using SCIO.Application.Authentication;

namespace SCIO.API.Authentication;

public sealed class EmissorToken(OpcoesJwt opcoes)
{
    public RespostaToken Emitir(ContaAutenticada usuario)
    {
        var agora = DateTime.UtcNow;
        var expira = agora.AddMinutes(OpcoesJwt.ValidadeMinutos);
        var token = new JwtSecurityToken(
            issuer: OpcoesJwt.Emissor,
            audience: OpcoesJwt.Publico,
            claims: CriarClaims(usuario),
            notBefore: agora,
            expires: expira,
            signingCredentials: new SigningCredentials(opcoes.Chave, SecurityAlgorithms.HmacSha256));

        return new RespostaToken
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiraEm = expira,
            Usuario = usuario
        };
    }

    private static IEnumerable<Claim> CriarClaims(ContaAutenticada usuario)
    {
        yield return new Claim(ClaimTypes.NameIdentifier, usuario.Id);
        yield return new Claim(JwtRegisteredClaimNames.Sub, usuario.Id);
        yield return new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString());
        foreach (var perfil in usuario.Perfis)
            yield return new Claim(ClaimTypes.Role, perfil);
    }
}
