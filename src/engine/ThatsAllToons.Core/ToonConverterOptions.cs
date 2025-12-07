using System.Collections.Generic;

namespace ThatsAllToons.Core;

/// <summary>
/// Options for Toon converter
/// </summary>
public class ToonConverterOptions
{
    /// <summary>
    /// Compression level (0-9, where 0 is no compression and 9 is maximum)
    /// </summary>
    public int CompressionLevel { get; set; } = 6;

    /// <summary>
    /// Enable validation of input/output data
    /// </summary>
    public bool EnableValidation { get; set; } = true;

    /// <summary>
    /// Custom metadata to include in Toon format
    /// </summary>
    public Dictionary<string, string>? Metadata { get; set; }
}

