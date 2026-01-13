// DepartmentService.cs

using Mams.Core.Constants;
using Mams.Core.Dtos;
using Mams.Core.Helpers;
using Mams.Data.IRepositories;
using Mams.Service.Interfaces;

using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace Mams.Service.Services;

/// <summary>
/// Orchestrates Department operations.
/// Validation is enforced at DTO level and defensively re-validated here.
/// Normalization and persistence are handled in the repository.
/// </summary>
public class DepartmentService(IDepartmentRepository repository) : IDepartmentService
{
    public async Task<DepartmentReadDto> CreateDepartmentAsync(ClaimsPrincipal user, DepartmentCreateDto newDep, CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.Department.Create))
            throw new UnauthorizedAccessException("Unauthorized");

        if (!ValidationDtoHelper.ValidateDto(newDep, out var results))
            throw new ValidationException(string.Join("; ", results.Select(r => r.ErrorMessage ?? "Invalid")));

        if (newDep.DepartmentRepresentativeId is null || newDep.DepartmentRepresentativeId <= 0)
            throw new ValidationException("Department Representative Name is required.");

        return await repository.AddAsync(newDep, cancellationToken);
    }

    public async Task<bool> DeleteDepartmentAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.Department.Delete))
            throw new UnauthorizedAccessException("Unauthorized");

        if (id <= 0)
            throw new ArgumentException("Invalid Id", nameof(id));

        var deleted = await repository.DeleteAsync(id, cancellationToken);
        return !deleted ? throw new InvalidOperationException("Not found") : true;
    }

    public async Task<List<DepartmentReadDto>> GetAllDepartmentsAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.Department.View))
            throw new UnauthorizedAccessException("Unauthorized");

        var items = await repository.GetAllAsync(cancellationToken);
        return items;
    }

    public async Task<DepartmentReadDto> GetDepartmentByIdAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.Department.View))
            throw new UnauthorizedAccessException("Unauthorized.");
        if (id <= 0)
            throw new ArgumentException("Invalid Id", nameof(id));

        var item = await repository.GetByIdAsync(id, cancellationToken);
        return item is null ? throw new InvalidOperationException("Not found") : item;
    }

    public async Task<DepartmentReadDto> UpdateDepartmentAsync(ClaimsPrincipal user, DepartmentUpdateDto updatedDep, CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.Department.Edit))
            throw new UnauthorizedAccessException("Unauthorized");

        if (!ValidationDtoHelper.ValidateDto(updatedDep, out var results))
            throw new ValidationException(string.Join("; ", results.Select(r => r.ErrorMessage ?? "Invalid")));

        var updated = await repository.UpdateAsync(updatedDep, cancellationToken);
        return updated is null ? throw new InvalidOperationException("Not found") : updated;
    }
}
