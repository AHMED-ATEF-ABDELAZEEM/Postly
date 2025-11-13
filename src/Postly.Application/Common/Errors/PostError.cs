using Postly.Application.Common.Result;

namespace Postly.Application.Common.Errors;

public class PostError
{
    public static Error DuplicatedTitle => new Error("Post.DuplicatedTitle", "A post with this title already exists. Please use a different title.");
    
    public static Error NotFound => new Error("Post.NotFound", "Post not found.");
    
    public static Error CreationFailed => new Error("Post.CreationFailed", "Failed to create post. Please try again.");
}
