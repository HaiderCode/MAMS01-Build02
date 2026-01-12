// IDepartmentRepository.cs

using Mams.Core.Dtos;

namespace Mams.Data.IRepositories;

/// <summary>
/// Contract for Department persistence operations (DTO-based).
/// </summary>
public interface IDepartmentRepository 
{
    Task<DepartmentReadDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<DepartmentReadDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<DepartmentReadDto> AddAsync(DepartmentCreateDto dto, CancellationToken cancellationToken = default);
    Task<DepartmentReadDto?> UpdateAsync(DepartmentUpdateDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
