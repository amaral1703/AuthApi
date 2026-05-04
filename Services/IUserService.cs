using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AuthApi.Dtos.User;

namespace AuthApi.Services
{
    public interface IUserService
    {
        Task<UserResponseDto> CreateUserAsync(CreateUserDto dto, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<UserResponseDto>> GetUsersAsync(CancellationToken cancellationToken = default);
        Task<UserResponseDto> GetUserByIdAsync(int userId, CancellationToken cancellationToken = default);
        Task<UserResponseDto> UpdateUserAsync(int userId, int loggedUserId, UpdateUserDto dto, CancellationToken cancellationToken = default);
        Task<bool> DeleteUserAsync(int userId, CancellationToken cancellationToken = default);
    }
}
