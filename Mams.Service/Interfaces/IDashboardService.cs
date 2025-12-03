// IDashboardService.cs
using Mams.Core.Dtos;

using System.Security.Claims;

namespace Mams.Service.Interfaces;

/// <summary>
/// Contract for dashboard business logic.
/// </summary>
public interface IDashboardService
{
    Task<List<DashboardDto>> GetDashboardCardsAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default);
    Task<DashboardDto?> GetDashboardCardByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<DashboardDto?> CreateDashboardCardAsync(ClaimsPrincipal user, DashboardDto newCard, CancellationToken cancellationToken = default);
    Task<DashboardDto?> UpdateDashboardCardAsync(ClaimsPrincipal user, DashboardDto updatedCard, CancellationToken cancellationToken = default);
    Task<bool> DeleteDashboardCardAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default);
}
