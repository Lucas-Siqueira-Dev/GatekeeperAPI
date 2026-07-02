namespace Gatekeeper.Worker.Clients;

public record CleanComment(string Username, string Body);

public interface IDummyJsonClient
{
    Task<List<CleanComment>> FetchLatestCommentsAsync(int limit = 5);
}