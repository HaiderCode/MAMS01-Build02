// IDashboardService.cs
using Mams.Core.Dtos;

using System.Security.Claims;

namespace Mams.Service.Interfaces;

/// <summary>
/// Contract for dashboard card management service.
/// </summary>
public interface IDashboardService
{
    public Task<List<DashboardDto>> GetDashboardCardsAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default);
    public Task<DashboardDto?> CreateDashboardCardAsync(ClaimsPrincipal user, DashboardDto newCard, CancellationToken cancellationToken = default);
    public Task<DashboardDto?> UpdateDashboardCardAsync(ClaimsPrincipal user, DashboardDto updatedCard, CancellationToken cancellationToken = default);
    public Task<DashboardDto?> GetDashboardCardByIdAsync(int id, CancellationToken cancellationToken = default);
    public Task<bool> DeleteDashboardCardAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default);
}
