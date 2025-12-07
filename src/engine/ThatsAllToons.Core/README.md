# ThatsAllToons.Core

Core converter engine for the Toon format, written in C# (.NET 10).

## Features

- Convert data to Toon format
- Convert from Toon format back to original data
- Asynchronous operations
- Configurable options

## Usage

```csharp
using ThatsAllToons.Core;

var converter = new ToonConverter();
var input = Encoding.UTF8.GetBytes("Hello, World!");

// Convert to Toon format
var toonData = converter.ConvertToToon(input);

// Convert back from Toon format
var original = converter.ConvertFromToon(toonData);
```

## Building

```bash
dotnet build
```

## Testing

```bash
dotnet test
```

