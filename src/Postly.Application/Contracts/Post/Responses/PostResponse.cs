using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Postly.Application.Contracts.Post.Responses
{
    public class PostResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public int NumberOfLikes { get; set; }
        public int NumberOfComments { get; set; }
        public AuthorResponse Author { get; set; } = null!;

    }

    public class AuthorResponse
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string? ProfilePictureUrl { get; set; }
    }
}