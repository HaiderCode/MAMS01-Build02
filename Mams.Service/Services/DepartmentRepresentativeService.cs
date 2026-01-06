// DepartmentRepresentativeService.cs

using Mams.Core.Constants;
using Mams.Core.Dtos;
using Mams.Core.Security;
using Mams.Data.Repositories;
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
            throw new UnauthorizedAccessException("Unauthorized");

        if (id <= 0)
            throw new ArgumentException("Invalid Id", nameof(id));

        var item = await repository.GetByIdAsync(id, cancellationToken);
        return item is null ? throw new InvalidOperationException("Not found") : item;
    }

    public async Task<List<DepartmentRepresentativeReadDto>> GetAllDepartmentRepresentativesAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.DepartmentRepresentative.View))
            throw new UnauthorizedAccessException("Unauthorized");

        var items = await repository.GetAllAsync(cancellationToken);
        return items;
    }

    public async Task<DepartmentRepresentativeReadDto> UpdateDepartmentRepresentativeAsync(ClaimsPrincipal user, DepartmentRepresentativeUpdateDto updatedRep, CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.DepartmentRepresentative.Edit))
            throw new UnauthorizedAccessException("Unauthorized");

        if (!ValidateDto(updatedRep, out var results))
            throw new ValidationException(string.Join("; ", results.Select(r => r.ErrorMessage ?? "Invalid")));

        var updated = await repository.UpdateAsync(updatedRep, cancellationToken);
        return updated is null ? throw new InvalidOperationException("Not found") : updated;
    }

    public async Task<DepartmentRepresentativeReadDto> CreateDepartmentRepresentativeAsync(ClaimsPrincipal user, DepartmentRepresentativeCreateDto newRep, CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.DepartmentRepresentative.Create))
            throw new UnauthorizedAccessException("Unauthorized");

        if (!ValidateDto(newRep, out var results))
            throw new ValidationException(string.Join("; ", results.Select(r => r.ErrorMessage ?? "Invalid")));

        return await repository.AddAsync(newRep, cancellationToken);
    }

    public async Task<bool> DeleteDepartmentRepresentativeAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.DepartmentRepresentative.Delete))
            throw new UnauthorizedAccessException("Unauthorized");

        if (id <= 0)
            throw new ArgumentException("Invalid Id", nameof(id));

        var deleted = await repository.DeleteAsync(id, cancellationToken);
        return !deleted ? throw new InvalidOperationException("Not found") : true;
    }

    // Validation helper
    private static bool ValidateDto<T>(T dto, out List<ValidationResult> results)
    {
        var context = new ValidationContext(dto!);
        results = [];
        return Validator.TryValidateObject(dto!, context, results, true);
    }
}
