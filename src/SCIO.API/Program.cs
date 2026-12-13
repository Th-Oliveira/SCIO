using SCIO.API;
using SCIO.Application.Notifications;
using SCIO.Infrastructure.Notifications;
using SCIO.API.Authentication;
using SCIO.API.Filters;
using SCIO.Application.Services;
using SCIO.Infrastructure;
using SCIO.Infrastructure.Authentication;
using SCIO.Domain.Strategies;

var builder = WebApplication.CreateBuilder(args);

var caminhoBanco = Path.Combine(builder.Environment.ContentRootPath, "scio.db");
builder.Services.AdicionarPersistencia(caminhoBanco);
builder.Services.AdicionarRepositorios();
builder.Services.AddScoped<ServicoCotacao>();
builder.Services.AddScoped<ServicoFornecedor>();
builder.Services.AddScoped<ServicoOrcamento>();
builder.Services.AddScoped<ServicoEnvioOrcamento>();
builder.Services.AddSingleton<RegistroCanaisPush>();
builder.Services.AddScoped<IPublicadorOrcamentoRecebido, PublicadorOrcamentoRecebido>();
builder.Services.AddScoped<IObservadorOrcamentoRecebido, ObservadorNotificacaoPush>();
builder.Services.AddHttpClient<INotificadorPush, AdaptadorNtfy>(cliente =>
    cliente.Timeout = TimeSpan.FromSeconds(5));
builder.Services.AddScoped<ServicoComparacao>();
builder.Services.AdicionarInteligencia(builder.Configuration);
builder.Services.AddScoped<ComparadorOrcamentos>();
builder.Services.AddScoped<IEstrategiaAvaliacao, AvaliacaoPorPreco>();
builder.Services.AddScoped<IEstrategiaAvaliacao, AvaliacaoPorPrazo>();
builder.Services.AddScoped<IEstrategiaAvaliacao, AvaliacaoPorGarantia>();

builder.Services.AdicionarContas();
builder.Services.AdicionarAutenticacaoScio(builder.Configuration);
builder.Services.AddAuthorization();
builder.Services.AddControllers(opcoes => opcoes.Filters.Add<FiltroExcecoesNegocio>());
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
