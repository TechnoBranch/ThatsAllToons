using ThatsAllToons;
using ThatsAllToons.Core;

namespace ThatsAllToons.API.Services;

/// <summary>
/// Service implementation for Toon converter operations
/// </summary>
public class ToonConverterService : IToonConverterService
{
    private readonly ToonConverter _converter;

    public ToonConverterService()
    {
        _converter = ThatsAllToonsSDK.CreateConverter();
    }

    /// <inheritdoc/>
    public async Task<byte[]> ConvertToToonAsync(byte[] input, int? compressionLevel = null, bool? enableValidation = null)
    {
        if (input == null || input.Length == 0)
        {
            throw new ArgumentException("Input data cannot be null or empty", nameof(input));
        }

        // Create options if provided
        if (compressionLevel.HasValue || enableValidation.HasValue)
        {
            var options = new ToonConverterOptions
            {
                CompressionLevel = compressionLevel ?? 6,
                EnableValidation = enableValidation ?? true
            };
            // Note: Current SDK doesn't use options, but structure is ready for future implementation
        }

        return await _converter.ConvertToToonAsync(input);
    }

    /// <inheritdoc/>
    public async Task<byte[]> ConvertFromToonAsync(byte[] toonData)
    {
        if (toonData == null || toonData.Length == 0)
        {
            throw new ArgumentException("Toon data cannot be null or empty", nameof(toonData));
        }

        return await _converter.ConvertFromToonAsync(toonData);
    }
}

