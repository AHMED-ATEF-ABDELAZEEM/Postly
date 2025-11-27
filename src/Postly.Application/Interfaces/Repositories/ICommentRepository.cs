using Postly.Domain.Entities;

namespace Postly.Application.Interfaces.Repositories;

public interface ICommentRepository : IGenericRepository<Comment>
{
    // Task<Comment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Comment>> GetByPostIdAsync(Guid postId, CancellationToken cancellationToken = default);
    // Task AddAsync(Comment comment, CancellationToken cancellationToken = default);
    // Task UpdateAsync(Comment comment, CancellationToken cancellationToken = default);
    // Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
