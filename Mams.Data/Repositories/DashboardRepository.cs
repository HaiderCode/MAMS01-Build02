// DashboardRepository.cs

using Mams.Core.Dtos;
using Mams.Core.Entities;

using Microsoft.EntityFrameworkCore;

namespace Mams.Data.Repositories
{
    /// <summary>
    /// EF Core repository for dashboard persistence.
    /// Handles mapping between Entity and DTO.
    /// Normalizes scalar properties before persistence (trim + lowercase for governed fields).
    /// </summary>
    public class DashboardRepository(MamsDbContext db) : IDashboardRepository
    {
        public async Task<DashboardReadDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            DashboardEntity? entity = await db.Dashboards
                 .AsNoTracking()
                 .SingleOrDefaultAsync(d => d.Id == id, cancellationToken);

            return entity is null ? null : MapToDto(entity);
        }

        public async Task<List<DashboardReadDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            List<DashboardEntity> entities = await db.Dashboards
                .AsNoTracking()
                .OrderBy(d => d.Category)
                .ThenBy(d => d.DisplayOrder)
                .ThenBy(d => d.Label)
                .ToListAsync(cancellationToken);

            return [.. entities.Select(MapToDto)];
        }

        public async Task<DashboardReadDto> AddAsync(DashboardCreateDto dto, CancellationToken cancellationToken = default)
        {
            DashboardEntity entity = MapToEntity(dto);
            await db.Dashboards.AddAsync(entity, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
            return MapToDto(entity);
        }

        public async Task<DashboardReadDto?> UpdateAsync(DashboardUpdateDto dto, CancellationToken cancellationToken = default)
        {
            DashboardEntity? existing = await db.Dashboards.FindAsync([dto.Id], cancellationToken);
            if (existing is null) return null;

            // Normalize only scalar properties; leave navigations intact
            existing.Category = NormalizeRequiredLower(dto.Category);
            existing.Label = NormalizeRequiredLower(dto.Label);
            existing.Action = NormalizeRequiredLower(dto.Action);
            existing.Enabled = dto.Enabled;
            existing.Icon = NormalizeRequiredLower(dto.Icon);           // Bootstrap icon classes are lowercase
            existing.Route = NormalizeRequiredLower(dto.Route);         // keep route lowercase for consistency
            existing.OwnerPermission = NormalizeRequiredLower(dto.OwnerPermission);
            existing.DisplayOrder = dto.DisplayOrder;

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
            Category = NormalizeRequiredLower(dto.Category),
            Label = NormalizeRequiredLower(dto.Label),
            Action = NormalizeRequiredLower(dto.Action),
            Enabled = dto.Enabled,
            Icon = NormalizeRequiredLower(dto.Icon),
            Route = NormalizeRequiredLower(dto.Route),
            OwnerPermission = NormalizeRequiredLower(dto.OwnerPermission),
            DisplayOrder = dto.DisplayOrder
        };

        // Normalization helpers
        private static string NormalizeRequiredLower(string? value)
            => (value ?? string.Empty).Trim().ToLowerInvariant();
    }
}
