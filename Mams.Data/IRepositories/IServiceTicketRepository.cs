// IServiceTicketRepository.cs

using Mams.Core.Dtos;

namespace Mams.Data.IRepositories;

public interface IServiceTicketRepository
{
    Task<ServiceTicketReadDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<ServiceTicketReadDto>?> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ServiceTicketReadDto?> AddAsync(ServiceTicketCreateDto dto, CancellationToken cancellationToken = default);
    Task<ServiceTicketReadDto?> UpdateAsync(ServiceTicketUpdateDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
