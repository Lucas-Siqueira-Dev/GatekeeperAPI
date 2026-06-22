namespace Gatekeeper.Worker.Models;

using System.Text.Json.Serialization;

public record RedditResponse(
    [property: JsonPropertyName("data")] RedditData? Data
);

public record RedditData(
    [property: JsonPropertyName("children")] List<RedditChild>? Children
);

public record RedditChild(
    [property: JsonPropertyName("data")] RedditComment? Comment
);

public record RedditComment(
    [property: JsonPropertyName("author")] string? Author,
    [property: JsonPropertyName("body")] string? Body
);