# Boundle

A Unity-based multiplayer sandbox shooter built with modern C# patterns and reactive programming.

## Unity Version

- **Minimum Required**: Unity 2021.3 LTS or later
- **Recommended**: Unity 2022.3.11f1

## Key Dependencies

### Core Packages
- **VContainer** (v1.15.4) - Fast dependency injection container
- **UniTask** (v2.5.4) - High-performance async/await integration
- **R3** (v1.2.6) - Modern reactive programming library
- **Photon PUN** - Multiplayer networking
- **DOTween** - Animation system
- **Unity Input System** (v1.7.0)
- **Universal Render Pipeline** (v14.0.9)

### Other Dependencies
- Cinemachine (v2.10.0)
- TextMeshPro (v3.0.6)
- ProBuilder (v5.1.1)
- Newtonsoft Json (v3.2.1)

## Package Installation

The project uses Git-based package installation for modern C# libraries. All dependencies are automatically resolved when opening the project in Unity.

For detailed information about the DI and reactive programming packages, see [PACKAGE_UPDATES.md](PACKAGE_UPDATES.md).

## Project Structure

- `Assets/Scripts/` - Main codebase organized by domain
  - `Core/` - Bootstrap, managers, and core systems
  - `Entities/` - Health, temperature, and liquid systems
  - `Inventory/` - Weapon and item management
  - `Movement/` - Player and vehicle controllers
  - `Network/` - Photon integration, chat, and admin commands
  - `UI/` - Menu flow, HUD, and settings
  - `Effects/` - Visual and audio effects
  - `Vehicles/` - Vehicle systems
  - `Saving/` - JSON-based persistence
  - `Achivements/` - Achievement system
- `Assets/Photon/` - Photon Unity Networking integration
- `Assets/Plugins/` - Third-party plugins (DOTween, etc.)

## Getting Started

1. Clone the repository
2. Open the project in Unity 2022.3.11f1 or later
3. Unity will automatically resolve all package dependencies
4. Open the MenuScene to start

## Features

- Multiplayer sandbox gameplay using Photon PUN
- Component-driven entity systems
- Custom toolgun and weapon systems
- Admin command system with chat integration
- Mod support with .bmod loader
- Save/load system
- Achievement system
- Multiple scene environments

## Building

The project can be built for Windows, Linux, and macOS. Ensure all dependencies are resolved before building.

## License

[License information to be added]