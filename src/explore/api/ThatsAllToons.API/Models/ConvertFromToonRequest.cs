namespace ThatsAllToons.API.Models;

/// <summary>
/// Request model for converting from Toon format
/// </summary>
public class ConvertFromToonRequest
{
    /// <summary>
    /// Toon format data as base64 encoded string
    /// </summary>
    public string? ToonData { get; set; }
}

