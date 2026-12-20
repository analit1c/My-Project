# Energy Arena

Move around the small 2D arena with WASD or the arrow keys. Collect green and orange energy objects, and avoid red traps to keep your energy above zero.

## OOP map

1. Private and serialized fields: `PlayerController` in `Assets/Scripts/PlayerController.cs`; guarded properties `Energy`, `TargetEnergy`, and `PickupAmount` are in `PlayerController.cs` and `GameSettings.cs`.
2. Normal class, private fields, properties, and constructor: `GameSettings` in `Assets/Scripts/GameSettings.cs`; created by `ArenaGame`.
3. Abstract base and three children: `ArenaEffect`, `EnergyPickup`, `SpikeTrap`, and `EnergySurge` in `Assets/Scripts/`.
4. Virtual dispatch through a base-type list: `ArenaGame.ActivateEffect` loops through `List<ArenaEffect>` and calls `ApplyTo`.
5. Abstract method and interface: `ArenaEffect.ApplyTo` is abstract. `IEnergyStatus` is implemented by `PlayerController` and `ArenaGame`, and the HUD reads energy through the interface.
6. Separate classes: `PlayerController` controls movement and energy; each effect handles one result; `GameSettings` stores guarded settings; `ArenaGame` creates the arena and connects effects.
