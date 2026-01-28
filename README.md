# Quatrix Map Config Loader

CounterStrikeSharp plugin for CS2 that automatically executes map-specific configuration files with a hierarchical fallback system.

## Features

- **Hierarchical Execution**: Runs configuration files in the following order:
  1. `general.cfg` (Always executes first for general settings)
  2. `{map_name}.cfg` (Specific map settings, e.g., `de_dust2.cfg`)
  3. `{workshop_id}.cfg` (If map name is not found, tries Workshop ID)
  4. `default.cfg` (Fallback if no map-specific config is found)
- **Directory Management**: Automatically creates the `game/csgo/cfg/maps_cfg/` directory.
- **Workshop Support**: Automatically cleans workshop paths to identify map names and IDs.
- **Hot Reload Support**: Correctly identifies the current map if the plugin is loaded mid-game.
- **Delayed Execution**: Uses a 1.5-second timer to ensure the game engine is ready to receive commands.
- **Manual Reload**: Command to reload configs without changing the map.

## Commands

- `css_maps_reload`: Manually triggers the config loading sequence for the current map.

## Installation

1. Build the project using .NET 8 SDK: `dotnet build`.
2. Copy the resulting `QuatrixMapConfig.dll` to your server's `game/csgo/addons/counterstrikesharp/plugins/QuatrixMapConfig/` folder.
3. Place your configuration `.cfg` files in `game/csgo/cfg/maps_cfg/`.

## Requirements

- CounterStrikeSharp API
- .NET 8.0 Runtime
