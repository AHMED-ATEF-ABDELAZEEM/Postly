namespace Postly.Application.Contracts.Comment.Requests;

public class CommentRequest
{
    public string Content { get; set; } = string.Empty;
    public Guid PostId { get; set; }
}
