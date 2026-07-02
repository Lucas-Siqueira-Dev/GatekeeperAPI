namespace Gatekeeper.Worker.Clients;

using System.Net.Http.Json;
using Models;

public class DummyJsonClient(HttpClient httpClient) : IDummyJsonClient
{
    public async Task<List<CleanComment>> FetchLatestCommentsAsync(int limit = 5)
    {
        string url = $"https://dummyjson.com/comments?limit={limit}";
        
        var response = await httpClient.GetFromJsonAsync<DummyJsonResponse>(url);

        if (response?.Comments is null)
        {
            return [];
        }

        // Defesa estrita contra nulos: elimina qualquer item que venha sem corpo ou sem usuário
        return response.Comments
            .Where(c => !string.IsNullOrEmpty(c.Body) && c.User?.Username != null)
            .Select(c => new CleanComment(c.User!.Username!, c.Body!))
            .ToList();
    }
}