namespace Gatekeeper.Worker.Clients;

using System.Net.Http.Json;
using Models;

// Implementa a interface injetando o HttpClient nativo do .NET.
public class RedditClient(HttpClient httpClient) : IRedditClient
{
    public async Task<List<RedditComment>> FetchLatestCommentsAsync(string subreddit, int limit = 10)
    {
        // Define um cabeçalho de identificação obrigatório. 
        httpClient.DefaultRequestHeaders.Add("User-Agent", "Gatekeeper-Worker-App");

        string url = $"https://www.reddit.com/r/{subreddit}/comments.json?limit={limit}";
        
        // Dispara a requisição GET e converte o JSON da resposta diretamente para os records.
        var response = await httpClient.GetFromJsonAsync<RedditResponse>(url);

        // Valida contra possíveis retornos nulos ou indisponibilidade da API.
        if (response?.Data?.Children is null)
        {
            return [];
        }
        
        // Isola o JSON utilizando LINQ, filtra os nulos e retorna apenas os comentários válidos.
        return response.Data.Children
            .Where(c => c.Comment is not null) 
            .Select(c => c.Comment!)           
            .ToList();
    }
}