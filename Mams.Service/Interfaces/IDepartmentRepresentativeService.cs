// IDepartmentRepresentativeService.cs

using Mams.Core.Dtos;
using Mams.Core.Results;

namespace Mams.Service.Interfaces;

/// <summary>
/// Contract for Department Representative business logic.
/// Returns standardized ServiceResult wrappers for validation and error reporting.
/// </summary>
public interface IDepartmentRepresentativeService
{
    Task<ServiceResult<List<DepartmentRepresentativeReadDto>>> GetAllDepartmentRepresentativesAsync(CancellationToken cancellationToken = default);
    Task<ServiceResult<DepartmentRepresentativeReadDto>> GetDepartmentRepresentativeByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ServiceResult<DepartmentRepresentativeReadDto>> CreateDepartmentRepresentativeAsync(DepartmentRepresentativeCreateDto newRep, CancellationToken cancellationToken = default);
    Task<ServiceResult<DepartmentRepresentativeReadDto>> UpdateDepartmentRepresentativeAsync(DepartmentRepresentativeUpdateDto updatedRep, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> DeleteDepartmentRepresentativeAsync(int id, CancellationToken cancellationToken = default);
}
