using Postly.Application.Contracts.Post.Responses;
using Postly.Domain.Entities;

namespace Postly.Application.Interfaces.Repositories;

public interface IPostRepository : IGenericRepository<Post>
{
    // Task<Post?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PostDetailsResponse?> GetPostDetailsByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<PostResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> IsTitleExistsAsync(string title, CancellationToken cancellationToken = default);
    Task<bool> IsTitleExistsForOtherPostAsync(string title, Guid currentPostId, CancellationToken cancellationToken = default);
    Task<bool> IsPostExistsAsync(Guid postId, CancellationToken cancellationToken = default);
    // Task AddAsync(Post post, CancellationToken cancellationToken = default);
    // Task UpdateAsync(Post post, CancellationToken cancellationToken = default);
    // Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task IncreaseCommentCountAsync(Guid postId, CancellationToken cancellationToken = default);
    Task DecreaseCommentCountAsync(Guid postId, CancellationToken cancellationToken = default);
}
