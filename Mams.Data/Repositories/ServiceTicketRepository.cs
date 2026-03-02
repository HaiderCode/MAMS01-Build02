// ServiceTicketRepository.cs

using Mams.Core.Constants;
using Mams.Core.Dtos;
using Mams.Core.Entities;
using Mams.Core.Helpers;

using Mams.Data.IRepositories;

using Microsoft.EntityFrameworkCore;

namespace Mams.Data.Repositories;

public class ServiceTicketRepository(IDbContextFactory<MamsDbContext> contextFactory) : IServiceTicketRepository
{
    public async Task<ServiceTicketReadDto?> AddAsync(ServiceTicketCreateDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var db = contextFactory.CreateDbContext();
            var entity = new ServiceTicketEntity
            {
                Title = FormatTextHelper.NormalizeRequired(dto.Title),
                Type = FormatTextHelper.NormalizeRequired(dto.Type),
                Description = FormatTextHelper.NormalizeOptional(dto.Description),
                Stage = FormatTextHelper.NormalizeRequired(dto.Stage),

                CreatedAt = dto.CreatedAt,
                CreatedUserId = dto.CreatedUserId,

                AssignedDate = dto.AssignedDate ?? null,
                ExpirationDate = dto.ExpirationDate ?? null,
                DueDate = dto.DueDate ?? null,

                MedicalAssetId = dto.MedicalAssetId,

                AssignedUserOneId = dto.AssignedUserOneId ?? null,
                AssignedUserTwoId = dto.AssignedUserTwoId ?? null
            };

            await db.ServiceTickets.AddAsync(entity, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
            return MapToDto(entity);
        }
        catch (Exception)
        {
            return null;
        }
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var db = contextFactory.CreateDbContext();
            var entity = await db.ServiceTickets.FindAsync([id], cancellationToken);

            if (entity is null)
                return false;

            db.ServiceTickets.Remove(entity);
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task<List<ServiceTicketReadDto>?> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await using var db = contextFactory.CreateDbContext();
            var entities = await db.ServiceTickets
                .AsNoTracking()
                .OrderBy(x => x.Id)
                .ThenBy(x => x.MedicalAssetId)
                .ToListAsync(cancellationToken);

            return [.. entities.Select(MapToDto)];
        }
        catch (Exception)
        {
            return null;
        }
    }

    public async Task<ServiceTicketReadDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var db = contextFactory.CreateDbContext();
            var entity = await db.ServiceTickets
                .AsNoTracking()
                .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
            return entity is null ? null : MapToDto(entity);
        }
        catch (Exception)
        {
            return null;
        }
    }

    public async Task<ServiceTicketReadDto?> UpdateAsync(ServiceTicketUpdateDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var db = contextFactory.CreateDbContext();
            var existing = await db.ServiceTickets.FindAsync([dto.Id], cancellationToken);
            if (existing is null)
                return null;

            // Update properties
            existing.Title = FormatTextHelper.NormalizeRequired(dto.Title);
            existing.Type = FormatTextHelper.NormalizeRequired(dto.Type);
            existing.Description = FormatTextHelper.NormalizeOptional(dto.Description);
            existing.Stage = FormatTextHelper.NormalizeRequired(dto.Stage);

            existing.LastUpdatedAt = dto.LastUpdatedAt;
            existing.DueDate = dto.DueDate ?? null;
            existing.ExpirationDate = dto.ExpirationDate ?? null;
            existing.ResolvedAt = dto.ResolvedAt ?? null;
            existing.ResolutionNotes = FormatTextHelper.NormalizeOptional(dto.ResolutionNotes);

            existing.AssignedDate = dto.AssignedDate ?? null;
            existing.AssignedUserOneId = dto.AssignedUserOneId ?? null;
            existing.AssignedUserTwoId = dto.AssignedUserTwoId ?? null;

            await db.SaveChangesAsync(cancellationToken);
            return MapToDto(existing);
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static ServiceTicketReadDto MapToDto(ServiceTicketEntity entity) => new()
    {
        Id = entity.Id,
        Title =entity.Title,
        Type = entity.Type,
        Description = entity.Description,
        Stage = entity.Stage,

        CreatedAt = entity.CreatedAt,
        CreatedUserId = entity.CreatedUserId,
        CreatedUser = entity.CreatedUser ?? null,

        LastUpdatedAt = entity.LastUpdatedAt ?? null,
        ResolvedAt = entity.ResolvedAt ?? null,
        ResolutionNotes = entity.ResolutionNotes,

        ExpirationDate = entity.ExpirationDate ?? null,
        AssignedDate = entity.AssignedDate ?? null,
        DueDate = entity.DueDate ?? null,

        MedicalAssetId = entity.MedicalAssetId,
        MedicalAsset = entity.MedicalAsset ?? null,

        AssignedUserOneId = entity.AssignedUserOneId ?? null,
        AssignedUserOne = entity.AssignedUserOne ?? null,

        AssignedUserTwoId = entity.AssignedUserTwoId ?? null,
        AssignedUserTwo = entity.AssignedUserTwo ?? null
    };
}
