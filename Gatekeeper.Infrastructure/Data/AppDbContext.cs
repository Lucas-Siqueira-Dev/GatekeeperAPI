namespace Gatekeeper.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using Gatekeeper.Domain.Entities;
using System.Reflection;

public class AppDbContext : DbContext
{
    // Construtor que recebe as opções de injeção de dependência (como a string de conexão)
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // A representação em memória da tabela do banco de dados
    public DbSet<Comment> Comments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Varre o projeto atual (Infrastructure) e aplica todas as classes que 
        // implementam IEntityTypeConfiguration (como a CommentConfiguration)
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}