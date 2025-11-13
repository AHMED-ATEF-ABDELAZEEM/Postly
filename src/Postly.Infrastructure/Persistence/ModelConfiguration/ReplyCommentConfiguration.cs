using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Postly.Domain.Entities;

namespace Postly.Infrastructure.Persistence.ModelConfiguration;

public class ReplyCommentConfiguration : IEntityTypeConfiguration<ReplyComment>
{
    public void Configure(EntityTypeBuilder<ReplyComment> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Content)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(e => e.UserId)
            .IsRequired();

        builder.Property(e => e.CommentId)
            .IsRequired();

        // Relationship with ApplicationUser
        builder.HasOne(e => e.User)
            .WithMany(u => u.ReplyComments)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relationship with Comment
        builder.HasOne(e => e.Comment)
            .WithMany(c => c.Replies)
            .HasForeignKey(e => e.CommentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
