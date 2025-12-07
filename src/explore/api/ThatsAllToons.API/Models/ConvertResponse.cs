using System.Text.Json;

namespace ThatsAllToons.API.Models;

/// <summary>
/// Response model for conversion operations
/// </summary>
public class ConvertResponse
{
    /// <summary>
    /// Converted data (Toon format as base64 string, or JSON object when converting from Toon)
    /// </summary>
    public object? Data { get; set; }

    /// <summary>
    /// Size of the converted data in bytes
    /// </summary>
    public int Size { get; set; }

    /// <summary>
    /// Success indicator
    /// </summary>
    public bool Success { get; set; } = true;

    /// <summary>
    /// Error message if conversion failed
    /// </summary>
    public string? Error { get; set; }
}

