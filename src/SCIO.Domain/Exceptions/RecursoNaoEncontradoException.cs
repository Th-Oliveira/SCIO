namespace SCIO.Domain.Exceptions;

public sealed class RecursoNaoEncontradoException(string mensagem) : Exception(mensagem)
{
}
