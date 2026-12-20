using UnityEngine;

public class SpikeTrap : ArenaEffect
{
    [SerializeField] private int energyLoss = 20;
    protected override int EnergyChange => -energyLoss;

    protected override void Apply(PlayerController player)
    {
        player.ChangeEnergy(EnergyChange);
    }
}
