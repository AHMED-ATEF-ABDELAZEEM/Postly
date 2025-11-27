using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Postly.Application.Interfaces;
using Postly.Application.Interfaces.Repositories;
using Postly.Infrastructure.Persistence;
using Postly.Infrastructure.Repositories;

namespace Postly.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {

    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Posts = new PostRepository(context);
        Comments = new CommentRepository(context);
    }
        public IPostRepository Posts { get; }

        public ICommentRepository Comments  { get; }

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}