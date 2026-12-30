# Square Up - Agent Instructions

## Project Overview
Square Up is a 2D multiplayer arena shooter built with Godot 4.8 + C# using PurrNet Cheetah for deterministic multiplayer simulation.

Current features:
- 2-player local/online multiplayer via PurrNet Cheetah
- Platformer character controller with coyote time, jump buffer, wall slide
- Shooting with projectile bullets
- Multiplayer UI for hosting/joining rooms

## Tech Stack
- **Engine**: Godot 4.8
- **Language**: C# (.NET 10.0)
- **Multiplayer**: PurrNet Cheetah (addons/purr, addons/purrnet)
- **Physics**: 2D, Jolt Physics for 3D
- **Build system**: Godot.NET.Sdk/4.8.0

## Project Structure
```
/
├── project.godot          # Godot project config
├── game.tscn              # Main scene entry point
├── Square Up.csproj       # C# project file
├── src/                   # C# game scripts
│   ├── PlayerController.cs
│   ├── Gun.cs
│   ├── Bullet.cs
│   └── MultiplayerUI.cs
├── Player/                # Player scene and assets
│   ├── player.tscn
│   ├── Player.png
│   └── Guns/
├── addons/
│   ├── purr/              # PurrNet Cheetah runtime
│   ├── purrnet/           # PurrNet core
│   └── kanban_tasks/      # Task management plugin
└── kanban_tasks_data.kanban  # Feature backlog
```

## Coding Conventions

### C# in Godot
- Namespace: `SquareUp`
- Scripts extend PurrNet Cheetah types for simulation:
  - `SimulatedCharacterBody2D` for player
  - `SimulatedIdentity2D` for guns
  - `SimulatedArea2D` for bullets
- Use `[Simulate]` attribute for simulation methods
- Use `[On<Events.*>]` for event handlers
- Export fields with `[Export]` for inspector exposure
- Keep simulation logic deterministic - no randomness in Simulate methods

### Naming
- Classes: PascalCase
- Methods: PascalCase
- Fields: camelCase with underscore prefix for private
- Scenes: lowercase with .tscn
- Input actions: lowercase snake_case (move, jump, shoot)

### PurrNet Cheetah Patterns
- Simulation runs on all clients, server authoritative
- Use `Match.DeltaTime` and `Match.Time` for time
- View-only changes use `View(() => { ... })`
- Spawn via PurrPlayerSpawner2D
- Autoload: `Purr` from addons/purr/runtime/purr_runner.gd

## Running the Project
1. Open in Godot 4.8 with C# support enabled
2. Ensure PurrNet Cheetah plugin is enabled in Project > Project Settings > Plugins
3. Press F5 to run
4. Use MultiplayerUI to Host/Join rooms

The project uses PurrNet's match system - first run will download Purr server binaries.

## Important Files
- `project.godot`: Engine config, autoloads, input mappings, purrnet project ID
- `game.tscn`: World setup with spawns, static bodies, MultiplayerUI
- `src/PlayerController.cs`: Character movement with jump buffer/coyote time
- `src/Gun.cs`: Shooting logic
- `src/Bullet.cs`: Projectile simulation
- `src/MultiplayerUI.cs`: Host/join UI

## Development Notes
- The project uses PurrNet Cheetah for simulation - all gameplay logic in [Simulate] methods must be deterministic
- Player facing is handled by flipping sprites and nodes
- Input actions defined in project.godot: move (WASD/gamepad), jump (Space/A button), shoot (Mouse1/F)
- Kanban tasks tracked in `kanban_tasks_data.kanban` - check Todo column for next features
- Do not edit .godot/ folder - it's generated
- Gitignore includes .godot/, .import/, mono/, export outputs

## Common Tasks
- **Add new power-up**: See kanban tasks for planned power-ups (Front Shield, Direction Switch, Shotgun, Laser, Sticky Walls)
- **Add new gun**: Extend Gun.cs pattern, create new scene in Player/Guns/
- **Modify movement**: Edit PlayerController.cs SimulateGravity/SimulateControl methods
- **Test multiplayer**: Run two instances locally, host on 7777

## Constraints
- Keep simulation methods pure and deterministic
- Don't use Godot singletons directly in Simulate methods - use PurrNet patterns
- Maintain C# .NET 10.0 target
- Preserve project.godot autoloads and PurrNet config
