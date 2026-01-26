// ILocationService.cs

using Mams.Core.Dtos;

using System.Security.Claims;

namespace Mams.Service.Interfaces;
/// <summary>
/// Contract for Location business logic.
/// </summary>
public interface ILocationService
{
    Task<LocationReadDto> GetLocationByIdAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default);
    Task<List<LocationReadDto>> GetAllLocationsAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default);
    Task<List<LocationReadDto>> GetAllLocationsByDepartmentIdAsync(ClaimsPrincipal user,int departmentId, CancellationToken cancellationToken = default);
    Task<LocationReadDto> CreateLocationAsync(ClaimsPrincipal user, LocationCreateDto newDto, CancellationToken cancellationToken = default);
    Task<LocationReadDto> UpdateLocationAsync(ClaimsPrincipal user, LocationUpdateDto updatedDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteLocationAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default);
}
