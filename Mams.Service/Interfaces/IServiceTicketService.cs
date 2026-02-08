using Mams.Core.Dtos;

using System.Security.Claims;

namespace Mams.Service.Interfaces;

public interface IServiceTicketService
{
    Task<ServiceTicketReadDto> GetServiceTicketByIdAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default);
    Task<List<ServiceTicketReadDto>> GetAllServiceTicketsAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default);
    Task<ServiceTicketReadDto> CreateServiceTicketAsync(ClaimsPrincipal user, ServiceTicketCreateDto newDto, CancellationToken cancellationToken = default);
    Task<ServiceTicketReadDto> UpdateServiceTicketAsync(ClaimsPrincipal user, ServiceTicketUpdateDto updatedDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteServiceTicketAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default);
}
