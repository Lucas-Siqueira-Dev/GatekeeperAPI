namespace Gatekeeper.Worker.Clients;

using Models;

using System.Net.Http.Json;

public class GatekeeperApiClient(HttpClient httpClient) : IGatekeeperApiClient
{
    public async Task SendCommentAsync(string commentContent)
    {
        // Cria identificadores novos simulando um usuário e uma postagem reais.
        var requestPayload = new SubmitCommentRequest(
            UserId: Guid.NewGuid(),
            PostId: Guid.NewGuid(),
            Content: commentContent
        );

        // Define a URL da API local
        string apiUrl = "http://localhost:5255/api/comments";

        // O Disparo: Envia o POST com o DTO serializado em JSON.
        var response = await httpClient.PostAsJsonAsync(apiUrl, requestPayload);

        // Verifica se a API retornou um código de sucesso (2xx).
        if (!response.IsSuccessStatusCode)
        {
            
        }
    }
}