// IDashboardRepository.cs

using Mams.Core.Dtos;

using System.Security.Claims;

namespace Mams.Data.Repositories;

/// <summary>
/// Contract for dashboard persistence operations (DTO‑based).
/// </summary>
public interface IDashboardRepository
{
    Task<DashboardReadDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<DashboardReadDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<DashboardReadDto> AddAsync(DashboardCreateDto dto, CancellationToken cancellationToken = default);
    Task<DashboardReadDto?> UpdateAsync(DashboardUpdateDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
