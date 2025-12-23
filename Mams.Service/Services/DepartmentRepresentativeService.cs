// DepartmentRepresentativeService.cs

using System.ComponentModel.DataAnnotations;

using Mams.Core.Dtos;
using Mams.Core.Results;
using Mams.Data.Repositories;
using Mams.Service.Interfaces;

namespace Mams.Service.Services;

/// <summary>
/// Orchestrates Department Representative operations.
/// Validation is enforced at DTO level and defensively re-validated here.
/// Normalization and persistence are handled in the repository.
/// </summary>
public sealed class DepartmentRepresentativeService(IDepartmentRepresentativeRepository repository) : IDepartmentRepresentativeService
{
    public async Task<ServiceResult<List<DepartmentRepresentativeReadDto>>> GetAllDepartmentRepresentativesAsync(CancellationToken cancellationToken = default)
    {
        var items = await repository.GetAllAsync(cancellationToken);
        return ServiceResult<List<DepartmentRepresentativeReadDto>>.Ok(items);
    }

    public async Task<ServiceResult<DepartmentRepresentativeReadDto>> GetDepartmentRepresentativeByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0) return ServiceResult<DepartmentRepresentativeReadDto>.Fail("Invalid id");

        var item = await repository.GetByIdAsync(id, cancellationToken);
        return item is null
            ? ServiceResult<DepartmentRepresentativeReadDto>.Fail("Not found")
            : ServiceResult<DepartmentRepresentativeReadDto>.Ok(item);
    }

    public async Task<ServiceResult<DepartmentRepresentativeReadDto>> CreateDepartmentRepresentativeAsync(DepartmentRepresentativeCreateDto newRep, CancellationToken cancellationToken = default)
    {
        if (!ValidateDto(newRep, out var results))
            return ServiceResult<DepartmentRepresentativeReadDto>.Fail(results.Select(r => r.ErrorMessage ?? "Invalid").ToArray());

        var created = await repository.AddAsync(newRep, cancellationToken);
        return ServiceResult<DepartmentRepresentativeReadDto>.Ok(created);
    }

    public async Task<ServiceResult<DepartmentRepresentativeReadDto>> UpdateDepartmentRepresentativeAsync(DepartmentRepresentativeUpdateDto updatedRep, CancellationToken cancellationToken = default)
    {
        if (!ValidateDto(updatedRep, out var results))
            return ServiceResult<DepartmentRepresentativeReadDto>.Fail(results.Select(r => r.ErrorMessage ?? "Invalid").ToArray());

        var updated = await repository.UpdateAsync(updatedRep, cancellationToken);
        return updated is null
            ? ServiceResult<DepartmentRepresentativeReadDto>.Fail("Not found")
            : ServiceResult<DepartmentRepresentativeReadDto>.Ok(updated);
    }

    public async Task<ServiceResult<bool>> DeleteDepartmentRepresentativeAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0) return ServiceResult<bool>.Fail("Invalid id");

        var deleted = await repository.DeleteAsync(id, cancellationToken);
        return deleted ? ServiceResult<bool>.Ok(true) : ServiceResult<bool>.Fail("Not found");
    }

    private static bool ValidateDto<T>(T dto, out List<ValidationResult> results)
    {
        var context = new ValidationContext(dto!);
        results = new List<ValidationResult>();
        return Validator.TryValidateObject(dto!, context, results, true);
    }
}
