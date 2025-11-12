namespace Postly.Domain.Entities;

public class Like : BaseEntity
{
    // Foreign keys
    public string UserId { get; set; } = string.Empty;
    public Guid PostId { get; set; }

    // Navigation properties
    public ApplicationUser User { get; set; } = null!;
    public Post Post { get; set; } = null!;
}
