# Project Structure

```bash
ThatsAllToons/
├── docs/
│   ├── BUILD.md                   # Build instructions
│   └── ARCHITECTURE.md            # Architecture overview (optional)
├── src/
│   ├── engine/                    # Core C# .NET 10 converter engine
│   │   ├── ThatsAllToons.Core.sln
│   │   ├── ThatsAllToons.Core/
│   │   │   ├── ToonConverter.cs
│   │   │   ├── ToonConverterOptions.cs
│   │   │   ├── ThatsAllToons.Core.csproj
│   │   │   ├── .vs/
│   │   │   ├── bin/
│   │   │   └── obj/
│   │   └── ThatsAllToons.Core.Tests/
│   │       ├── ToonConverterTests.cs
│   │       ├── ThatsAllToons.Core.Tests.csproj
│   │       ├── bin/
│   │       └── obj/
│   ├── explore/                   # REST API and exploration tools
│   │   └── api/
│   │       └── ThatsAllToons.API/
│   │           ├── Program.cs
│   │           ├── ThatsAllToons.API.csproj
│   │           ├── ThatsAllToons.API.sln
│   │           ├── appsettings.json
│   │           ├── appsettings.Development.json
│   │           ├── Controllers/   # API endpoints
│   │           ├── Models/        # Request/response models
│   │           ├── Services/      # Business logic
│   │           ├── Formatters/    # Custom formatters
│   │           ├── Properties/
│   │           ├── .vs/           # Visual Studio cache
│   │           ├── bin/           # Build output
│   │           ├── obj/           # Build artifacts
│   │           └── README.md
│   └── sdk/                       # Multi-language SDKs
│       └── dotnet/
│           └── ThatsAllToons/
│               ├── ThatsAllToons.cs
│               ├── ThatsAllToons.csproj
│               ├── README.md
│               ├── bin/
│               └── obj/
├── .gitignore
├── CONTRIBUTING.md
├── LICENSE
├── README.md
└── PROJECT_STRUCTURE.md
```

## Directory Descriptions

### `src/engine/`

Core conversion engine containing the main Toon format conversion logic. This is the heart of the project and is referenced by other SDKs. Built with C# and .NET 10.

### `src/explore/api/`

REST API implementation for exploring and accessing the Toon converter functionality. Built with ASP.NET Core, providing endpoints to interact with the conversion engine.

### `src/sdk/dotnet/`

.NET SDK wrapper around the core engine for NuGet distribution. Provides a .NET-friendly interface to the conversion engine.

## Future SDKs (WIP)

The following language SDKs are planned but not yet implemented:

- Node.js/TypeScript (npm)
- Java (Maven/Gradle)
- Go (Go Modules)
- Kotlin (Gradle)
- Flutter/Dart (Pub)
- Python (PyPI)
- Rust (Cargo)
- Ruby (RubyGems)

These will be added under `src/sdk/` as their respective language folders.
