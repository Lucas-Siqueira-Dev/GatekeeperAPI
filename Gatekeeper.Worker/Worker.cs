namespace Gatekeeper.Worker;

using Clients;

// Herda de BackgroundService para rodar como um processo contínuo em segundo plano
public class Worker(
    IRedditClient redditClient, 
    IGatekeeperApiClient apiServerClient,
    ILogger<Worker> logger) : BackgroundService
{
    // Método principal exigido pela classe base. Executa o loop infinito.
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Worker iniciado. Iniciando extração de dados...");

        // Mantém o processo rodando até que a aplicação seja desligada (stoppingToken acionado)
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                logger.LogInformation("Buscando novos comentários no Reddit...");
                
                // 1. Extrai a lista de comentários limpos da API externa (fórum csharp)
                var comments = await redditClient.FetchLatestCommentsAsync("csharp", limit: 5);

                foreach (var comment in comments)
                {
                    logger.LogInformation("Enviando comentário para análise: {Author}", comment.Author);
                    
                    // 2. Envia apenas o conteúdo textual para a API interna
                    await apiServerClient.SendCommentAsync(comment.Body);
                }
            }
            catch (Exception ex)
            {
                // Impede que uma queda de rede temporária derrube o microserviço inteiro
                logger.LogError(ex, "Erro durante o ciclo de processamento do Worker.");
            }

            // Aguarda 15 segundos antes de iniciar o próximo ciclo (evita banimento por spam no Reddit)
            await Task.Delay(15000, stoppingToken);
        }
    }
}