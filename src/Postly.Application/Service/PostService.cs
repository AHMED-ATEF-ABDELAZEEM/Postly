using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Postly.Application.Contracts.Post.Responses;
using Postly.Application.Interfaces.Repositories;
using Postly.Application.Interfaces.Services;

namespace Postly.Application.Service
{
    public class PostService : IPostService
    {
        private readonly IPostRepository _postRepository;

        public PostService(IPostRepository postRepository)
        {
            _postRepository = postRepository;
        }
        public async Task<IEnumerable<PostResponse>> GetAllPostsAsync(CancellationToken cancellationToken = default)
        {
            return await _postRepository.GetAllAsync(cancellationToken);
        }
    }
}