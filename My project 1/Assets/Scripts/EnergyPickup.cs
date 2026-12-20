using UnityEngine;

public class EnergyPickup : ArenaEffect
{
    [SerializeField] private int energyAmount = 25;
    protected override int EnergyChange => energyAmount;

    protected override void Apply(PlayerController player)
    {
        base.Apply(player);
    }

    public void SetAmount(int amount) => energyAmount = amount;
}
