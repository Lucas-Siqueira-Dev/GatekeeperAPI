namespace Gatekeeper.API.Controllers;

using Microsoft.AspNetCore.Mvc;
using Application.DTOs;
using Filters;

// Define a classe como um controlador de API, ativando validações automáticas do ASP.NET.
[ApiController]
// Define a rota base HTTP para acessar este controlador.
[Route("api/comments")]
public class CommentController : ControllerBase
{
    // Define o verbo HTTP esperado para esta ação.
    [HttpPost]
    // Aplica o filtro de moderação, interceptando a requisição antes de executar o método.
    [ServiceFilter(typeof(ContentModerationFilter))]
    public IActionResult SubmitComment([FromBody] SubmitCommentRequest request)
    {
        // Ponto de entrada alcançado apenas se o filtro validar o texto com sucesso.
        // Retorna o status 200 OK confirmando a aprovação do conteúdo.
        return Ok(new 
        { 
            Message = "Comentário aprovado e pronto para persistência.", 
            Data = request 
        });
    }
}