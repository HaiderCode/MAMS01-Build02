// IUserRepository.cs
using Mams.Core.Dtos;

namespace Mams.Data.Repositories;

/// <summary>
/// Contract for user data access.
/// </summary>
public interface IUserRepository
{
    /// <summary>
    /// Retrieves a user summary by normalized email.
    /// </summary>
    Task<UserSummaryDto?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves full user data (including role and permissions) by normalized email.
    /// </summary>
    Task<UserDataDto?> GetFullUserAsync(string normalizedEmail, CancellationToken cancellationToken = default);
}
