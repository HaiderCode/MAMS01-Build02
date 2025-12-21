// IDashboardService.cs

using Mams.Core.Dtos;

using System.Security.Claims;

namespace Mams.Service.Interfaces;

/// <summary>
/// Contract for dashboard business logic.
/// </summary>
public interface IDashboardService
{
    Task<List<DashboardReadDto>> GetDashboardCardsAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default);
    Task<DashboardReadDto?> GetDashboardCardByIdAsync(int id, CancellationToken cancellationToken = default);

    // If user not Authorized to create or update it will return null
    Task<DashboardReadDto?> CreateDashboardCardAsync(ClaimsPrincipal user, DashboardCreateDto newCard, CancellationToken cancellationToken = default);
    Task<DashboardReadDto?> UpdateDashboardCardAsync(ClaimsPrincipal user, DashboardUpdateDto updatedCard, CancellationToken cancellationToken = default);
    Task<bool> DeleteDashboardCardAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default);
}
