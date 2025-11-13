using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Postly.Domain.Entities;

namespace Postly.Infrastructure.Persistence.ModelConfiguration;

public class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Content)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(e => e.UserId)
            .IsRequired();

        builder.Property(e => e.PostId)
            .IsRequired();

        // Relationship with ApplicationUser
        builder.HasOne(e => e.User)
            .WithMany(u => u.Comments)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relationship with Post
        builder.HasOne(e => e.Post)
            .WithMany(p => p.Comments)
            .HasForeignKey(e => e.PostId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
