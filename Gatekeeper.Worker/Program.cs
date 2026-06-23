using Gatekeeper.Worker;
using Gatekeeper.Worker.Clients;

var builder = Host.CreateApplicationBuilder(args);

// Registra o novo cliente apontando para a API aberta
builder.Services.AddHttpClient<IDummyJsonClient, DummyJsonClient>();
builder.Services.AddHttpClient<IGatekeeperApiClient, GatekeeperApiClient>();

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();