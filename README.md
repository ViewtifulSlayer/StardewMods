# StardewMods

A collection of Stardew Valley 1.6+ mods built with SMAPI by **ViewtifulSlayer**.

## Mods

| Mod | Description | Version |
| :--- | :--- | :--- |
| **[Vital Stats HUD](./VitalStatsHud)** | Displays numeric health and energy counters on the HUD with full 4K/UI scaling support and Generic Mod Config Menu integration. | 1.0.0 |

## Building from Source

1. Install [.NET 6.0 SDK](https://microsoft.com) and [SMAPI 4.0+](https://smapi.io).
2. Clone this repository:
   ```bash
   git clone https://github.com
   ```
3. Build any mod project (`Pathoschild.Stardew.ModBuildConfig` will automatically detect your Stardew Valley installation and copy the compiled mod into your `Mods` folder):
   ```bash
   dotnet build VitalStatsHud/VitalStatsHud.csproj
   ```

## License

This project is licensed under the [MIT License](LICENSE).
