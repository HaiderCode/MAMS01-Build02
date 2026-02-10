using Mams.Core.Constants;
using Mams.Core.Dtos;
using Mams.Core.Helpers;
using Mams.Data.IRepositories;
using Mams.Service.Interfaces;

using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

using static Mams.Core.Constants.PermissionsConstants;

namespace Mams.Service.Services;

public class ServiceTicketService(IServiceTicketRepository repository) : IServiceTicketService
{
    public async Task<ServiceTicketReadDto> CreateServiceTicketAsync(ClaimsPrincipal user, ServiceTicketCreateDto newDto, CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.Ticket.Create))
            throw new UnauthorizedAccessException("You do not have permission to create a service ticket.");

        if (!ValidationDtoHelper.ValidateDto(newDto, out var results))
            throw new ValidationException(string.Join("; ", results.Select(r => r.ErrorMessage ?? "Invalid")));

        return await repository.AddAsync(newDto, cancellationToken);
    }

    public async Task<bool> DeleteServiceTicketAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.Ticket.Delete))
            throw new UnauthorizedAccessException("You do not have permission to delete a service ticket.");

        if (id <= 0)
            throw new ArgumentException("The service ticket ID provided is invalid.", nameof(id));

        var deleted = await repository.DeleteAsync(id, cancellationToken);

        return !deleted ? throw new InvalidOperationException("The specified service ticket could not be found.") : true;
    }

    public async Task<List<ServiceTicketReadDto>> GetAllServiceTicketsAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.Ticket.View))
            throw new UnauthorizedAccessException("You do not have permission to view the service tickets.");

        var items = await repository.GetAllAsync(cancellationToken);
        return items;
    }

    public async Task<ServiceTicketReadDto> GetServiceTicketByIdAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.Ticket.View))
            throw new UnauthorizedAccessException("You do not have permission to view a service ticket.");

        if (id <= 0)
            throw new ArgumentException("The service ticket ID provided is invalid.", nameof(id));

        var item = await repository.GetByIdAsync(id, cancellationToken);

        return item is null ? throw new InvalidOperationException("The specified service ticket could not be found.") : item;
    }

    public async Task<ServiceTicketReadDto> UpdateServiceTicketAsync(ClaimsPrincipal user, ServiceTicketUpdateDto updatedDto, CancellationToken cancellationToken = default)
    {
        if (!AuthorizationHelper.HasPermission(user, PermissionsConstants.Ticket.Edit))
            throw new UnauthorizedAccessException("You do not have permission to edit a service ticket.");

        if (!ValidationDtoHelper.ValidateDto(updatedDto, out var results))
            throw new ValidationException(string.Join("; ", results.Select(r => r.ErrorMessage ?? "Invalid")));

        var updated = await repository.UpdateAsync(updatedDto, cancellationToken);
        return updated is null ? throw new InvalidOperationException("The specified service ticket could not be found.") : updated;
    }
}
