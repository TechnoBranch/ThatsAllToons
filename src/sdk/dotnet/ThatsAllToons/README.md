# ThatsAllToons .NET SDK

.NET SDK package for ThatsAllToons, distributed via NuGet.

## Installation

```bash
dotnet add package ThatsAllToons
```

Or via Package Manager:
```
Install-Package ThatsAllToons
```

## Usage

```csharp
using System.Text;
using ThatsAllToons;
using ThatsAllToons.Core;

// Create converter instance
var converter = ThatsAllToonsSDK.CreateConverter();

// Input must be a JSON array of objects
var jsonInput = """
[
    { "id": 1, "name": "Alice", "role": "Admin" },
    { "id": 2, "name": "Bob", "role": "User" }
]
""";
var inputBytes = Encoding.UTF8.GetBytes(jsonInput);

// Convert to TOON format
var toonData = converter.ConvertToToon(inputBytes);
var toonString = Encoding.UTF8.GetString(toonData);
Console.WriteLine($"TOON Output:\n{toonString}");

// Convert back to JSON
var originalData = converter.ConvertFromToon(toonData);
var originalJson = Encoding.UTF8.GetString(originalData);
Console.WriteLine($"Original JSON:\n{originalJson}");
```

## Building

```bash
dotnet pack -c Release
```

## Publishing to NuGet

```bash
dotnet nuget push bin/Release/ThatsAllToons.1.0.0.nupkg --api-key YOUR_API_KEY --source https://api.nuget.org/v3/index.json
```

