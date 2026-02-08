// MedicalAssetService.cs

using Mams.Core.Constants;
using Mams.Core.Dtos;
using Mams.Core.Helpers;
using Mams.Data.IRepositories;
using Mams.Service.Interfaces;

using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace Mams.Service.Services;

/// <summary>
/// Orchestrates Medical Asset operations.
/// Validation is enforced at DTO level and defensively re-validated here.
/// Normalization and persistence are handled in the repository.
/// </summary>
public class MedicalAssetService(IMedicalAssetRepository repository) : IMedicalAssetService
{

    public async Task<MedicalAssetReadDto> CreateLAssetAsync(ClaimsPrincipal user, MedicalAssetCreateDto newDto, CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.Asset.Create))
            throw new UnauthorizedAccessException("You do not have permission to create an asset.");

        if (!ValidationDtoHelper.ValidateDto(newDto, out var results))
            throw new ValidationException(string.Join("; ", results.Select(r => r.ErrorMessage ?? "Invalid")));

        return await repository.AddAsync(newDto, cancellationToken);
    }

    public async Task<bool> DeleteAssetAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.Asset.Delete))
            throw new UnauthorizedAccessException("You do not have permission to delete an asset.");

        if (id <= 0)
            throw new ArgumentException("The asset ID provided is invalid.", nameof(id));

        var deleted = await repository.DeleteAsync(id, cancellationToken);
        return !deleted ? throw new InvalidOperationException("The specified asset could not be found.") : true;
    }

    public async Task<List<MedicalAssetReadDto>> GetAllAssetsAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.Asset.View))
            throw new UnauthorizedAccessException("You do not have permission to view assets.");

        var items = await repository.GetAllAsync(cancellationToken);
        return items;
    }

    public async Task<MedicalAssetReadDto> GetAssetByIdAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.Asset.View))
            throw new UnauthorizedAccessException("You do not have permission to view assets.");

        if (id <= 0)
            throw new ArgumentException("The asset ID provided is invalid.", nameof(id));

        var item = await repository.GetByIdAsync(id, cancellationToken);

        return item is null ? throw new InvalidOperationException("The specified asset could not be found.") : item;
    }

    public async Task<MedicalAssetReadDto> UpdateAssetAsync(ClaimsPrincipal user, MedicalAssetUpdateDto updatedDto, CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.Asset.Edit))
            throw new UnauthorizedAccessException("You do not have permission to edit asset.");

        if (!ValidationDtoHelper.ValidateDto(updatedDto, out var results))
            throw new ValidationException(string.Join("; ", results.Select(r => r.ErrorMessage ?? "Invalid")));

        var updated = await repository.UpdateAsync(updatedDto, cancellationToken);

        return updated is null ? throw new InvalidOperationException("The specified asset could not be found.") : updated;
    }
}
