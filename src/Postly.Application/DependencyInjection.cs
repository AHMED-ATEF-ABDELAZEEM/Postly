using Microsoft.Extensions.DependencyInjection;
using Postly.Application.Interfaces.Services;
using Postly.Application.Service;

namespace Postly.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Register application services
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPostService, PostService>();
        services.AddScoped<ICommentService, CommentService>();

        // Add other services here as needed
        
        return services;
    }
}
