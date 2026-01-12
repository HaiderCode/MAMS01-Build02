// IDepartmentRepresentativeRepository.cs

using Mams.Core.Dtos;

namespace Mams.Data.IRepositories;

/// <summary>
/// Contract for Department Representative persistence operations (DTO-based).
/// </summary>
public interface IDepartmentRepresentativeRepository
{
    Task<DepartmentRepresentativeReadDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<DepartmentRepresentativeReadDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<DepartmentRepresentativeReadDto> AddAsync(DepartmentRepresentativeCreateDto dto, CancellationToken cancellationToken = default);
    Task<DepartmentRepresentativeReadDto?> UpdateAsync(DepartmentRepresentativeUpdateDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
