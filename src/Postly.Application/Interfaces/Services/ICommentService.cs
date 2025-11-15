using Postly.Application.Common.Result;
using Postly.Application.Contracts.Comment.Requests;

namespace Postly.Application.Interfaces.Services;

public interface ICommentService
{
    Task<Result> AddCommentAsync(string userId, CommentRequest request, CancellationToken cancellationToken = default);
}
