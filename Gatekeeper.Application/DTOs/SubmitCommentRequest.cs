namespace Gatekeeper.Application.DTOs;

public record SubmitCommentRequest
(
    Guid UserId,
    Guid PostId,
    string Content
);
//Contrato que serve de modelo do que vem da aplicação(frontend) e será analisado pela API.