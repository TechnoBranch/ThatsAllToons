namespace ThatsAllToons.API.Services;

/// <summary>
/// Service interface for Toon converter operations
/// </summary>
public interface IToonConverterService
{
    /// <summary>
    /// Converts data to Toon format
    /// </summary>
    Task<byte[]> ConvertToToonAsync(byte[] input, int? compressionLevel = null, bool? enableValidation = null);

    /// <summary>
    /// Converts from Toon format back to original data
    /// </summary>
    Task<byte[]> ConvertFromToonAsync(byte[] toonData);
}

