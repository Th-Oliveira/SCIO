using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

namespace SCIO.API.Authentication;

public static class ConfiguracaoAutenticacao
{
    public const string Google = "Google";
    public const string CookieExterno = "SCIO.Externo";

    public static IServiceCollection AdicionarAutenticacaoScio(
        this IServiceCollection servicos, IConfiguration configuracao)
    {
        var jwt = new OpcoesJwt(configuracao);
        servicos.AddSingleton(jwt);
        servicos.AddScoped<EmissorToken>();
        var autenticacao = servicos.AddAuthentication(JwtBearerDefaults.AuthenticationScheme);
        autenticacao.AddJwtBearer(opcoes => ConfigurarJwt(opcoes, jwt));
        autenticacao.AddCookie(CookieExterno, opcoes =>
        {
            opcoes.Cookie.HttpOnly = true;
            opcoes.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            opcoes.Cookie.SameSite = SameSiteMode.Lax;
            opcoes.ExpireTimeSpan = TimeSpan.FromMinutes(3);
            opcoes.SlidingExpiration = false;
        });
        AdicionarGoogle(autenticacao, configuracao);
        return servicos;
    }

    private static void ConfigurarJwt(JwtBearerOptions opcoes, OpcoesJwt jwt)
    {
        opcoes.MapInboundClaims = false;
        opcoes.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = OpcoesJwt.Emissor,
            ValidateAudience = true,
            ValidAudience = OpcoesJwt.Publico,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = jwt.Chave,
            ValidateLifetime = true,
            RequireExpirationTime = true,
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ClockSkew = TimeSpan.FromSeconds(10),
            NameClaimType = ClaimTypes.NameIdentifier,
            RoleClaimType = ClaimTypes.Role
        };
    }

    private static void AdicionarGoogle(AuthenticationBuilder autenticacao, IConfiguration configuracao)
    {
        var id = configuracao["Google:ClientId"];
        var segredo = configuracao["Google:ClientSecret"];
        if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(segredo))
            return;

        autenticacao.AddOpenIdConnect(Google, opcoes =>
        {
            opcoes.Authority = "https://accounts.google.com";
            opcoes.ClientId = id;
            opcoes.ClientSecret = segredo;
            opcoes.SignInScheme = CookieExterno;
            opcoes.CallbackPath = "/signin-google";
            opcoes.ResponseType = OpenIdConnectResponseType.Code;
            opcoes.UsePkce = true;
            opcoes.MapInboundClaims = false;
            opcoes.SaveTokens = false;
            opcoes.Scope.Clear();
            opcoes.Scope.Add("openid");
            opcoes.Scope.Add("email");
            opcoes.Scope.Add("profile");
            opcoes.Events.OnRemoteFailure = contexto =>
            {
                contexto.HandleResponse();
                contexto.Response.StatusCode = StatusCodes.Status400BadRequest;
                return contexto.Response.WriteAsync("Não foi possível autenticar com o Google.");
            };
        });
    }
}
