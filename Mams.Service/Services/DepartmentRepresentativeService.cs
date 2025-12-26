// DepartmentRepresentativeService.cs

using Mams.Core.Constants;
using Mams.Core.Dtos;
using Mams.Core.Results;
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
public sealed class DepartmentRepresentativeService(IDepartmentRepresentativeRepository repository)
    : IDepartmentRepresentativeService
{
    public async Task<ServiceResult<List<DepartmentRepresentativeReadDto>>> GetAllDepartmentRepresentativesAsync(
        ClaimsPrincipal user,
        CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.DepartmentsRepresentative.DepartmentRepView))
            return ServiceResult<List<DepartmentRepresentativeReadDto>>.Fail("Unauthorized and/or you don't have the required permission");

        return await ServiceExecutionHelper.SafeExecuteAsync(
            () => repository.GetAllAsync(cancellationToken),
            "Failed to load department representatives.");
    }

    public async Task<ServiceResult<DepartmentRepresentativeReadDto>> GetDepartmentRepresentativeByIdAsync(
        ClaimsPrincipal user,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.DepartmentsRepresentative.DepartmentRepView))
            return ServiceResult<DepartmentRepresentativeReadDto>.Fail("Unauthorized and/or you don't have the required permission");
        if (id <= 0)
            return ServiceResult<DepartmentRepresentativeReadDto>.Fail("Invalid id");

        return await ServiceExecutionHelper.SafeExecuteAsync(
            async () =>
            {
                var item = await repository.GetByIdAsync(id, cancellationToken);
                return item is null ? throw new InvalidOperationException("Not found") : item;
            },
            "Failed to load department representative.");
    }

    public async Task<ServiceResult<DepartmentRepresentativeReadDto>> UpdateDepartmentRepresentativeAsync(
        ClaimsPrincipal user,
        DepartmentRepresentativeUpdateDto updatedRep,
        CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.DepartmentsRepresentative.DepartmentRepEdit))
            return ServiceResult<DepartmentRepresentativeReadDto>.Fail("Unauthorized and/or you don't have the required permission");

        if (!ValidateDto(updatedRep, out var results))
            return ServiceResult<DepartmentRepresentativeReadDto>.Fail([.. results.Select(r => r.ErrorMessage ?? "Invalid")]);

        return await ServiceExecutionHelper.SafeExecuteAsync(
            async () =>
            {
                var updated = await repository.UpdateAsync(updatedRep, cancellationToken);
                return updated is null ? throw new InvalidOperationException("Not found") : updated;
            },
            "Failed to update department representative.");
    }

    public async Task<ServiceResult<DepartmentRepresentativeReadDto>> CreateDepartmentRepresentativeAsync(
        ClaimsPrincipal user,
        DepartmentRepresentativeCreateDto newRep,
        CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.DepartmentsRepresentative.DepartmentRepCreate))
            return ServiceResult<DepartmentRepresentativeReadDto>.Fail("Unauthorized and/or you don't have the required permission");

        if (!ValidateDto(newRep, out var results))
            return ServiceResult<DepartmentRepresentativeReadDto>.Fail([.. results.Select(r => r.ErrorMessage ?? "Invalid")]);

        return await ServiceExecutionHelper.SafeExecuteAsync(
            () => repository.AddAsync(newRep, cancellationToken),
            "Failed to create department representative.");
    }

    public async Task<ServiceResult<bool>> DeleteDepartmentRepresentativeAsync(
        ClaimsPrincipal user,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.DepartmentsRepresentative.DepartmentRepDelete))
            return ServiceResult<bool>.Fail("Unauthorized and/or you don't have the required permission");

        if (id <= 0)
            return ServiceResult<bool>.Fail("Invalid id");

        return await ServiceExecutionHelper.SafeExecuteAsync(
            async () =>
            {
                var deleted = await repository.DeleteAsync(id, cancellationToken);
                return !deleted ? throw new InvalidOperationException("Not found") : true;
            },
            "Failed to delete department representative.");
    }

    // Validation helper
    private static bool ValidateDto<T>(T dto, out List<ValidationResult> results)
    {
        var context = new ValidationContext(dto!);
        results = new List<ValidationResult>();
        return Validator.TryValidateObject(dto!, context, results, true);
    }
}
