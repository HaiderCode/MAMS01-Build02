// ILocationRepository.cs

using Mams.Core.Dtos;

namespace Mams.Data.IRepositories;

/// <summary>
/// Contract for Location persistence operations (DTO-based).
/// </summary>
public interface ILocationRepository
{
    Task<LocationReadDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<LocationReadDto>> GetLocationsByDepartmentIdAsync(int departmentId, CancellationToken cancellationToken = default);
    Task<List<LocationReadDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<LocationReadDto> AddAsync(LocationCreateDto dto, CancellationToken cancellationToken = default);
    Task<LocationReadDto?> UpdateAsync(LocationUpdateDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
