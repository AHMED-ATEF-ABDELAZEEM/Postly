using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Postly.Application.Common.Result;
using Postly.Application.Contracts.Post.Requests;
using Postly.Application.Contracts.Post.Responses;

namespace Postly.Application.Interfaces.Services
{
    public interface IPostService
    {
        Task<IEnumerable<PostResponse>> GetAllPostsAsync(CancellationToken cancellationToken = default);
        Task<Result<PostDetailsResponse>> GetPostByIdAsync(Guid postId, CancellationToken cancellationToken = default);
        Task<Result> CreatePostAsync(string userId, PostRequest request, CancellationToken cancellationToken = default);
        Task<Result> UpdatePostAsync(Guid postId, PostRequest request, CancellationToken cancellationToken = default);
        Task<Result> PublishPostAsync(Guid postId, CancellationToken cancellationToken = default);
        Task<Result> DeletePostAsync(Guid postId, CancellationToken cancellationToken = default);
    }
}