// DepartmentRepresentativeService.cs

using Mams.Core.Constants;
using Mams.Core.Dtos;
using Mams.Core.Helpers;
using Mams.Data.IRepositories;
using Mams.Service.Interfaces;

using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace Mams.Service.Services;

/// <summary>
/// Orchestrates Department Representative operations.
/// Validation is enforced at DTO level and defensively re-validated here.
/// Normalization and persistence are handled in the repository.
/// </summary>
public sealed class DepartmentRepresentativeService(IDepartmentRepresentativeRepository repository) : IDepartmentRepresentativeService
{
    public async Task<DepartmentRepresentativeReadDto> GetDepartmentRepresentativeByIdAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.DepartmentRepresentative.View))
            throw new UnauthorizedAccessException("You do not have permission to view department representatives.");

        if (id <= 0)
            throw new ArgumentException("The representative ID provided is invalid.", nameof(id));

        var item = await repository.GetByIdAsync(id, cancellationToken);
        return item is null ? throw new InvalidOperationException("The specified representative could not be found.") : item;
    }

    public async Task<List<DepartmentRepresentativeReadDto>> GetAllDepartmentRepresentativesAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.DepartmentRepresentative.View))
            throw new UnauthorizedAccessException("You do not have permission to view department representatives.");

        var items = await repository.GetAllAsync(cancellationToken);
        return items;
    }

    public async Task<DepartmentRepresentativeReadDto> UpdateDepartmentRepresentativeAsync(ClaimsPrincipal user, DepartmentRepresentativeUpdateDto updatedRep, CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.DepartmentRepresentative.Edit))
            throw new UnauthorizedAccessException("You do not have permission to edit department representatives.");

        if (!ValidationDtoHelper.ValidateDto(updatedRep, out var results))
            throw new ValidationException(string.Join("; ", results.Select(r => r.ErrorMessage ?? "Invalid")));

        var updated = await repository.UpdateAsync(updatedRep, cancellationToken);
        return updated is null ? throw new InvalidOperationException("The specified representative could not be found.") : updated;
    }

    public async Task<DepartmentRepresentativeReadDto> CreateDepartmentRepresentativeAsync(ClaimsPrincipal user, DepartmentRepresentativeCreateDto newRep, CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.DepartmentRepresentative.Create))
            throw new UnauthorizedAccessException("You do not have permission to create department representatives.");

        if (!ValidationDtoHelper.ValidateDto(newRep, out var results))
            throw new ValidationException(string.Join("; ", results.Select(r => r.ErrorMessage ?? "Invalid")));

        return await repository.AddAsync(newRep, cancellationToken);
    }

    public async Task<bool> DeleteDepartmentRepresentativeAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.DepartmentRepresentative.Delete))
            throw new UnauthorizedAccessException("You do not have permission to delete department representatives.");

        if (id <= 0)
            throw new ArgumentException("The representative ID provided is invalid.", nameof(id));

        var deleted = await repository.DeleteAsync(id, cancellationToken);
        if (!deleted)
            throw new InvalidOperationException("The specified representative could not be found.");

        return true;
    }
}
