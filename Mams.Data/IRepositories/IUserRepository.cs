// IUserRepository.cs

namespace Mams.Data.IRepositories;

using Mams.Core.Dtos;

/// <summary>
/// Contract for user data access.
/// </summary>
public interface IUserRepository
{
    // Retrieves a user summary (basic profile info) by normalized email.
    Task<UserReadDto?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default);

    // Retrieves full user data (including role and permissions) by normalized email.
    Task<UserAuthorizationDto?> GetFullAuthUserAsync(string normalizedEmail, CancellationToken cancellationToken = default);

    Task<UserReadDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<List<UserReadDto>> GetAllAsync(CancellationToken cancellationToken = default);
}
