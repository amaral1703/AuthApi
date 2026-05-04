using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AuthApi.Data;
using AuthApi.Dtos.User;
using AuthApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AuthApi.Services
{
    public sealed class UserService : IUserService
    {
        private readonly AppDbContext _dbContext;
        private readonly PasswordHasher _passwordHasher;
        private readonly ILogger<UserService> _logger;

        public UserService(AppDbContext dbContext, PasswordHasher passwordHasher, ILogger<UserService> logger)
        {
            _dbContext = dbContext;
            _passwordHasher = passwordHasher;
            _logger = logger;
        }

        public async Task<UserResponseDto> CreateUserAsync(CreateUserDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var email = dto.Email?.Trim();
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required", nameof(dto));

            var emailInUse = await _dbContext.Users.AnyAsync(u => u.Email == email, cancellationToken);
            if (emailInUse)
                throw new ArgumentException("Email already in use");

            var user = new User
            {
                Name = dto.Name?.Trim(),
                Email = email,
                Password = _passwordHasher.HashPassword(dto.Password)
            };

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("User created: userId {UserId}", user.Id);

            return MapToResponse(user);
        }

        public async Task<IReadOnlyList<UserResponseDto>> GetUsersAsync(CancellationToken cancellationToken = default)
        {
            var users = await _dbContext.Users
                .AsNoTracking()
                .Select(u => new UserResponseDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email
                })
                .ToListAsync(cancellationToken);

            return users;
        }

        public async Task<UserResponseDto> GetUserByIdAsync(int userId, CancellationToken cancellationToken = default)
        {
            var user = await _dbContext.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

            if (user == null)
                return null;

            return MapToResponse(user);
        }

        public async Task<UserResponseDto> UpdateUserAsync(int userId, int loggedUserId, UpdateUserDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (loggedUserId != userId)
                throw new UnauthorizedAccessException();

            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
            if (user == null)
                return null;

            if (!string.IsNullOrWhiteSpace(dto.Name))
                user.Name = dto.Name.Trim();

            if (!string.IsNullOrWhiteSpace(dto.Email))
            {
                var email = dto.Email.Trim();
                var emailInUse = await _dbContext.Users.AnyAsync(u => u.Email == email && u.Id != user.Id, cancellationToken);
                if (emailInUse)
                    throw new ArgumentException("Email already in use");

                user.Email = email;
            }

            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                if (string.IsNullOrWhiteSpace(dto.CurrentPassword) || !_passwordHasher.VerifyPassword(dto.CurrentPassword, user.Password))
                    throw new InvalidCurrentPasswordException("invalid current password");

                user.Password = _passwordHasher.HashPassword(dto.Password);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("User updated: userId {UserId}", user.Id);

            return MapToResponse(user);
        }

        public async Task<bool> DeleteUserAsync(int userId, CancellationToken cancellationToken = default)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
            if (user == null)
                return false;

            _dbContext.Users.Remove(user);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("User deleted: userId {UserId}", user.Id);

            return true;
        }

        private static UserResponseDto MapToResponse(User user)
        {
            return new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            };
        }
    }
}
