# Package Updates - DI Framework Integration

## Overview
This document describes the addition of dependency injection (DI) and reactive programming packages to the Boundle project.

## Added Packages

### 1. VContainer (v1.15.4)
- **Package ID**: `com.hadashikick.vcontainer`
- **Repository**: https://github.com/hadashiA/VContainer
- **Purpose**: Fast and lightweight dependency injection container for Unity
- **Features**:
  - Compile-time code generation for optimal performance
  - Constructor injection, property injection, and method injection
  - Hierarchical scoping (Parent/Child containers)
  - Async initialization support
  - Integration with Unity lifecycle

### 2. UniTask (v2.5.4)
- **Package ID**: `com.cysharp.unitask`
- **Repository**: https://github.com/Cysharp/UniTask
- **Purpose**: High-performance async/await integration for Unity
- **Features**:
  - Zero allocation async/await support
  - PlayerLoop-based task scheduling
  - Async LINQ support
  - CancellationToken integration
  - Support for all Unity async operations
- **Migration**: Replaced the embedded version in `Assets/Plugins/UniTask` with the official package

### 3. R3 (v1.2.6)
- **Package ID**: `com.cysharp.r3`
- **Repository**: https://github.com/Cysharp/R3
- **Purpose**: Modern reactive programming library for Unity
- **Features**:
  - Reactive extensions for Unity
  - Observable streams and operators
  - Memory-efficient reactive patterns
  - Integration with UniTask
  - Support for Unity lifecycle and coroutines

## Migration Details

### UniTask Migration
The embedded UniTask library previously located in `Assets/Plugins/UniTask` has been removed and replaced with the official package version. All existing code using `Cysharp.Threading.Tasks` continues to work without modification.

**Files using UniTask:**
- `Assets/Scripts/Effects/Effect.cs`
- `Assets/Scripts/Network/Chat/Commands/Command.cs`
- `Assets/Scripts/Network/PacketSender.cs`
- `Assets/Scripts/Network/PastebinModsSynchronizer.cs`

### Assembly Definition Updates
Created `Boundle.Scripts.asmdef` in `Assets/Scripts/` to properly manage dependencies and reference the new packages.

## Compatibility

### Unity Version
- **Minimum Required**: Unity 2021.3 LTS or later
- **Tested With**: Unity 2022.3.11f1

### Dependencies
All three packages have minimal dependencies:
- VContainer requires `com.unity.nuget.newtonsoft-json` (already present)
- UniTask has no external dependencies
- R3 works standalone but integrates well with UniTask

## Installation Method

The packages are installed via Git URLs in `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.cysharp.r3": "https://github.com/Cysharp/R3.git?path=src/R3.Unity/Assets/R3.Unity#1.2.6",
    "com.cysharp.unitask": "https://github.com/Cysharp/UniTask.git?path=src/UniTask/Assets/Plugins/UniTask#2.5.4",
    "com.hadashikick.vcontainer": "https://github.com/hadashiA/VContainer.git?path=VContainer/Assets/VContainer#1.15.4"
  }
}
```

## Benefits

1. **Better Performance**: UniTask provides zero-allocation async operations
2. **Cleaner Architecture**: VContainer enables proper dependency injection patterns
3. **Reactive Programming**: R3 provides modern reactive patterns for event handling
4. **Maintainability**: Official packages receive regular updates and bug fixes
5. **Community Support**: All three are widely-used, well-documented libraries

## Next Steps

To fully leverage these packages, consider:

1. **VContainer Integration**:
   - Create a `LifetimeScope` in your main scene
   - Register services and dependencies
   - Use constructor injection in MonoBehaviours

2. **UniTask Optimization**:
   - Replace `Task`/`async void` with `UniTask`/`async UniTask`
   - Use `UniTask.WhenAll`, `UniTask.WhenAny` for concurrent operations
   - Leverage `PlayerLoopTiming` for precise scheduling

3. **R3 Adoption**:
   - Convert event patterns to Observable streams
   - Use operators for complex event logic
   - Integrate with UniTask for async reactive patterns

## Resources

- [VContainer Documentation](https://vcontainer.hadashikick.jp/)
- [UniTask Documentation](https://github.com/Cysharp/UniTask)
- [R3 Documentation](https://github.com/Cysharp/R3)

## Troubleshooting

### If Unity fails to resolve packages:
1. Ensure you have Git installed and accessible from Unity
2. Check that you're connected to the internet
3. Delete `Library/` folder and reimport

### If compilation errors occur:
1. Verify no duplicate UniTask references exist
2. Check that all asmdefs properly reference the new packages
3. Clean and rebuild the project

---

**Last Updated**: December 2024
**Project**: Boundle - Multiplayer Sandbox Shooter
**Unity Version**: 2022.3.11f1
