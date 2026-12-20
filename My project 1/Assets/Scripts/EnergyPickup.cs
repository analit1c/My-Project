using UnityEngine;

public class EnergyPickup : ArenaEffect
{
    [SerializeField] private int energyAmount = 25;

    public override void ApplyTo(PlayerController player)
    {
        player.ChangeEnergy(energyAmount);
    }

    public void SetAmount(int amount) => energyAmount = amount;
}
