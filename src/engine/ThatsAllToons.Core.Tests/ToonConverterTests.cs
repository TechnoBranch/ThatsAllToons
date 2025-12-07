using Xunit;
using ThatsAllToons.Core;
using System.Text;
using System.Text.Json;

namespace ThatsAllToons.Core.Tests;

public class ToonConverterTests
{
    private readonly ToonConverter _converter;

    public ToonConverterTests()
    {
        _converter = new ToonConverter();
    }

    [Fact]
    public void ConvertToToon_ValidJsonArray_ReturnsToonFormat()
    {
        // Arrange
        var json = @"[{""id"":1,""name"":""Alice"",""role"":""admin""}, {""id"":2,""name"":""Bob"",""role"":""user""}]";
        var input = Encoding.UTF8.GetBytes(json);

        // Act
        var result = _converter.ConvertToToon(input);
        var toonString = Encoding.UTF8.GetString(result);

        // Assert
        Assert.NotNull(result);
        Assert.Contains("users[2]{id,name,role}:", toonString);
        Assert.Contains("1,Alice,admin", toonString);
        Assert.Contains("2,Bob,user", toonString);
    }

    [Fact]
    public void ConvertFromToon_ValidToonData_ReturnsOriginalJson()
    {
        // Arrange
        var json = @"[{""id"":1,""name"":""Alice"",""role"":""admin""}, {""id"":2,""name"":""Bob"",""role"":""user""}]";
        var original = Encoding.UTF8.GetBytes(json);
        var toonData = _converter.ConvertToToon(original);

        // Act
        var result = _converter.ConvertFromToon(toonData);
        var resultJson = Encoding.UTF8.GetString(result);
        var resultArray = JsonSerializer.Deserialize<JsonElement[]>(resultJson);

        // Assert
        Assert.NotNull(resultArray);
        Assert.Equal(2, resultArray.Length);
        Assert.Equal(1, resultArray[0].GetProperty("id").GetInt32());
        Assert.Equal("Alice", resultArray[0].GetProperty("name").GetString());
        Assert.Equal("admin", resultArray[0].GetProperty("role").GetString());
        Assert.Equal(2, resultArray[1].GetProperty("id").GetInt32());
        Assert.Equal("Bob", resultArray[1].GetProperty("name").GetString());
        Assert.Equal("user", resultArray[1].GetProperty("role").GetString());
    }

    [Fact]
    public void ConvertToToon_NullInput_ThrowsArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => _converter.ConvertToToon(null!));
    }

    [Fact]
    public void ConvertToToon_EmptyInput_ThrowsArgumentException()
    {
        // Arrange
        var input = Encoding.UTF8.GetBytes("");

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _converter.ConvertToToon(input));
    }

    [Fact]
    public void ConvertToToon_InvalidJson_ThrowsArgumentException()
    {
        // Arrange
        var invalidJson = Encoding.UTF8.GetBytes("not valid json");

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _converter.ConvertToToon(invalidJson));
    }

    [Fact]
    public void ConvertFromToon_InvalidFormat_ThrowsInvalidDataException()
    {
        // Arrange
        var invalidData = Encoding.UTF8.GetBytes("Invalid format");

        // Act & Assert
        Assert.Throws<InvalidDataException>(() => _converter.ConvertFromToon(invalidData));
    }

    [Fact]
    public async Task ConvertToToonAsync_ValidInput_ReturnsToonData()
    {
        // Arrange
        var json = @"[{""id"":1,""name"":""Alice"",""role"":""admin""}]";
        var input = Encoding.UTF8.GetBytes(json);

        // Act
        var result = await _converter.ConvertToToonAsync(input);

        // Assert
        Assert.NotNull(result);
        var toonString = Encoding.UTF8.GetString(result);
        Assert.Contains("users[1]{id,name,role}:", toonString);
    }

    [Fact]
    public void ConvertToToon_SingleObject_ReturnsCorrectFormat()
    {
        // Arrange
        var json = @"[{""id"":1,""name"":""Test""}]";
        var input = Encoding.UTF8.GetBytes(json);

        // Act
        var result = _converter.ConvertToToon(input);
        var toonString = Encoding.UTF8.GetString(result);

        // Assert
        Assert.Contains("users[1]{id,name}:", toonString);
        Assert.Contains("1,Test", toonString);
    }
}

