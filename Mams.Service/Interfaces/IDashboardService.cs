// IDashboardService.cs

using System.Security.Claims;

using Mams.Core.Dtos;
using Mams.Core.Results;

namespace Mams.Service.Interfaces;

/// <summary>
/// Contract for dashboard business logic.
/// Returns standardized ServiceResult wrappers for validation and error reporting.
/// </summary>
public interface IDashboardService
{
    Task<ServiceResult<List<DashboardReadDto>>> GetDashboardCardsAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default);
    Task<ServiceResult<DashboardReadDto>> GetDashboardCardByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ServiceResult<DashboardReadDto>> CreateDashboardCardAsync(ClaimsPrincipal user, DashboardCreateDto newCard, CancellationToken cancellationToken = default);
    Task<ServiceResult<DashboardReadDto>> UpdateDashboardCardAsync(ClaimsPrincipal user, DashboardUpdateDto updatedCard, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> DeleteDashboardCardAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default);
}
