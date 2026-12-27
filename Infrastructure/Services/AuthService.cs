using MetroGuide.Application.DTOs.Auth;
using MetroGuide.Application.Exceptions;
using MetroGuide.Application.Interfaces;
using MetroGuide.Domain.Entities;
using MetroGuide.Infrastructure.Data;
using MetroGuide.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MetroGuide.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly MetroGuideDbContext _context;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            MetroGuideDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        public async Task<AuthResponse> RegisterAsync(
            RegisterRequest request)
        {
            var email = request.Email.Trim();

            var existingUser =
                await _userManager.FindByEmailAsync(email);

            if (existingUser != null)
            {
                throw new RegistrationException(
                    new[] { "An account with this email already exists." });
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email
            };

            var result = await _userManager.CreateAsync(
                user, request.Password);

            if (!result.Succeeded)
            {
                throw new RegistrationException(
                    result.Errors.Select(e => e.Description));
            }

            var account = new Account
            {
                FullName = request.FullName.Trim(),
                Email = email,
                IdentityUserId = user.Id
            };

            _context.Accounts.Add(account);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return new AuthResponse
            {
                AccountId = account.Id,
                FullName = account.FullName,
                Email = account.Email
            };
        }

        public async Task<AuthResponse?> LoginAsync(
            LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(
                request.Email.Trim());

            if (user == null)
            {
                return null;
            }

            var account = await _context.Accounts
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    a => a.IdentityUserId == user.Id);

            if (account == null)
            {
                return null;
            }

            var result = await _signInManager.PasswordSignInAsync(
                user,
                request.Password,
                isPersistent: false,
                lockoutOnFailure: true);

            if (!result.Succeeded)
            {
                return null;
            }

            return new AuthResponse
            {
                AccountId = account.Id,
                FullName = account.FullName,
                Email = account.Email
            };
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<AuthResponse?> GetCurrentUserAsync(
            string identityUserId)
        {
            return await _context.Accounts
                .AsNoTracking()
                .Where(a => a.IdentityUserId == identityUserId)
                .Select(a => new AuthResponse
                {
                    AccountId = a.Id,
                    FullName = a.FullName,
                    Email = a.Email
                })
                .FirstOrDefaultAsync();
        }
    }
}