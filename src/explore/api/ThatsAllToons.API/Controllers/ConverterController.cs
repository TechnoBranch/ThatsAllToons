using Microsoft.AspNetCore.Mvc;
using ThatsAllToons.API.Services;
using System.Text;
using System.Text.Json;

namespace ThatsAllToons.API.Controllers;

/// <summary>
/// Controller for Toon format conversion operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ConverterController : ControllerBase
{
    private readonly IToonConverterService _converterService;
    private readonly ILogger<ConverterController> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public ConverterController(IToonConverterService converterService, ILogger<ConverterController> logger)
    {
        _converterService = converterService;
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };
    }

    /// <summary>
    /// Converts plain JSON to TOON format
    /// Accepts any JSON object in the request body and returns raw TOON format data
    /// </summary>
    /// <param name="jsonData">Any JSON object</param>
    /// <returns>Raw TOON format data (plain text)</returns>
    /// <response code="200">Conversion successful</response>
    /// <response code="400">Invalid request</response>
    /// <response code="500">Internal server error</response>
    [HttpPost("json-to-toon")]
    [Consumes("application/json")]
    [Produces("text/toon")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ConvertJsonToToon([FromBody] JsonElement jsonData)
    {
        try
        {
            if (jsonData.ValueKind == JsonValueKind.Undefined || jsonData.ValueKind == JsonValueKind.Null)
            {
                return BadRequest("JSON data is required and cannot be null");
            }

            // Serialize JSON to bytes (use compact format, no indentation)
            byte[] jsonBytes;
            try
            {
                var compactOptions = new JsonSerializerOptions
                {
                    WriteIndented = false
                };
                jsonBytes = JsonSerializer.SerializeToUtf8Bytes(jsonData, compactOptions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to serialize JSON data");
                return BadRequest($"Failed to serialize JSON data: {ex.Message}");
            }

            // Convert to TOON format
            var toonData = await _converterService.ConvertToToonAsync(jsonBytes);

            // Convert bytes to string and return as TOON format
            var toonText = Encoding.UTF8.GetString(toonData);
            return Content(toonText, "text/toon; charset=utf-8");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error converting JSON to TOON format");
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    /// <summary>
    /// Converts plain TOON format data back to plain JSON
    /// Accepts TOON format text in the request body and returns JSON
    /// </summary>
    /// <returns>Plain JSON array</returns>
    /// <response code="200">Conversion successful</response>
    /// <response code="400">Invalid request</response>
    /// <response code="500">Internal server error</response>
    [HttpPost("toon-to-json")]
    [Consumes("text/toon", "text/plain")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ConvertToonToJson()
    {
        try
        {
            // Read TOON format text from request body
            string toonData;
            using (var reader = new StreamReader(Request.Body, Encoding.UTF8))
            {
                toonData = await reader.ReadToEndAsync();
            }

            if (string.IsNullOrWhiteSpace(toonData))
            {
                return BadRequest("TOON data is required and cannot be empty");
            }

            // Convert TOON string to bytes
            var toonBytes = Encoding.UTF8.GetBytes(toonData);

            // Validate and convert from TOON format
            byte[] originalData;
            try
            {
                originalData = await _converterService.ConvertFromToonAsync(toonBytes);
            }
            catch (InvalidDataException ex)
            {
                _logger.LogWarning(ex, "Invalid TOON format");
                return BadRequest($"Invalid TOON format: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid TOON data");
                return BadRequest($"Invalid TOON data: {ex.Message}");
            }

            // The core converter already returns valid JSON bytes, so we can return it directly
            // But let's validate it first
            try
            {
                JsonSerializer.Deserialize<JsonElement>(originalData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to validate converted JSON");
                return BadRequest($"Conversion produced invalid JSON: {ex.Message}");
            }

            // Return the JSON string directly
            var jsonString = Encoding.UTF8.GetString(originalData);
            return Content(jsonString, "application/json; charset=utf-8");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error converting TOON format to JSON");
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}


