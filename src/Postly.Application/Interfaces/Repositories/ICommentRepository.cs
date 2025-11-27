using Postly.Application.Contracts.Comment.Responses;
using Postly.Domain.Entities;

namespace Postly.Application.Interfaces.Repositories;

public interface ICommentRepository : IGenericRepository<Comment>
{
    Task<IEnumerable<CommentResponse>> GetCommentsByPostIdAsync(Guid postId, CancellationToken cancellationToken = default);
}
