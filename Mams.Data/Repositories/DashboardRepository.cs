// DashboardRepository.cs
using Mams.Core.Dtos;
using Mams.Core.Entities;

using Microsoft.EntityFrameworkCore;

namespace Mams.Data.Repositories;

/// <summary>
/// EF Core repository for dashboard persistence.
/// Handles mapping between Entity and DTO.
/// </summary>
public class DashboardRepository(MamsDbContext db) : IDashboardRepository
{
    public async Task<DashboardDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        DashboardEntity? entity = await db.Dashboards.FindAsync([id], cancellationToken);
        return entity is null ? null : MapToDto(entity);
    }

    public async Task<List<DashboardDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        List<DashboardEntity> entities = await db.Dashboards
            .OrderBy(d => d.Category)
            .ThenBy(d => d.DisplayOrder)
            .ThenBy(d => d.Label)
            .ToListAsync(cancellationToken);

        return [.. entities.Select(MapToDto)];
    }

    public async Task<DashboardDto> AddAsync(DashboardDto dto, CancellationToken cancellationToken = default)
    {
        DashboardEntity entity = MapToEntity(dto);
        await db.Dashboards.AddAsync(entity, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        return MapToDto(entity);
    }

    public async Task<DashboardDto?> UpdateAsync(DashboardDto dto, CancellationToken cancellationToken = default)
    {
        DashboardEntity? existing = await db.Dashboards.FindAsync([dto.Id], cancellationToken);
        if (existing is null) return null;

        db.Entry(existing).CurrentValues.SetValues(MapToEntity(dto));
        await db.SaveChangesAsync(cancellationToken);

        return MapToDto(existing);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        DashboardEntity? entity = await db.Dashboards.FindAsync([id], cancellationToken);
        if (entity is null) return false;

        db.Dashboards.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    // Mapping helpers
    private static DashboardDto MapToDto(DashboardEntity entity) => new()
    {
        Id = entity.Id,
        Category = entity.Category,
        Label = entity.Label,
        Action = entity.Action,
        Enabled = entity.Enabled,
        Icon = entity.Icon,
        Route = entity.Route,
        OwnerPermission = entity.OwnerPermission,
        DisplayOrder = entity.DisplayOrder
    };

    private static DashboardEntity MapToEntity(DashboardDto dto) => new()
    {
        Id = dto.Id,
        Category = dto.Category,
        Label = dto.Label,
        Action = dto.Action,
        Enabled = dto.Enabled,
        Icon = dto.Icon,
        Route = dto.Route,
        OwnerPermission = dto.OwnerPermission,
        DisplayOrder = dto.DisplayOrder
    };
}
