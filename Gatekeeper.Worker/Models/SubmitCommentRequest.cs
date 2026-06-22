namespace Gatekeeper.Worker.Models;

// O DTO de Envio
public record SubmitCommentRequest(Guid UserId, Guid PostId, string Content);