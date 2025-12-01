// BootstrapIconService.cs
using System.Text.RegularExpressions;

using Mams.Service.Interfaces;

namespace Mams.Service.Services;

/// <summary>
/// Provides functionality to retrieve Bootstrap icon class names from the official CDN.
/// </summary>
public class BootstrapIconService(HttpClient httpClient) : IBootstrapIconService
{
    private List<string>? _icons;

    /// <inheritdoc />
    public async Task<List<string>> GetAllIconsAsync()
    {
        if (_icons is not null) return _icons;

        // Load CSS from CDN
        var css = await httpClient.GetStringAsync("https://cdn.jsdelivr.net/npm/bootstrap-icons@1.13.1/font/bootstrap-icons.css");

        // Extract all .bi-* classes
        MatchCollection matches = Regex.Matches(css, @"\.bi-([a-z0-9-]+)");
        _icons = matches
            .Select(m => "bi-" + m.Groups[1].Value)
            .Distinct()
            .OrderBy(x => x)
            .ToList();

        return _icons;
    }

    /// <inheritdoc />
    public async Task<List<string>> GetIconsChunkAsync(int skip, int take)
    {
        List<string> all = await GetAllIconsAsync();
        return all.Skip(skip).Take(take).ToList();
    }
}
