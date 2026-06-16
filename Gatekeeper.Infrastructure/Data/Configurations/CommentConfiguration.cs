namespace Gatekeeper.Infrastructure.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Gatekeeper.Domain.Entities;

public class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        // Define o nome da tabela explicitamente
        builder.ToTable("Comments");

        // Configura a chave primária
        builder.HasKey(c => c.Id);

        // Mapeia e restringe a coluna de conteúdo (evita alocação excessiva no banco)
        builder.Property(c => c.Content)
            .IsRequired()
            .HasMaxLength(2000); // Impede que usuários enviem livros inteiros

        // Garante que os IDs não sejam nulos
        builder.Property(c => c.UserId)
            .IsRequired();

        builder.Property(c => c.PostId)
            .IsRequired();

        // Mapeia a data de criação
        builder.Property(c => c.CreatedAt)
            .IsRequired();
            
        // Cria um índice no PostId para acelerar futuras buscas por comentários de um post específico
        builder.HasIndex(c => c.PostId);
    }
}