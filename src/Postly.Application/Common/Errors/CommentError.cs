using Postly.Application.Common.Result;

namespace Postly.Application.Common.Errors;

public static class CommentError
{
    public static readonly Error NotFound = new("Comment.NotFound", "Comment not found");
    public static readonly Error Unauthorized = new("Comment.Unauthorized", "You are not authorized to update this comment");
}
