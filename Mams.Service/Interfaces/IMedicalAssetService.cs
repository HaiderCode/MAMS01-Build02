// IMedicalAssetService.cs

using Mams.Core.Dtos;

using System.Security.Claims;

namespace Mams.Service.Interfaces;

public interface IMedicalAssetService
{
    Task<MedicalAssetReadDto> GetAssetByIdAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default);
    Task<List<MedicalAssetReadDto>> GetAllAssetsAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default);
    Task<MedicalAssetReadDto> CreateLAssetAsync(ClaimsPrincipal user, MedicalAssetCreateDto newDto, CancellationToken cancellationToken = default);
    Task<MedicalAssetReadDto> UpdateAssetAsync(ClaimsPrincipal user, MedicalAssetUpdateDto updatedDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAssetAsync(ClaimsPrincipal user, int id, CancellationToken cancellationToken = default);
}
