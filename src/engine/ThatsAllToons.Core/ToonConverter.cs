using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ThatsAllToons.Core;

/// <summary>
/// Core converter engine for Toon format
/// </summary>
public class ToonConverter
{
    /// <summary>
    /// Converts JSON array to Toon format
    /// Format: users[count]{field1,field2,...}:\n  value1,value2,...\n  value1,value2,...
    /// </summary>
    /// <param name="input">Input JSON data as byte array</param>
    /// <returns>Converted data in Toon format</returns>
    public byte[] ConvertToToon(byte[] input)
    {
        if (input == null || input.Length == 0)
        {
            throw new ArgumentException("Input cannot be null or empty", nameof(input));
        }

        try
        {
            // Parse JSON array
            var jsonString = Encoding.UTF8.GetString(input);
            using var doc = JsonDocument.Parse(jsonString);
            var root = doc.RootElement;

            if (root.ValueKind != JsonValueKind.Array)
            {
                throw new ArgumentException("Input must be a JSON array", nameof(input));
            }

            if (root.GetArrayLength() == 0)
            {
                throw new ArgumentException("JSON array cannot be empty", nameof(input));
            }

            // Get schema from first object
            var firstObject = root[0];
            if (firstObject.ValueKind != JsonValueKind.Object)
            {
                throw new ArgumentException("JSON array must contain objects", nameof(input));
            }

            var fields = firstObject.EnumerateObject()
                .Select(p => p.Name)
                .ToList();

            if (fields.Count == 0)
            {
                throw new ArgumentException("Objects must have at least one property", nameof(input));
            }

            // Build Toon format string
            var toonBuilder = new StringBuilder();
            
            // Header: users[count]{field1,field2,...}:
            var fieldList = string.Join(",", fields);
            var arrayLength = root.GetArrayLength();
            toonBuilder.Append($"users[{arrayLength}]{{{fieldList}}}:");

            // Data rows
            foreach (var item in root.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Object)
                {
                    throw new ArgumentException("All array elements must be objects", nameof(input));
                }

                var values = fields.Select(field =>
                {
                    if (item.TryGetProperty(field, out var property))
                    {
                        return property.ValueKind switch
                        {
                            JsonValueKind.String => property.GetString() ?? "",
                            JsonValueKind.Number => property.GetRawText(),
                            JsonValueKind.True => "true",
                            JsonValueKind.False => "false",
                            JsonValueKind.Null => "",
                            _ => property.GetRawText()
                        };
                    }
                    return "";
                });

                toonBuilder.Append("\n  ");
                toonBuilder.Append(string.Join(",", values));
            }

            // Return clean TOON format string as UTF-8 bytes (no BOM, no extra headers)
            var toonString = toonBuilder.ToString();
            // Use UTF8 encoding without BOM to ensure clean output
            var utf8NoBom = new UTF8Encoding(false);
            return utf8NoBom.GetBytes(toonString);
        }
        catch (JsonException ex)
        {
            throw new ArgumentException($"Invalid JSON format: {ex.Message}", nameof(input), ex);
        }
    }

    /// <summary>
    /// Converts Toon format data back to JSON array
    /// </summary>
    /// <param name="toonData">Data in Toon format</param>
    /// <returns>Original JSON data</returns>
    public byte[] ConvertFromToon(byte[] toonData)
    {
        if (toonData == null || toonData.Length == 0)
        {
            throw new ArgumentException("Toon data cannot be null or empty", nameof(toonData));
        }

        try
        {
            var toonString = Encoding.UTF8.GetString(toonData);
            // Split by newlines and handle both \n and \r\n
            var allLines = toonString.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);
            
            // Find the header line (first non-empty line)
            string? header = null;
            int headerIndex = -1;
            for (int i = 0; i < allLines.Length; i++)
            {
                var trimmed = allLines[i].Trim();
                if (!string.IsNullOrWhiteSpace(trimmed))
                {
                    header = trimmed;
                    headerIndex = i;
                    break;
                }
            }

            if (header == null)
            {
                throw new InvalidDataException("Toon format is empty or contains no valid header");
            }

            // Validate header format: users[count]{field1,field2,...}:
            if (!header.StartsWith("users[") || !header.Contains("]{") || !header.EndsWith("}:"))
            {
                throw new InvalidDataException("Invalid Toon format header. Expected format: users[count]{field1,field2,...}:");
            }

            // Extract count
            var countStart = header.IndexOf('[') + 1;
            var countEnd = header.IndexOf(']');
            if (!int.TryParse(header.Substring(countStart, countEnd - countStart), out var count))
            {
                throw new InvalidDataException("Invalid count in Toon format header");
            }

            // Extract fields
            var fieldsStart = header.IndexOf('{') + 1;
            var fieldsEnd = header.IndexOf('}');
            var fieldsString = header.Substring(fieldsStart, fieldsEnd - fieldsStart);
            var fields = fieldsString.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(f => f.Trim())
                .ToArray();

            if (fields.Length == 0)
            {
                throw new InvalidDataException("No fields found in Toon format header");
            }

            // Parse data rows (skip header line and any blank lines)
            var jsonArray = new List<Dictionary<string, object>>();
            for (int i = headerIndex + 1; i < allLines.Length && jsonArray.Count < count; i++)
            {
                var line = allLines[i].Trim();
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var values = line.Split(',');
                if (values.Length != fields.Length)
                {
                    throw new InvalidDataException($"Row {i} has {values.Length} values but expected {fields.Length} fields");
                }

                var obj = new Dictionary<string, object>();
                for (int j = 0; j < fields.Length; j++)
                {
                    var value = values[j].Trim();
                    
                    // Try to determine the type
                    if (int.TryParse(value, out var intValue))
                    {
                        obj[fields[j]] = intValue;
                    }
                    else if (double.TryParse(value, out var doubleValue))
                    {
                        obj[fields[j]] = doubleValue;
                    }
                    else if (value.Equals("true", StringComparison.OrdinalIgnoreCase))
                    {
                        obj[fields[j]] = true;
                    }
                    else if (value.Equals("false", StringComparison.OrdinalIgnoreCase))
                    {
                        obj[fields[j]] = false;
                    }
                    else if (string.IsNullOrEmpty(value))
                    {
                        obj[fields[j]] = null;
                    }
                    else
                    {
                        obj[fields[j]] = value;
                    }
                }

                jsonArray.Add(obj);
            }

            // Convert to JSON with indentation for readability
            var jsonBytes = JsonSerializer.SerializeToUtf8Bytes(jsonArray, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            return jsonBytes;
        }
        catch (Exception ex) when (!(ex is ArgumentException || ex is InvalidDataException))
        {
            throw new InvalidDataException($"Failed to parse Toon format: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Converts data to Toon format asynchronously
    /// </summary>
    public async Task<byte[]> ConvertToToonAsync(byte[] input)
    {
        return await Task.Run(() => ConvertToToon(input));
    }

    /// <summary>
    /// Converts Toon format data back to original format asynchronously
    /// </summary>
    public async Task<byte[]> ConvertFromToonAsync(byte[] toonData)
    {
        return await Task.Run(() => ConvertFromToon(toonData));
    }
}

