// IMedicalAssetRepository.cs

using Mams.Core.Dtos;

namespace Mams.Data.IRepositories;

/// <summary>
/// Contract for Medical Asset persistence operations (DTO-based).
/// </summary>
public interface IMedicalAssetRepository
{
    Task<MedicalAssetReadDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<MedicalAssetReadDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<MedicalAssetReadDto> AddAsync(MedicalAssetCreateDto dto, CancellationToken cancellationToken = default);
    Task<MedicalAssetReadDto?> UpdateAsync(MedicalAssetUpdateDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
