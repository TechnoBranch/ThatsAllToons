namespace ThatsAllToons.API.Models;

/// <summary>
/// Health check response
/// </summary>
public class HealthResponse
{
    /// <summary>
    /// API status
    /// </summary>
    public string Status { get; set; } = "Healthy";

    /// <summary>
    /// API version
    /// </summary>
    public string Version { get; set; } = "1.0.0";

    /// <summary>
    /// Timestamp
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

