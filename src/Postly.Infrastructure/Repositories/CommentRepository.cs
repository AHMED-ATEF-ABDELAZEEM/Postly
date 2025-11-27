using Microsoft.EntityFrameworkCore;
using Postly.Application.Interfaces.Repositories;
using Postly.Domain.Entities;
using Postly.Infrastructure.Persistence;

namespace Postly.Infrastructure.Repositories;

public class CommentRepository : GenericRepository<Comment>, ICommentRepository
{

    public CommentRepository(ApplicationDbContext context) : base(context)
    {
    }


    public Task<IEnumerable<Comment>> GetByPostIdAsync(Guid postId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }


}
