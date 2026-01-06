// DepartmentRepresentativeRepository.cs

using Mams.Core.Dtos;
using Mams.Core.Entities;

using Microsoft.EntityFrameworkCore;

using System.Linq.Expressions;

namespace Mams.Data.Repositories
{
    /// <summary>
    /// EF Core repository for Department Representative persistence.
    /// Normalizes scalar properties before persistence (trim; collapse whitespace-only to null for optional fields).
    /// </summary>
    public class DepartmentRepresentativeRepository(MamsDbContext db) : IDepartmentRepresentativeRepository
    {
        public async Task<List<DepartmentRepresentativeReadDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            List<DepartmentRepresentativeEntity> entities = await db.DepartmentRepresentatives
                .AsNoTracking()
                .OrderBy(dr => dr.FullName)
                .ToListAsync(cancellationToken);

            return [.. entities.Select(MapToDto)];
        }

        public async Task<DepartmentRepresentativeReadDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await db.DepartmentRepresentatives
                .AsNoTracking()
                .SingleOrDefaultAsync(d => d.Id == id, cancellationToken);

            return entity is null ? null : MapToDto(entity);
        }

        public async Task<DepartmentRepresentativeReadDto?> UpdateAsync(DepartmentRepresentativeUpdateDto dto, CancellationToken cancellationToken = default)
        {
            var existing = await db.DepartmentRepresentatives.FindAsync([dto.Id], cancellationToken);
            if (existing is null) return null;

            // Normalize only scalar properties; leave navigations intact
            existing.FullName = NormalizeRequired(dto.FullName);
            existing.Position = NormalizeOptional(dto.Position);
            existing.DepartmentRole = NormalizeOptional(dto.DepartmentRole);

            await db.SaveChangesAsync(cancellationToken);
            return MapToDto(existing);
        }

        public async Task<DepartmentRepresentativeReadDto> AddAsync(DepartmentRepresentativeCreateDto dto, CancellationToken cancellationToken = default)
        {
            var entity = MapToEntity(dto);
            await db.DepartmentRepresentatives.AddAsync(entity, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
            return MapToDto(entity);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await db.DepartmentRepresentatives.FindAsync([id], cancellationToken);
            if (entity is null) return false;

            db.DepartmentRepresentatives.Remove(entity);
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }

        private static DepartmentRepresentativeReadDto MapToDto(DepartmentRepresentativeEntity entity) => new()
        {
            FullName = entity.FullName,
            Position = entity.Position,
            DepartmentRole = entity.DepartmentRole
        };
        private static DepartmentRepresentativeEntity MapToEntity(DepartmentRepresentativeBaseDto dto) => new()
        {
            FullName = NormalizeRequired(dto.FullName),
            Position = NormalizeOptional(dto.Position),
            DepartmentRole = NormalizeOptional(dto.DepartmentRole)
        };

        // Normalization helpers
        private static string NormalizeRequired(string? value)
            => (value ?? string.Empty).Trim().ToLowerInvariant();

        private static string? NormalizeOptional(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToLowerInvariant();
    }
}
