using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Postly.Application.Common.Errors;
using Postly.Application.Common.Result;
using Postly.Application.Contracts.Post.Requests;
using Postly.Application.Contracts.Post.Responses;
using Postly.Application.Interfaces.Repositories;
using Postly.Application.Interfaces.Services;
using Postly.Domain.Entities;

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

        public async Task<Result> CreatePostAsync(string userId, PostRequest request, CancellationToken cancellationToken = default)
        {
            // Check if title already exists
            var titleExists = await _postRepository.IsTitleExistsAsync(request.Title, cancellationToken);
            if (titleExists)
            {
                return Result.Failure(PostError.DuplicatedTitle);
            }

            // Create new post entity - default values set by property initializers
            var post = new Post
            {
                Title = request.Title,
                Content = request.Content,
                ImageUrl = request.ImageUrl,
                UserId = userId
            };

            // Add post to repository
            await _postRepository.AddAsync(post, cancellationToken);

            return Result.Success();
        }
    }
}