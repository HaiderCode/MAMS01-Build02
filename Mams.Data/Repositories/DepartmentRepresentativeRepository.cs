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
        public async Task<DepartmentRepresentativeReadDto> AddAsync(DepartmentRepresentativeCreateDto dto, CancellationToken cancellationToken = default)
        {
            DepartmentRepresentativeEntity entity = MapToEntity(dto);
            await db.DepartmentRepresentatives.AddAsync(entity, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);

            return await db.DepartmentRepresentatives
                .AsNoTracking()
                .Where(dr => dr.Id == entity.Id)
                .Select(ProjectToReadDto)
                .SingleAsync(cancellationToken);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            DepartmentRepresentativeEntity? entity = await db.DepartmentRepresentatives.FindAsync([id], cancellationToken);
            if (entity is null) return false;

            db.DepartmentRepresentatives.Remove(entity);
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<List<DepartmentRepresentativeReadDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await db.DepartmentRepresentatives
                .AsNoTracking()
                .OrderBy(dr => dr.FullName)
                .ThenBy(dr => dr.DepartmentEntities.Min(de => de.Name) ?? string.Empty)
                .Select(ProjectToReadDto)
                .ToListAsync(cancellationToken);
        }

        public async Task<DepartmentRepresentativeReadDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await db.DepartmentRepresentatives
                .AsNoTracking()
                .Where(dr => dr.Id == id)
                .Select(ProjectToReadDto)
                .SingleOrDefaultAsync(cancellationToken);
        }

        public async Task<DepartmentRepresentativeReadDto?> UpdateAsync(DepartmentRepresentativeUpdateDto dto, CancellationToken cancellationToken = default)
        {
            DepartmentRepresentativeEntity? existing = await db.DepartmentRepresentatives.FindAsync([dto.Id], cancellationToken);
            if (existing is null) return null;

            // Normalize only scalar properties; leave navigations intact
            existing.FullName = NormalizeRequired(dto.FullName);
            existing.Position = NormalizeOptional(dto.Position);
            existing.DepartmentRole = NormalizeOptional(dto.DepartmentRole);

            await db.SaveChangesAsync(cancellationToken);

            return await db.DepartmentRepresentatives
                .AsNoTracking()
                .Where(dr => dr.Id == existing.Id)
                .Select(ProjectToReadDto)
                .SingleAsync(cancellationToken);
        }

        // Projection to read DTO (ordered, null-safe)
        private static readonly Expression<Func<DepartmentRepresentativeEntity, DepartmentRepresentativeReadDto>> ProjectToReadDto =
            entity => new DepartmentRepresentativeReadDto
            {
                Id = entity.Id,
                FullName = entity.FullName,
                Position = entity.Position,
                DepartmentRole = entity.DepartmentRole,
                Departments = entity.DepartmentEntities
                    .OrderBy(de => de.Name ?? string.Empty)
                    .Select(de => new DepartmentReadDto
                    {
                        Id = de.Id,
                        Name = de.Name,
                        Description = de.Description
                    })
                    .ToList()
            };

        private static DepartmentRepresentativeEntity MapToEntity(DepartmentRepresentativeBaseDto dto) => new()
        {
            FullName = NormalizeRequired(dto.FullName),
            Position = NormalizeOptional(dto.Position),
            DepartmentRole = NormalizeOptional(dto.DepartmentRole)
        };

        // Normalization helpers
        private static string NormalizeRequired(string? value)
            => (value ?? string.Empty).Trim();

        private static string? NormalizeOptional(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
