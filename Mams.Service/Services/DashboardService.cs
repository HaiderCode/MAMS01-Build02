// DashboardService.cs
using Mams.Core.Constants;
using Mams.Core.Entities;
using Mams.Data;
using Mams.Service.Interfaces;
using Mams.Core.Dtos;

using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Mams.Service.Services;

/// <summary>
/// Provides business logic for managing dashboard cards with claims-based authorization.
/// </summary>
public class DashboardService(MamsDbContext db) : IDashboardService
{
    public async Task<DashboardDto?> GetDashboardCardByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        DashboardEntity? entity = await db.Dashboards.FindAsync([id], cancellationToken);
        return entity is null ? null : MapToDto(entity);
    }

    public async Task<DashboardDto?> UpdateDashboardCardAsync(ClaimsPrincipal user, DashboardDto updatedCard, CancellationToken cancellationToken = default)
    {
        if (!IsAuthorized(user)) return null;

        DashboardEntity? existing = await db.Dashboards.FindAsync([updatedCard.Id], cancellationToken);
        if (existing is null) return null;

        db.Entry(existing).CurrentValues.SetValues(MapToEntity(updatedCard));
        await db.SaveChangesAsync(cancellationToken);

        return MapToDto(existing);
    }

    public async Task<DashboardDto?> CreateDashboardCardAsync(ClaimsPrincipal user, DashboardDto newCard, CancellationToken cancellationToken = default)
    {
        if (!IsAuthorized(user)) return null;

        DashboardEntity entity = MapToEntity(newCard);
        await db.Dashboards.AddAsync(entity, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        return MapToDto(entity);
    }

    public async Task<List<DashboardDto>> GetDashboardCardsAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default)
    {
        if (user?.Identity is not { IsAuthenticated: true }) return [];
        if (!user.HasClaim("ActiveState", "true") || !user.HasClaim("UserConfirmed", "true")) return [];

        var permissions = user.Claims
            .Where(c => c.Type == ClaimTypesConstants.Permission)
            .Select(c => c.Value)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        List<DashboardEntity> dashCards = await db.Dashboards
            .Where(d => d.Enabled)
            .OrderBy(d => d.Category)
            .ThenBy(d => d.DisplayOrder)
            .ThenBy(d => d.Label)
            .ToListAsync(cancellationToken);

        return dashCards
            .Where(dc => permissions.Contains(dc.OwnerPermission))
            .Select(MapToDto)
            .ToList();
    }

    public async Task<bool> DeleteDashboardCardAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default)
    {
        if (!IsAuthorized(user)) return false;

        DashboardEntity? card = await db.Dashboards.FindAsync([id], cancellationToken);
        if (card is null) return false;

        db.Dashboards.Remove(card);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    // 🔹 Helper: Authorization check
    private static bool IsAuthorized(ClaimsPrincipal user) =>
        user?.Identity is { IsAuthenticated: true }
        && user.HasClaim("ActiveState", "true")
        && user.HasClaim("UserConfirmed", "true")
        && user.HasClaim(ClaimTypesConstants.Permission, PermissionsConstants.Settings.ManageDashboard);

    // 🔹 Mapping helpers
    private static DashboardDto MapToDto(DashboardEntity entity) => new()
    {
        Id = entity.Id,
        Label = entity.Label,
        Category = entity.Category,
        DisplayOrder = entity.DisplayOrder,
        Enabled = entity.Enabled,
        OwnerPermission = entity.OwnerPermission
    };

    private static DashboardEntity MapToEntity(DashboardDto dto) => new()
    {
        Id = dto.Id,
        Label = dto.Label,
        Category = dto.Category,
        DisplayOrder = dto.DisplayOrder,
        Enabled = dto.Enabled,
        OwnerPermission = dto.OwnerPermission
    };
}
