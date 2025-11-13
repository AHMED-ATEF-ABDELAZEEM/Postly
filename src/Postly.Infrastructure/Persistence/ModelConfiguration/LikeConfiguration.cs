using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Postly.Domain.Entities;

namespace Postly.Infrastructure.Persistence.ModelConfiguration;

public class LikeConfiguration : IEntityTypeConfiguration<Like>
{
    public void Configure(EntityTypeBuilder<Like> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.UserId)
            .IsRequired();

        builder.Property(e => e.PostId)
            .IsRequired();

        // Relationship with ApplicationUser
        builder.HasOne(e => e.User)
            .WithMany(u => u.Likes)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relationship with Post
        builder.HasOne(e => e.Post)
            .WithMany(p => p.Likes)
            .HasForeignKey(e => e.PostId)
            .OnDelete(DeleteBehavior.Cascade);

        // Unique constraint: one like per user per post
        builder.HasIndex(e => new { e.UserId, e.PostId })
            .IsUnique();
    }
}
