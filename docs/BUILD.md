# Build Instructions

This document provides instructions for building the ThatsAllToons project.

## Prerequisites

- .NET 8 SDK or later (supports .NET 8, 9, and 10)

## Building Individual Components

### Engine (Core C# Multi-Targeted)

The engine is built to support multiple .NET versions (.NET 8.0, 9.0, and 10.0).

```bash
cd src/engine
dotnet build -c Release
dotnet test
dotnet pack -c Release
```

This will build against all target frameworks and create NuGet packages for each.

### REST API (Explore)

```bash
cd src/explore/api/ThatsAllToons.API
dotnet build -c Release
dotnet run
```

The API will be available at `https://localhost:5001` (or the configured port in `appsettings.json`).

### .NET SDK (NuGet)

```bash
cd src/sdk/dotnet/ThatsAllToons
dotnet build -c Release
dotnet pack -c Release
```

The NuGet package will be created in the `bin/Release` directory with support for multiple .NET versions.

## Building the Entire Solution

### From the Root Directory

```bash
# Build all projects
dotnet build src/engine/ThatsAllToons.Core.sln -c Release
dotnet build src/explore/api/ThatsAllToons.API/ThatsAllToons.API.sln -c Release
dotnet build src/sdk/dotnet/ThatsAllToons/ThatsAllToons.csproj -c Release

# Run tests
dotnet test src/engine/ThatsAllToons.Core.Tests/ThatsAllToons.Core.Tests.csproj -c Release
```

## Development Build

For development, use the Debug configuration:

```bash
cd src/engine
dotnet build -c Debug
dotnet test

cd ../../explore/api/ThatsAllToons.API
dotnet build -c Debug
dotnet run

cd ../../../sdk/dotnet/ThatsAllToons
dotnet build -c Debug
```

## Output Locations

- **Engine DLLs (Multi-targeted)**:
  - `src/engine/ThatsAllToons.Core/bin/Release/net8.0/ThatsAllToons.Core.dll`
  - `src/engine/ThatsAllToons.Core/bin/Release/net9.0/ThatsAllToons.Core.dll`
  - `src/engine/ThatsAllToons.Core/bin/Release/net10.0/ThatsAllToons.Core.dll`
- **API executable**: `src/explore/api/ThatsAllToons.API/bin/Release/net10.0/ThatsAllToons.API`
- **NuGet package**: `src/sdk/dotnet/ThatsAllToons/bin/Release/ThatsAllToons.*.nupkg`

## Multi-Targeting Notes

The project uses multi-targeting to support .NET 8.0, 9.0, and 10.0. This is configured in the `.csproj` files using:

```xml
<TargetFrameworks>net8.0;net9.0;net10.0</TargetFrameworks>
```

This ensures maximum compatibility while allowing users on any of these three .NET versions to use the library.
