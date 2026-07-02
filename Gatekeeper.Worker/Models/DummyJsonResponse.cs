namespace Gatekeeper.Worker.Models;

using System.Text.Json.Serialization;

public record DummyJsonResponse(
    [property: JsonPropertyName("comments")] List<DummyComment>? Comments
);

public record DummyComment(
    [property: JsonPropertyName("body")] string? Body,
    [property: JsonPropertyName("user")] DummyUser? User
);

public record DummyUser(
    [property: JsonPropertyName("username")] string? Username
);