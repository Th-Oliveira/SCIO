namespace SCIO.Domain.Exceptions;

public sealed class ConflitoDeNegocioException(string mensagem) : Exception(mensagem)
{
}
