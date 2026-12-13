using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SCIO.Domain.Exceptions;

namespace SCIO.API.Filters;

public sealed class FiltroExcecoesNegocio : IExceptionFilter
{
    public void OnException(ExceptionContext contexto)
    {
        var status = contexto.Exception switch
        {
            RecursoNaoEncontradoException => StatusCodes.Status404NotFound,
            ConflitoDeNegocioException => StatusCodes.Status409Conflict,
            ArgumentException => StatusCodes.Status400BadRequest,
            _ => 0
        };

        if (status == 0)
            return;

        contexto.Result = new ObjectResult(new ProblemDetails
        {
            Status = status,
            Title = "Não foi possível concluir a operação.",
            Detail = contexto.Exception.Message
        }) { StatusCode = status };
        contexto.ExceptionHandled = true;
    }
}
