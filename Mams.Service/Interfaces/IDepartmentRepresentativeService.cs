// IDepartmentRepresentativeService.cs

using Mams.Core.Dtos;
using Mams.Core.Results;

using System.Security.Claims;

namespace Mams.Service.Interfaces;

/// <summary>
/// Contract for Department Representative business logic.
/// Returns standardized ServiceResult wrappers for validation and error reporting.
/// </summary>
public interface IDepartmentRepresentativeService
{
    Task<ServiceResult<List<DepartmentRepresentativeReadDto>>> GetAllDepartmentRepresentativesAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default);
    Task<ServiceResult<DepartmentRepresentativeReadDto>> GetDepartmentRepresentativeByIdAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default);
    Task<ServiceResult<DepartmentRepresentativeReadDto>> CreateDepartmentRepresentativeAsync(ClaimsPrincipal user, DepartmentRepresentativeCreateDto newRep, CancellationToken cancellationToken = default);
    Task<ServiceResult<DepartmentRepresentativeReadDto>> UpdateDepartmentRepresentativeAsync(ClaimsPrincipal user, DepartmentRepresentativeUpdateDto updatedRep, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> DeleteDepartmentRepresentativeAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default);
}
