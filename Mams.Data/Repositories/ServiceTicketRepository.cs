// ServiceTicketRepository.cs

using Mams.Core.Dtos;
using Mams.Core.Entities;
using Mams.Core.Helpers;

using Mams.Data.IRepositories;

using Microsoft.EntityFrameworkCore;

namespace Mams.Data.Repositories;

public class ServiceTicketRepository(IDbContextFactory<MamsDbContext> contextFactory) : IServiceTicketRepository
{
    public async Task<ServiceTicketReadDto> AddAsync(ServiceTicketCreateDto dto, CancellationToken cancellationToken = default)
    {
        await using var db = contextFactory.CreateDbContext();
        var entity = MapToEntity(dto);
        entity.CreatedAt = DateTime.UtcNow;
        await db.ServiceTickets.AddAsync(entity, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        return MapToDto(entity);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = contextFactory.CreateDbContext();
        var entity = await db.ServiceTickets.FindAsync([id], cancellationToken);
        if (entity is null)
            return false;
        db.ServiceTickets.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<List<ServiceTicketReadDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var db = contextFactory.CreateDbContext();
        var entities = await db.ServiceTickets
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ThenBy(x => x.RelatedAssetId)
            .ToListAsync(cancellationToken);

        return [.. entities.Select(MapToDto)];
    }

    public async Task<ServiceTicketReadDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = contextFactory.CreateDbContext();
        var entity = await db.ServiceTickets
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        return entity is null ? null : MapToDto(entity);
    }

    public async Task<ServiceTicketReadDto?> UpdateAsync(ServiceTicketUpdateDto dto, CancellationToken cancellationToken = default)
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
        existing.LastUpdatedAt = DateTime.UtcNow;
        existing.ResolvedAt = dto.ResolvedAt ?? null;
        existing.ResolutionNotes = FormatTextHelper.NormalizeOptional(dto.ResolutionNotes);
        existing.AssignedUserOne = dto.AssignedUserOne ?? null;
        existing.AssignedUserTwo = dto.AssignedUserTwo ?? null;
        existing.RelatedAssetId = dto.RelatedAssetId ?? null;

        await db.SaveChangesAsync(cancellationToken);
        return MapToDto(existing);
    }

    private static ServiceTicketReadDto MapToDto(ServiceTicketEntity entity) => new()
    {
        Id = entity.Id,
        Title = FormatTextHelper.ToTitleCase(entity.Title),
        Type = FormatTextHelper.ToTitleCase(entity.Type),
        Description = FormatTextHelper.NormalizeOptional(entity.Description),
        Stage = FormatTextHelper.ToTitleCase(entity.Stage),

        CreatedAt = entity.CreatedAt,
        LastUpdatedAt = entity.LastUpdatedAt ?? null,
        ResolvedAt = entity.ResolvedAt ?? null,

        ResolutionNotes = FormatTextHelper.NormalizeOptional(entity.ResolutionNotes),

        CreatedUserId = entity.CreatedUserId ?? null,
        AssignedUserOne = entity.AssignedUserOne ?? null,
        AssignedUserTwo = entity.AssignedUserTwo ?? null,
        RelatedAssetId = entity.RelatedAssetId ?? null
    };

    private static ServiceTicketEntity MapToEntity(ServiceTicketBaseDto dto) => new()
    {
        Title = FormatTextHelper.NormalizeRequired(dto.Title),
        Type = FormatTextHelper.NormalizeRequired(dto.Type),
        Description = FormatTextHelper.NormalizeOptional(dto.Description),
        Stage = FormatTextHelper.NormalizeRequired(dto.Stage),
        ResolutionNotes = FormatTextHelper.NormalizeOptional(dto.ResolutionNotes),
        CreatedUserId = dto.CreatedUserId ?? null,
        AssignedUserOne = dto.AssignedUserOne ?? null,
        AssignedUserTwo = dto.AssignedUserTwo ?? null,
        RelatedAssetId = dto.RelatedAssetId ?? null
    };
}
