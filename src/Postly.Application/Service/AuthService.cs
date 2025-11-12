using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Postly.Application.Common.Result;
using Postly.Application.Contracts.Auth.Requests;
using Postly.Application.Interfaces.Services;
using Postly.Domain.Entities;
using Postly.Application.Common.Errors;

namespace Postly.Application.Service
{
    public class AuthService : IAuthService
    {

        private readonly UserManager<ApplicationUser> _userManager;


        public AuthService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<Result> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
        {

            var IsEmailExist = await _userManager.Users.AnyAsync(u => u.Email == request.Email, cancellationToken);

            if (IsEmailExist)
            {
                return Result.Failure(UserError.DuplicatedEmail);
            }

            var ApplicationUser = new ApplicationUser
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                UserName = request.Email
            };

            var result = await _userManager.CreateAsync(ApplicationUser, request.Password);

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                return Result.Failure(UserError.RegistrationFailed);
            }

            return Result.Success();
            
        }
    }
}