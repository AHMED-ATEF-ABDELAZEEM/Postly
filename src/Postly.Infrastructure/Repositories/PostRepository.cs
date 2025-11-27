using Microsoft.EntityFrameworkCore;
using Postly.Application.Contracts.Post.Responses;
using Postly.Application.Interfaces.Repositories;
using Postly.Domain.Entities;
using Postly.Infrastructure.Persistence;

namespace Postly.Infrastructure.Repositories;

public class PostRepository : GenericRepository<Post>, IPostRepository
{

    public PostRepository(ApplicationDbContext context) : base(context)
    {

    }

    public async Task<PostDetailsResponse?> GetPostDetailsByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Posts
            .Where(p => p.Id == id && !p.IsDeleted)
            .Select(p => new PostDetailsResponse
            {
                Id = p.Id,
                Title = p.Title,
                Content = p.Content,
                ImageUrl = p.ImageUrl,
                IsPublished = p.IsPublished,
                PublishedAt = p.PublishedAt,
                NumberOfLikes = p.NumberOfLikes,
                NumberOfComments = p.NumberOfComments,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt,
                Author = new AuthorResponse
                {
                    UserId = p.UserId,
                    UserName = p.User.FirstName + " " + p.User.LastName,
                    ProfilePictureUrl = p.User.ProfilePictureUrl
                }
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IEnumerable<PostResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Posts
            .Where(p => !p.IsDeleted && p.IsPublished)
            .Include(p => p.User)
            .OrderByDescending(p => p.PublishedAt ?? p.CreatedAt)
            .Select(p => new PostResponse
            {
                Id = p.Id,
                Title = p.Title,
                Content = p.Content,
                ImageUrl = p.ImageUrl,
                NumberOfLikes = p.NumberOfLikes,
                NumberOfComments = p.NumberOfComments,
                Author = new AuthorResponse
                {
                    UserId = p.UserId,
                    UserName = p.User.FirstName + " " + p.User.LastName,
                    ProfilePictureUrl = p.User.ProfilePictureUrl
                }
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> IsTitleExistsAsync(string title, CancellationToken cancellationToken = default)
    {
        return await _context.Posts
            .AnyAsync(p => p.Title.ToLower() == title.ToLower() && !p.IsDeleted, cancellationToken);
    }

    public async Task<bool> IsTitleExistsForOtherPostAsync(string title, Guid currentPostId, CancellationToken cancellationToken = default)
    {
        return await _context.Posts
            .AnyAsync(p => p.Title.ToLower() == title.ToLower() && p.Id != currentPostId && !p.IsDeleted, cancellationToken);
    }

    public async Task<bool> IsPostExistsAsync(Guid postId, CancellationToken cancellationToken = default)
    {
        return await _context.Posts
            .AnyAsync(p => p.Id == postId && !p.IsDeleted, cancellationToken);
    }

    public async Task IncreaseCommentCountAsync(Guid postId, CancellationToken cancellationToken = default)
    {
        var post = await GetByIdAsync(postId, cancellationToken);
        if (post != null)
        {
            post.NumberOfComments += 1;
        }
    }

    public async Task DecreaseCommentCountAsync(Guid postId, CancellationToken cancellationToken = default)
    {
        var post = await GetByIdAsync(postId, cancellationToken);
        if (post != null)
        {
            post.NumberOfComments -= 1;
        }
    }
}
