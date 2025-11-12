namespace Postly.Domain.Entities;

public class ReplyComment : BaseEntity
{
    public string Content { get; set; } = string.Empty;

    // Foreign keys
    public string UserId { get; set; } = string.Empty;
    public Guid CommentId { get; set; }

    // Navigation properties
    public ApplicationUser User { get; set; } = null!;
    public Comment Comment { get; set; } = null!;
}
