namespace Postly.Domain.Entities;

public class Comment : BaseEntity
{
    public string Content { get; set; } = string.Empty;
    public int NumberOfReplies { get; set; } = 0;

    // Foreign keys
    public string UserId { get; set; } = string.Empty;
    public Guid PostId { get; set; }

    // Navigation properties
    public ApplicationUser User { get; set; } = null!;
    public Post Post { get; set; } = null!;
    public ICollection<ReplyComment> Replies { get; set; } = new List<ReplyComment>();
}
