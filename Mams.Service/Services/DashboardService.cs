// DashboardService.cs
using System.Security.Claims;

using Mams.Core.Constants;
using Mams.Core.Dtos;
using Mams.Data.Repositories;
using Mams.Service.Interfaces;

namespace Mams.Service.Services;

/// <summary>
/// Provides business logic for managing dashboard cards with claims-based authorization.
/// Consumes DTOs only — all mapping handled in the repository.
/// </summary>
public class DashboardService(IDashboardRepository repository) : IDashboardService
{
    public async Task<DashboardDto?> GetDashboardCardByIdAsync(int id, CancellationToken cancellationToken = default)
        => await repository.GetByIdAsync(id, cancellationToken);

    public async Task<DashboardDto?> UpdateDashboardCardAsync(ClaimsPrincipal user, DashboardDto updatedCard, CancellationToken cancellationToken = default)
    {
        if (!IsAuthorized(user)) return null;
        return await repository.UpdateAsync(updatedCard, cancellationToken);
    }

    public async Task<DashboardDto?> CreateDashboardCardAsync(ClaimsPrincipal user, DashboardDto newCard, CancellationToken cancellationToken = default)
    {
        if (!IsAuthorized(user)) return null;
        return await repository.AddAsync(newCard, cancellationToken);
    }

    public async Task<List<DashboardDto>> GetDashboardCardsAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default)
    {
        if (user?.Identity is not { IsAuthenticated: true }) return [];
        if (!user.HasClaim("ActiveState", "true") || !user.HasClaim("UserConfirmed", "true")) return [];

        // Load all cards from repository
        List<DashboardDto> all = await repository.GetAllAsync(cancellationToken);

        // Filter by user permissions
        var permissions = user.Claims
            .Where(c => c.Type == ClaimTypesConstants.Permission)
            .Select(c => c.Value)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return [.. all.Where(dc => dc.Enabled && permissions.Contains(dc.OwnerPermission))];
    }

    public async Task<bool> DeleteDashboardCardAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default)
    {
        if (!IsAuthorized(user)) return false;
        return await repository.DeleteAsync(id, cancellationToken);
    }

    // 🔹 Authorization helper
    private static bool IsAuthorized(ClaimsPrincipal user) =>
        user?.Identity is { IsAuthenticated: true }
        && user.HasClaim("ActiveState", "true")
        && user.HasClaim("UserConfirmed", "true")
        && user.HasClaim(ClaimTypesConstants.Permission, PermissionsConstants.Settings.ManageDashboard);
}
