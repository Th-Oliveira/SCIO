using SCIO.Application.Intelligence;
using SCIO.Application.Services;
using SCIO.Infrastructure.Intelligence;

namespace SCIO.API;

public static class ConfiguracaoInteligencia
{
    public static IServiceCollection AdicionarInteligencia(
        this IServiceCollection servicos, IConfiguration configuracao)
    {
        var modelo = configuracao["Ollama:Modelo"] ?? "qwen2.5:3b";
        servicos.AddSingleton(new OpcoesOllama(modelo));
        servicos.AddScoped<ServicoRecomendacao>();
        servicos.AddHttpClient<IAnaliseOrcamentos, AdaptadorOllama>(cliente =>
        {
            cliente.BaseAddress = new Uri("http://127.0.0.1:11434/");
            cliente.Timeout = TimeSpan.FromSeconds(120);
        }).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { UseProxy = false });
        return servicos;
    }
}
