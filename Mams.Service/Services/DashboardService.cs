// DashboardService.cs
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

using Mams.Core.Constants;
using Mams.Core.Dtos;
using Mams.Core.Results;
using Mams.Core.Security;
using Mams.Data.Repositories;
using Mams.Service.Interfaces;

namespace Mams.Service.Services;

/// <summary>
/// Provides business logic for managing dashboard cards with claims-based authorization.
/// Validation is enforced at DTO level and defensively re-validated here.
/// Mapping and normalization are handled in the repository.
/// </summary>
public sealed class DashboardService(IDashboardRepository repository) : IDashboardService
{
    public Task<ServiceResult<DashboardReadDto>> GetDashboardCardByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<ServiceResult<List<DashboardReadDto>>> GetDashboardCardsAsync(
        ClaimsPrincipal user,
        CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.Settings.Dashboard))
            return ServiceResult<List<DashboardReadDto>>.Fail("Unauthorized");

        return await ServiceExecutionHelper.SafeExecuteAsync(
            async () =>
            {
                var all = await repository.GetAllAsync(cancellationToken);

                var permissions = user.Claims
                    .Where(c => c.Type == ClaimTypesConstants.Permission)
                    .Select(c => c.Value)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                var filtered = all.Where(dc => dc.Enabled && permissions.Contains(dc.OwnerPermission)).ToList();
                return filtered;
            },
            "Failed to load dashboard cards.");
    }

    public async Task<ServiceResult<DashboardReadDto>> GetDashboardCardByIdAsync(
        ClaimsPrincipal user,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return ServiceResult<DashboardReadDto>.Fail("Invalid id");

        return await ServiceExecutionHelper.SafeExecuteAsync(
            async () =>
            {
                var card = await repository.GetByIdAsync(id, cancellationToken);
                return card is null ? throw new InvalidOperationException("Not found") : card;
            },
            "Failed to load dashboard card.");
    }

    public async Task<ServiceResult<DashboardReadDto>> CreateDashboardCardAsync(
        ClaimsPrincipal user,
        DashboardCreateDto newCard,
        CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.Settings.Dashboard))
            return ServiceResult<DashboardReadDto>.Fail("Unauthorized");

        if (!ValidateDto(newCard, out var results))
            return ServiceResult<DashboardReadDto>.Fail([.. results.Select(r => r.ErrorMessage ?? "Invalid")]);

        return await ServiceExecutionHelper.SafeExecuteAsync(
            () => repository.AddAsync(newCard, cancellationToken),
            "Failed to create dashboard card.");
    }

    public async Task<ServiceResult<DashboardReadDto>> UpdateDashboardCardAsync(
        ClaimsPrincipal user,
        DashboardUpdateDto updatedCard,
        CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.Settings.Dashboard))
            return ServiceResult<DashboardReadDto>.Fail("Unauthorized");

        if (!ValidateDto(updatedCard, out var results))
            return ServiceResult<DashboardReadDto>.Fail([.. results.Select(r => r.ErrorMessage ?? "Invalid")]);

        return await ServiceExecutionHelper.SafeExecuteAsync(
            async () =>
            {
                var updated = await repository.UpdateAsync(updatedCard, cancellationToken);
                return updated is null ? throw new InvalidOperationException("Not found") : updated;
            },
            "Failed to update dashboard card.");
    }

    public async Task<ServiceResult<bool>> DeleteDashboardCardAsync(
        ClaimsPrincipal user,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.Settings.Dashboard))
            return ServiceResult<bool>.Fail("Unauthorized");

        if (id <= 0)
            return ServiceResult<bool>.Fail("Invalid id");

        return await ServiceExecutionHelper.SafeExecuteAsync(
            async () =>
            {
                var deleted = await repository.DeleteAsync(id, cancellationToken);
                return !deleted ? throw new InvalidOperationException("Not found") : true;
            },
            "Failed to delete dashboard card.");
    }

    // Validation helper
    private static bool ValidateDto<T>(T dto, out List<ValidationResult> results)
    {
        var context = new ValidationContext(dto!);
        results = new List<ValidationResult>();
        return Validator.TryValidateObject(dto!, context, results, true);
    }

   
}
