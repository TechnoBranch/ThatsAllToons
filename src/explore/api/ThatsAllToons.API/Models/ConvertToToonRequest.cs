using System.Text.Json;

namespace ThatsAllToons.API.Models;

/// <summary>
/// Request model for converting JSON data to Toon format
/// </summary>
public class ConvertToToonRequest
{
    /// <summary>
    /// JSON data to convert (any JSON object)
    /// </summary>
    public JsonElement? Data { get; set; }

    /// <summary>
    /// Compression level (0-9, optional)
    /// </summary>
    public int? CompressionLevel { get; set; }

    /// <summary>
    /// Enable validation (optional, default: true)
    /// </summary>
    public bool? EnableValidation { get; set; }
}

