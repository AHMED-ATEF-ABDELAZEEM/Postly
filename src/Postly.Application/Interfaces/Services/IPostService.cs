using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Postly.Application.Contracts.Post.Responses;

namespace Postly.Application.Interfaces.Services
{
    public interface IPostService
    {
        public Task<IEnumerable<PostResponse>> GetAllPostsAsync(CancellationToken cancellationToken = default);
    }
}