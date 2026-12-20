# Energy Arena

Move around the small 2D arena with WASD or the arrow keys. Collect green energy orbs and avoid red traps to keep your energy above zero.

- Main character: `PlayerController`
- Protected value: `PlayerController.Energy`, limited from 0 to the Inspector maximum; `IsAlive` reports whether energy remains
- Decreases it: `SpikeTrap`
- Increases it: `EnergyPickup`
- Data class: `GameSettings`, created with a parameterized constructor
