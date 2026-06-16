using Gatekeeper.API.Filters;
using Gatekeeper.Application.Interfaces;
using Gatekeeper.Infrastructure.Data;
using Gatekeeper.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Registra a "IA" fake para satisfazer a interface
builder.Services.AddScoped<ITextClassifier, MockTextClassifier>();

// 2. Registra o Filtro para que o ASP.NET consiga injetar o ITextClassifier dentro dele
builder.Services.AddScoped<ContentModerationFilter>();

builder.Services.AddScoped<Gatekeeper.Infrastructure.Repositories.CommentRepository>();

// Configura o DbContext utilizando o provedor do PostgreSQL e a conversão para snake_case
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
        .UseSnakeCaseNamingConvention();
});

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