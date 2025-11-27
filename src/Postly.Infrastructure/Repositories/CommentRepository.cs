using Microsoft.EntityFrameworkCore;
using Postly.Application.Contracts.Comment.Responses;
using Postly.Application.Interfaces.Repositories;
using Postly.Domain.Entities;
using Postly.Infrastructure.Persistence;

namespace Postly.Infrastructure.Repositories;

public class CommentRepository : GenericRepository<Comment>, ICommentRepository
{

    public CommentRepository(ApplicationDbContext context) : base(context)
    {
    }


    public async Task<IEnumerable<CommentResponse>> GetCommentsByPostIdAsync(Guid postId, CancellationToken cancellationToken = default)
    {
        return await _context.Comments
            .Where(c => c.PostId == postId && !c.IsDeleted)
            .Include(c => c.User)
            .OrderBy(c => c.CreatedAt)
            .Select(c => new CommentResponse
            {
                Id = c.Id,
                Content = c.Content,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt,
                NumberOfReplies = c.NumberOfReplies,
                Author = new CommentAuthorResponse
                {
                    UserId = c.UserId,
                    UserName = c.User.UserName ?? string.Empty,
                    ProfilePictureUrl = c.User.ProfilePictureUrl
                }
            })
            .ToListAsync(cancellationToken);
    }

}
