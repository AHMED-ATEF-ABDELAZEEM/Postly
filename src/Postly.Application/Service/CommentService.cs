using Postly.Application.Common.Errors;
using Postly.Application.Common.Result;
using Postly.Application.Contracts.Comment.Requests;
using Postly.Application.Interfaces.Repositories;
using Postly.Application.Interfaces.Services;
using Postly.Domain.Entities;

namespace Postly.Application.Service;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _commentRepository;
    private readonly IPostRepository _postRepository;

    public CommentService(ICommentRepository commentRepository, IPostRepository postRepository)
    {
        _commentRepository = commentRepository;
        _postRepository = postRepository;
    }

    public async Task<Result> AddCommentAsync(string userId, CommentRequest request, CancellationToken cancellationToken = default)
    {
        // Check if post exists
        var postExists = await _postRepository.IsPostExistsAsync(request.PostId, cancellationToken);
        if (!postExists)
        {
            return Result.Failure(PostError.NotFound);
        }

        // Create new comment
        var comment = new Comment
        {
            Content = request.Content,
            PostId = request.PostId,
            UserId = userId
        };

        // Add comment to repository
        await _commentRepository.AddAsync(comment, cancellationToken);

        // Increment post comment count
        await _postRepository.IncreaseCommentCountAsync(request.PostId, cancellationToken);

        return Result.Success();
    }

    public async Task<Result> UpdateCommentAsync(Guid commentId, string userId, UpdateCommentRequest request, CancellationToken cancellationToken = default)
    {
        // Get the comment
        var comment = await _commentRepository.GetByIdAsync(commentId, cancellationToken);
        if (comment == null || comment.IsDeleted)
        {
            return Result.Failure(CommentError.NotFound);
        }

        // Check if user is the owner of the comment
        if (comment.UserId != userId)
        {
            return Result.Failure(CommentError.Unauthorized);
        }

        // Update comment content
        comment.Content = request.Content;

        // Update comment in repository
        await _commentRepository.UpdateAsync(comment, cancellationToken);

        return Result.Success();
    }
}
