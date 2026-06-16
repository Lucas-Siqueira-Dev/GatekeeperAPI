using Gatekeeper.API.Filters;
using Gatekeeper.Application.Interfaces;
using Gatekeeper.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Registra a "IA" fake para satisfazer a interface
builder.Services.AddScoped<ITextClassifier, MockTextClassifier>();

// 2. Registra o Filtro para que o ASP.NET consiga injetar o ITextClassifier dentro dele
builder.Services.AddScoped<ContentModerationFilter>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // Documentação automática da API

var app = builder.Build();

// Configura o pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();