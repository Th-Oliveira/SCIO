using SCIO.Application.Notifications;
using SCIO.Domain.Entities;
using SCIO.Domain.ValueObjects;
using Xunit;

namespace SCIO.Tests.Application;

public sealed class NotificacoesTests
{
    [Fact]
    public void DeveIsolarCanaisPorSolicitante()
    {
        var canais = new RegistroCanaisPush();
        var primeiro = canais.Ativar("primeiro");
        Assert.Equal(primeiro, canais.Ativar("primeiro"));
        Assert.NotEqual(primeiro, canais.Ativar("segundo"));
    }

    [Fact]
    public void DeveDesativarCanal()
    {
        var canais = new RegistroCanaisPush();
        canais.Ativar("primeiro");
        canais.Desativar("primeiro");
        Assert.Null(canais.Buscar("primeiro"));
    }

    [Fact]
    public async Task DeveNotificarSomenteCanalDoSolicitante()
    {
        var canais = new RegistroCanaisPush();
        var topico = canais.Ativar("primeiro");
        canais.Ativar("segundo");
        var notificador = new NotificadorTeste();
        var observador = new ObservadorNotificacaoPush(canais, notificador);
        await observador.AtualizarAsync(CriarEvento("primeiro"));
        Assert.Equal(topico, Assert.Single(notificador.Topicos));
    }

    [Fact]
    public async Task NaoDeveEnviarSemCanalAtivado()
    {
        var notificador = new NotificadorTeste();
        var observador = new ObservadorNotificacaoPush(new RegistroCanaisPush(), notificador);
        await observador.AtualizarAsync(CriarEvento("primeiro"));
        Assert.Empty(notificador.Topicos);
    }

    [Fact]
    public async Task DevePublicarParaTodosOsObservadores()
    {
        var primeiro = new ObservadorTeste();
        var segundo = new ObservadorTeste();
        var publicador = new PublicadorOrcamentoRecebido([primeiro, segundo]);
        var evento = CriarEvento("primeiro");
        await publicador.PublicarAsync(evento);
        Assert.Same(evento, primeiro.Evento);
        Assert.Same(evento, segundo.Evento);
    }

    private static OrcamentoRecebido CriarEvento(string solicitanteId)
    {
        var dados = new DadosOrcamento
        {
            FornecedorId = Guid.NewGuid(), Preco = 100m,
            PrazoEntregaDias = 2, GarantiaMeses = 6
        };
        return new OrcamentoRecebido(new Orcamento(Guid.NewGuid(), dados), solicitanteId);
    }

    private sealed class NotificadorTeste : INotificadorPush
    {
        public List<string> Topicos { get; } = [];
        public Task NotificarAsync(string topico)
        {
            Topicos.Add(topico);
            return Task.CompletedTask;
        }
    }

    private sealed class ObservadorTeste : IObservadorOrcamentoRecebido
    {
        public OrcamentoRecebido? Evento { get; private set; }
        public Task AtualizarAsync(OrcamentoRecebido evento)
        {
            Evento = evento;
            return Task.CompletedTask;
        }
    }
}
