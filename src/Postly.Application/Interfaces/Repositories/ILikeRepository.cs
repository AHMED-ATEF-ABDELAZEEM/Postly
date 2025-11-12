using Postly.Domain.Entities;

namespace Postly.Application.Interfaces.Repositories;

public interface ILikeRepository
{
    Task<Like?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Like>> GetByPostIdAsync(Guid postId, CancellationToken cancellationToken = default);
    Task<Like> AddAsync(Like like, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
