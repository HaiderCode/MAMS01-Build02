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
    public async Task<DashboardReadDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await db.Dashboards
             .AsNoTracking()
             .SingleOrDefaultAsync(d => d.Id == id, cancellationToken);

        return entity is null ? null : MapToDto(entity);
    }

    public async Task<List<DashboardReadDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await db.Dashboards
            .AsNoTracking()
            .OrderBy(d => d.Category)
            .ThenBy(d => d.DisplayOrder)
            .ThenBy(d => d.Label)
            .ToListAsync(cancellationToken);

        return [.. entities.Select(MapToDto)];
    }

    public async Task<DashboardReadDto> AddAsync(DashboardCreateDto dto, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(dto);
        await db.Dashboards.AddAsync(entity, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        return MapToDto(entity);
    }

    public async Task<DashboardReadDto?> UpdateAsync(DashboardUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await db.Dashboards.FindAsync([dto.Id], cancellationToken);
        if (existing is null) return null;

        // Normalize then overwrite current values
        var normalized = MapToEntity(dto);
        db.Entry(existing).CurrentValues.SetValues(normalized);
        await db.SaveChangesAsync(cancellationToken);
        return MapToDto(existing);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await db.Dashboards.FindAsync([id], cancellationToken);
        if (entity is null) return false;

        db.Dashboards.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    // Mapping helpers
    private static DashboardReadDto MapToDto(DashboardEntity entity) => new()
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

    private static DashboardEntity MapToEntity(DashboardBaseDto dto) => new()
    {
        Category = dto.Category?.Trim() ?? string.Empty,
        Label = dto.Label?.Trim() ?? string.Empty,
        Action = dto.Action?.Trim() ?? string.Empty,
        Enabled = dto.Enabled,
        Icon = dto.Icon?.Trim() ?? string.Empty,
        Route = dto.Route?.Trim() ?? string.Empty,
        OwnerPermission = dto.OwnerPermission?.Trim() ?? string.Empty,
        DisplayOrder = dto.DisplayOrder
    };
}
