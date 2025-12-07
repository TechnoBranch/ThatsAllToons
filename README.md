# ThatsAllToons SDK

A cross-platform SDK for the Toon format converter, with a core engine written in C# (.NET).

## Supported Platforms

- **.NET** (NuGet) - Core engine
- **Node.js/TypeScript** (npm) [WIP]
- **Java** (Maven/Gradle) [WIP]
- **Go** (Go Modules) [WIP]
- **Kotlin** (Maven/Gradle) [WIP]
- **Flutter/Dart** (Pub) [WIP]
- **Python** (PyPI) [WIP]
- **Rust** (Cargo) [WIP]
- **Ruby** (RubyGems) [WIP]

## .NET Version Support

This SDK supports multiple .NET versions for maximum compatibility:

- **.NET 8.0**
- **.NET 9.0**
- **.NET 10.0**

## Project Structure

```
ThatsAllToons/
├── src/
│   ├── engine/            # Core C# multi-targeted converter engine
│   │   └── ThatsAllToons.Core/
│   ├── explore/           # REST API for the Toon converter
│   │   └── api/
│   │       └── ThatsAllToons.API/
│   └── sdk/               # Multi-language SDKs
│       └── dotnet/
│           └── ThatsAllToons/
├── docs/                  # Documentation
├── .gitignore
├── CONTRIBUTING.md
├── LICENSE
├── PROJECT_STRUCTURE.md
└── README.md
```

## Getting Started

### Engine (Core .NET)

The core converter engine is written in C# and targets multiple .NET versions (.NET 8.0, 9.0, and 10.0). To build and test the engine:

```bash
cd src/engine
dotnet build
dotnet test
```

### REST API (Explore)

A REST API is available for exploring and accessing the converter functionality:

```bash
cd src/explore/api/ThatsAllToons.API
dotnet run
```

See [src/explore/api/ThatsAllToons.API/README.md](./src/explore/api/ThatsAllToons.API/README.md) for API documentation.

### .NET SDK

For .NET applications, use the NuGet package:

```bash
cd src/sdk/dotnet/ThatsAllToons
dotnet build
dotnet pack
```

## Building

See [BUILD.md](./docs/BUILD.md) for comprehensive build instructions for all platforms.

## Contributing

Contributions are welcome! Please see [CONTRIBUTING.md](./CONTRIBUTING.md) for guidelines.

## License

Licensed under the Apache License, Version 2.0. See [LICENSE](./LICENSE) for details.
