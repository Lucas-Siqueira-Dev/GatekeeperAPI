using Gatekeeper.Worker;
using Gatekeeper.Worker.Clients;

var builder = Host.CreateApplicationBuilder(args);

// Registra os clientes HTTP de forma tipada, injetando o HttpClient nativo automaticamente
builder.Services.AddHttpClient<IRedditClient, RedditClient>();
builder.Services.AddHttpClient<IGatekeeperApiClient, GatekeeperApiClient>();

// Registra a classe Worker como o serviço que vai rodar em segundo plano
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();