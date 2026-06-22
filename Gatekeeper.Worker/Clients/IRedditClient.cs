namespace Gatekeeper.Worker.Clients;

using Models;

public interface IRedditClient
{
    // Define a ação de busca, permitindo escolher o fórum (subreddit) e a quantidade de itens.
    Task<List<RedditComment>> FetchLatestCommentsAsync(string subreddit, int limit = 10);
}