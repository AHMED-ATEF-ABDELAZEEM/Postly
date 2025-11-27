using Postly.Application.Common.Errors;
using Postly.Application.Common.Result;
using Postly.Application.Contracts.Comment.Requests;
using Postly.Application.Contracts.Comment.Responses;
using Postly.Application.Interfaces;
using Postly.Application.Interfaces.Repositories;
using Postly.Application.Interfaces.Services;
using Postly.Domain.Entities;

namespace Postly.Application.Service;

public class CommentService : ICommentService
{
    
    private readonly IUnitOfWork _unitOfWork;

    public CommentService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> AddCommentAsync(string userId, CommentRequest request, CancellationToken cancellationToken = default)
    {
        // Check if post exists
        var postExists = await _unitOfWork.Posts.IsPostExistsAsync(request.PostId, cancellationToken);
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
        await _unitOfWork.Comments.AddAsync(comment, cancellationToken);

        // Increment post comment count
        await _unitOfWork.Posts.IncreaseCommentCountAsync(request.PostId, cancellationToken);

        await _unitOfWork.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> DeleteCommentAsync(Guid commentId, string userId, CancellationToken cancellationToken = default)
    {
        var comment = await _unitOfWork.Comments.GetByIdAsync(commentId, cancellationToken);
        if (comment is null) return Result.Failure(CommentError.NotFound);
        if (comment.UserId != userId)
        {
            return Result.Failure(CommentError.Unauthorized);
        }
        await _unitOfWork.Comments.DeleteAsync(commentId, cancellationToken);
        await _unitOfWork.Posts.DecreaseCommentCountAsync(comment.PostId, cancellationToken);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result<IEnumerable<CommentResponse>>> GetCommentsByPostIdAsync(Guid postId, CancellationToken cancellationToken = default)
    {
        // Check if post exists
        var postExists = await _unitOfWork.Posts.IsPostExistsAsync(postId, cancellationToken);
        if (!postExists)
        {
            return Result.Failure<IEnumerable<CommentResponse>>(PostError.NotFound);
        }

        var comments = await _unitOfWork.Comments.GetCommentsByPostIdAsync(postId, cancellationToken);
        return Result.Success(comments);
    }

    public async Task<Result> UpdateCommentAsync(Guid commentId, string userId, UpdateCommentRequest request, CancellationToken cancellationToken = default)
    {
        // Get the comment
        var comment = await _unitOfWork.Comments.GetByIdAsync(commentId, cancellationToken);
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
        await _unitOfWork.Comments.UpdateAsync(comment, cancellationToken);

        await _unitOfWork.SaveChangesAsync();

        return Result.Success();
    }
}
