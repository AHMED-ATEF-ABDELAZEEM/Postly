using Postly.Domain.Entities;

namespace Postly.Application.Interfaces.Repositories;

public interface IReplyCommentRepository
{
    Task<ReplyComment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<ReplyComment>> GetByCommentIdAsync(Guid commentId, CancellationToken cancellationToken = default);
    Task<ReplyComment> AddAsync(ReplyComment reply, CancellationToken cancellationToken = default);
    Task UpdateAsync(ReplyComment reply, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
