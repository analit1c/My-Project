# Energy Arena

Move around the small 2D arena with WASD or the arrow keys. Collect green energy orbs and avoid red traps to keep your energy above zero.

- Main character: `PlayerController` in `Assets/Scripts/PlayerController.cs`
- Protected value and calculated property: `PlayerController.Energy` and `PlayerController.IsAlive`
- Decreases energy: `SpikeTrap` in `Assets/Scripts/SpikeTrap.cs`
- Increases energy: `EnergyPickup` in `Assets/Scripts/EnergyPickup.cs`
- Data class: `GameSettings` in `Assets/Scripts/GameSettings.cs`
- Shared trigger and virtual effect: `ArenaEffect` in `Assets/Scripts/ArenaEffect.cs`
- Children: `EnergyPickup` and `SpikeTrap`, each overrides `Apply`
