using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Postly.Application.Common.Result;
using Postly.Application.Contracts.Auth.Requests;

namespace Postly.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<Result> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    }
}