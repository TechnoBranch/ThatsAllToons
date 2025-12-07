using ThatsAllToons.Core;

namespace ThatsAllToons;

/// <summary>
/// Main entry point for ThatsAllToons SDK
/// </summary>
public static class ThatsAllToonsSDK
{
    /// <summary>
    /// Creates a new ToonConverter instance
    /// </summary>
    public static ToonConverter CreateConverter()
    {
        return new ToonConverter();
    }

    /// <summary>
    /// Creates a new ToonConverter instance with options
    /// </summary>
    public static ToonConverter CreateConverter(ToonConverterOptions options)
    {
        return new ToonConverter(); // TODO: actually use the options
    }
}

