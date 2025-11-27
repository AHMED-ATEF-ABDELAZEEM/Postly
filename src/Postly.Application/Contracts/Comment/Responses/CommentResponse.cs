namespace Postly.Application.Contracts.Comment.Responses;

public class CommentResponse
{
    public Guid Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int NumberOfReplies { get; set; }
    public bool HasReplies { get; set; }
    public CommentAuthorResponse Author { get; set; } = null!;
}

public class CommentAuthorResponse
{
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string? ProfilePictureUrl { get; set; }
}
