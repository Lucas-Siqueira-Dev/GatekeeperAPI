namespace Gatekeeper.API.Filters;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Application.DTOs;
using Application.Interfaces;

// Herda de IAsyncActionFilter para ter o poder de interceptar a requisição
public class ContentModerationFilter(ITextClassifier textClassifier) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // 1. Procura o DTO nos argumentos que chegaram do cliente
        var requestDto = context.ActionArguments.Values.OfType<SubmitCommentRequest>().FirstOrDefault();

        if (requestDto is not null)
        {
            // 2. Aciona o contrato.
            var result = textClassifier.Analyze(requestDto.Content);

            // 3. Se for ofensivo, para aqui.
            if (result.IsOffensive)
            {
                // Cria uma resposta estruturada de erro
                var problemDetails = new ProblemDetails
                {
                    Title = "Comentário Bloqueado",
                    Detail = result.Reason,
                    Status = StatusCodes.Status400BadRequest
                };

                // Substitui o resultado e NÃO chama o next()
                context.Result = new BadRequestObjectResult(problemDetails);
                return; 
            }
        }

        // 4. Se não for ofensivo (ou se não for o DTO esperado), segue para a aplicação
        await next();
    }
}