// IDepartmentRepresentativeService.cs

using Mams.Core.Dtos;

using System.Security.Claims;

namespace Mams.Service.Interfaces;

/// <summary>
/// Contract for Department Representative business logic.
/// </summary>
public interface IDepartmentRepresentativeService
{
    Task<DepartmentRepresentativeReadDto> GetDepartmentRepresentativeByIdAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default);
    Task<List<DepartmentRepresentativeReadDto>> GetAllDepartmentRepresentativesAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default);
    Task<DepartmentRepresentativeReadDto> CreateDepartmentRepresentativeAsync(ClaimsPrincipal user, DepartmentRepresentativeCreateDto newRep, CancellationToken cancellationToken = default);
    Task<DepartmentRepresentativeReadDto> UpdateDepartmentRepresentativeAsync(ClaimsPrincipal user, DepartmentRepresentativeUpdateDto updatedRep, CancellationToken cancellationToken = default);
    Task<bool> DeleteDepartmentRepresentativeAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default);
}
