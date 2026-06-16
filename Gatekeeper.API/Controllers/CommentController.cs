namespace Gatekeeper.API.Controllers;

using Microsoft.AspNetCore.Mvc;
using Application.DTOs;
using Filters;
using Domain.Entities;
using Infrastructure.Repositories;

[ApiController]
[Route("api/comments")]
public class CommentController(CommentRepository repository) : ControllerBase
{
    [HttpPost]
    [ServiceFilter(typeof(ContentModerationFilter))]
    public async Task<IActionResult> SubmitComment([FromBody] SubmitCommentRequest request)
    {
        // Mapeamento do DTO (Mundo Externo) para a Entidade (Mundo Interno/Negócio)
        var comment = new Comment(request.UserId, request.PostId, request.Content);

        // Persistência de Dados
        await repository.AddAsync(comment);

        // Resposta 201 Created, retornando o ID gerado pelo sistema
        return Created(string.Empty, new 
        { 
            Message = "Comentário moderado e salvo com sucesso.", 
            CommentId = comment.Id 
        });
    }
}