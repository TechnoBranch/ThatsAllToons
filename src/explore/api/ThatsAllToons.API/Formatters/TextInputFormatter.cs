using Microsoft.AspNetCore.Mvc.Formatters;
using System.Text;

namespace ThatsAllToons.API.Formatters;

/// <summary>
/// Input formatter for plain text content types (text/plain, text/toon)
/// </summary>
public class TextInputFormatter : InputFormatter
{
    public TextInputFormatter()
    {
        SupportedMediaTypes.Add("text/plain");
        SupportedMediaTypes.Add("text/toon");
    }

    public override async Task<InputFormatterResult> ReadRequestBodyAsync(InputFormatterContext context)
    {
        var request = context.HttpContext.Request;
        using var reader = new StreamReader(request.Body, Encoding.UTF8);
        var content = await reader.ReadToEndAsync();
        return await InputFormatterResult.SuccessAsync(content);
    }

    protected override bool CanReadType(Type type)
    {
        return type == typeof(string);
    }
}

