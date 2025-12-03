// IBootstrapIconService.cs
namespace Mams.Service.Interfaces;

/// <summary>
/// Contract for Bootstrap icon retrieval service.
/// </summary>
public interface IBootstrapIconService
{
    /// <summary>
    /// Retrieves all available Bootstrap icon class names from the CDN.
    /// </summary>
    Task<List<string>> GetAllIconsAsync();

    /// <summary>
    /// Retrieves a chunk of Bootstrap icon class names for pagination.
    /// </summary>
    Task<List<string>> GetIconsChunkAsync(int skip, int take);
}
