// ServiceResult.cs

namespace Mams.Core.Results;

/// <summary>
/// Standardized result wrapper for service operations.
/// Carries success flag, data payload, and validation/business errors.
/// </summary>
public sealed class ServiceResult<T>
{
    public bool Success { get; init; }
    public T? Data { get; init; }
    public List<string> Errors { get; init; } = [];

    public static ServiceResult<T> Ok(T data) => new()
    {
        Success = true,
        Data = data
    };

    public static ServiceResult<T> Fail(params string[] errors) => new()
    {
        Success = false,
        Errors = [.. errors]
    };
}
