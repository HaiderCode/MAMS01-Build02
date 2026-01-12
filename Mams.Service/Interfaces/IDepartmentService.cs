// IDepartmentService.cs

using Mams.Core.Dtos;
using System.Security.Claims;

namespace Mams.Service.Interfaces;

/// <summary>
/// Contract for Department business logic.
/// </summary>
public interface IDepartmentService
{
    Task<DepartmentReadDto> GetDepartmentByIdAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default);
    Task<List<DepartmentReadDto>> GetAllDepartmentsAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default);
    Task<DepartmentReadDto> CreateDepartmentAsync(ClaimsPrincipal user, DepartmentCreateDto newRep, CancellationToken cancellationToken = default);
    Task<DepartmentReadDto> UpdateDepartmentAsync(ClaimsPrincipal user, DepartmentUpdateDto updatedRep, CancellationToken cancellationToken = default);
    Task<bool> DeleteDepartmentAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default);
}
