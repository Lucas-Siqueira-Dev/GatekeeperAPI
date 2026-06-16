namespace Gatekeeper.Infrastructure.Repositories;

using Domain.Entities;
using Data;
using System.Threading.Tasks;

public class CommentRepository(AppDbContext context)
{
    // Método assíncrono para salvar no banco. A thread não fica bloqueada esperando o I/O do disco.
    public async Task AddAsync(Comment comment)
    {
        await context.Comments.AddAsync(comment);
        await context.SaveChangesAsync();
    }
}