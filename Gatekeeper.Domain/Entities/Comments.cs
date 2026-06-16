namespace Gatekeeper.Domain.Entities;

public class Comment
{
    public Guid Id { get; private set; }
    
    public Guid UserId { get; private set; }
    
    public Guid PostId { get; private set; }
    
    public string Content { get; private set; }
    
    // Data segura contra fusos horários.
    public DateTimeOffset CreatedAt { get; private set; }

    // Construtor vazio protegido. Exigido estritamente pelo Entity Framework Core 
    // para conseguir montar o objeto ao ler os dados do PostgreSQL via reflexão.
    protected Comment()
    {
        Content = null!;
    }

    // Construtor público oficial da regra de negócio.
    public Comment(Guid userId, Guid postId, string content)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        PostId = postId;
        Content = content;
        CreatedAt = DateTimeOffset.UtcNow;
    }
}