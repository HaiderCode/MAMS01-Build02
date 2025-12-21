// DashboardService.cs

using Mams.Core.Constants;
using Mams.Core.Dtos;
using Mams.Data.Repositories;
using Mams.Service.Interfaces;

using System.Security.Claims;

namespace Mams.Service.Services;

/// <summary>
/// Provides business logic for managing dashboard cards with claims-based authorization.
/// Consumes DTOs only — all mapping handled in the repository.
/// </summary>
public class DashboardService(IDashboardRepository repository) : IDashboardService
{
    public async Task<List<DashboardReadDto>> GetDashboardCardsAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default)
    {
        if (!IsAuthorized(user)) return [];

        // Load all cards from repository
        List<DashboardReadDto> all = await repository.GetAllAsync(cancellationToken);

        // Filter by user permissions
        var permissions = user.Claims
            .Where(c => c.Type == ClaimTypesConstants.Permission)
            .Select(c => c.Value)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return [.. all.Where(dc => dc.Enabled && permissions.Contains(dc.OwnerPermission))];
    }

    public async Task<DashboardReadDto?> GetDashboardCardByIdAsync(int id, CancellationToken cancellationToken = default)
        => await repository.GetByIdAsync(id, cancellationToken);

    public async Task<DashboardReadDto?> CreateDashboardCardAsync(ClaimsPrincipal user, DashboardCreateDto newCard, CancellationToken cancellationToken = default)
    {
        // If user not authorized to create dashboard card it will return null to be check in UI as not Authorized user
        if (!IsAuthorizedToManage(user)) return null;

        return await repository.AddAsync(newCard, cancellationToken);
    }

    // It will return null if user not authorized or update failed due to the entity not found in DB
    public async Task<DashboardReadDto?> UpdateDashboardCardAsync(ClaimsPrincipal user, DashboardUpdateDto updatedCard, CancellationToken cancellationToken = default)
    {
        // If user not authorized to update dashboard card it will return null to be check in UI as not Authorized user
        if (!IsAuthorizedToManage(user)) return null; 
        
        return await repository.UpdateAsync(updatedCard, cancellationToken);
    }


    public async Task<bool> DeleteDashboardCardAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default)
    {
        if (!IsAuthorizedToManage(user)) return false;

        return await repository.DeleteAsync(id, cancellationToken);
    }

    // Authorization helper
    private static bool IsAuthorized(ClaimsPrincipal user) =>
    user?.Identity is { IsAuthenticated: true }
    && user.HasClaim("ActiveState", "true")
    && user.HasClaim("UserConfirmed", "true");

    private static bool IsAuthorizedToManage(ClaimsPrincipal user) =>
        IsAuthorized(user)
        && user.HasClaim(ClaimTypesConstants.Permission, PermissionsConstants.Settings.ManageDashboard);
}
