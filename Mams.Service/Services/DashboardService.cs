// DashboardService.cs

using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

using Mams.Core.Constants;
using Mams.Core.Dtos;
using Mams.Core.Results;
using Mams.Data.Repositories;
using Mams.Service.Interfaces;

namespace Mams.Service.Services;

/// <summary>
/// Provides business logic for managing dashboard cards with claims-based authorization.
/// Validation is enforced at DTO level and defensively re-validated here.
/// Mapping and normalization are handled in the repository.
/// </summary>
public class DashboardService(IDashboardRepository repository) : IDashboardService
{
    public async Task<ServiceResult<List<DashboardReadDto>>> GetDashboardCardsAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default)
    {
        if (!IsAuthorized(user)) return ServiceResult<List<DashboardReadDto>>.Fail("Unauthorized");

        var all = await repository.GetAllAsync(cancellationToken);
        var permissions = user.Claims
            .Where(c => c.Type == ClaimTypesConstants.Permission)
            .Select(c => c.Value)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var filtered = all.Where(dc => dc.Enabled && permissions.Contains(dc.OwnerPermission)).ToList();
        return ServiceResult<List<DashboardReadDto>>.Ok(filtered);
    }

    public async Task<ServiceResult<DashboardReadDto>> GetDashboardCardByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0) return ServiceResult<DashboardReadDto>.Fail("Invalid id");

        var card = await repository.GetByIdAsync(id, cancellationToken);
        return card is null
            ? ServiceResult<DashboardReadDto>.Fail("Not found")
            : ServiceResult<DashboardReadDto>.Ok(card);
    }

    public async Task<ServiceResult<DashboardReadDto>> CreateDashboardCardAsync(ClaimsPrincipal user, DashboardCreateDto newCard, CancellationToken cancellationToken = default)
    {
        if (!IsAuthorizedToManage(user)) return ServiceResult<DashboardReadDto>.Fail("Unauthorized");

        if (!ValidateDto(newCard, out var results))
            return ServiceResult<DashboardReadDto>.Fail(results.Select(r => r.ErrorMessage ?? "Invalid").ToArray());

        var created = await repository.AddAsync(newCard, cancellationToken);
        return ServiceResult<DashboardReadDto>.Ok(created);
    }

    public async Task<ServiceResult<DashboardReadDto>> UpdateDashboardCardAsync(ClaimsPrincipal user, DashboardUpdateDto updatedCard, CancellationToken cancellationToken = default)
    {
        if (!IsAuthorizedToManage(user)) return ServiceResult<DashboardReadDto>.Fail("Unauthorized");

        if (!ValidateDto(updatedCard, out var results))
            return ServiceResult<DashboardReadDto>.Fail(results.Select(r => r.ErrorMessage ?? "Invalid").ToArray());

        var updated = await repository.UpdateAsync(updatedCard, cancellationToken);
        return updated is null
            ? ServiceResult<DashboardReadDto>.Fail("Not found")
            : ServiceResult<DashboardReadDto>.Ok(updated);
    }

    public async Task<ServiceResult<bool>> DeleteDashboardCardAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default)
    {
        if (!IsAuthorizedToManage(user)) return ServiceResult<bool>.Fail("Unauthorized");
        if (id <= 0) return ServiceResult<bool>.Fail("Invalid id");

        var deleted = await repository.DeleteAsync(id, cancellationToken);
        return deleted ? ServiceResult<bool>.Ok(true) : ServiceResult<bool>.Fail("Not found");
    }

    private static bool IsAuthorized(ClaimsPrincipal user) =>
        user?.Identity is { IsAuthenticated: true }
        && user.HasClaim("ActiveState", "true")
        && user.HasClaim("UserConfirmed", "true");

    private static bool IsAuthorizedToManage(ClaimsPrincipal user) =>
        IsAuthorized(user)
        && user.HasClaim(ClaimTypesConstants.Permission, PermissionsConstants.Settings.Dashboard);

    private static bool ValidateDto<T>(T dto, out List<ValidationResult> results)
    {
        var context = new ValidationContext(dto!);
        results = [];
        return Validator.TryValidateObject(dto!, context, results, true);
    }
}
