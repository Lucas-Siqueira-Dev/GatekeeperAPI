namespace Gatekeeper.Worker;

using Gatekeeper.Worker.Clients;

public class Worker(
    IDummyJsonClient dummyJsonClient, 
    IGatekeeperApiClient apiServerClient,
    ILogger<Worker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Worker iniciado. Iniciando extração de dados...");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                logger.LogInformation("Buscando novos comentários no DummyJSON...");
                
                // Consome a nova API aberta
                var comments = await dummyJsonClient.FetchLatestCommentsAsync(limit: 5);

                foreach (var comment in comments)
                {
                    logger.LogInformation("Enviando comentário para análise: {Author}", comment.Username);
                    
                    // Envia o texto perfeitamente não-nulo para a  API interna
                    await apiServerClient.SendCommentAsync(comment.Body);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro durante o ciclo de processamento do Worker.");
            }

            // Aguarda 15 segundos antes do próximo ciclo
            await Task.Delay(15000, stoppingToken);
        }
    }
}