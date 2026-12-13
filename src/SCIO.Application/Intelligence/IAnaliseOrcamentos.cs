namespace SCIO.Application.Intelligence;

public interface IAnaliseOrcamentos
{
    Task<ResultadoAnalise> AnalisarAsync(DadosAnalise dados);
}
