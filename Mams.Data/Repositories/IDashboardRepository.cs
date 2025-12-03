using Mams.Core.Dtos;

namespace Mams.Data.Repositories;

/// <summary>
/// Contract for dashboard persistence operations (DTO‑based).
/// </summary>
public interface IDashboardRepository
{
    Task<DashboardDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<DashboardDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<DashboardDto> AddAsync(DashboardDto dto, CancellationToken cancellationToken = default);
    Task<DashboardDto?> UpdateAsync(DashboardDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
