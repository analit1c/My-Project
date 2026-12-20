using UnityEngine;

public class EnergySurge : ArenaEffect
{
    [SerializeField] private int energyAmount = 40;

    public override void ApplyTo(PlayerController player)
    {
        player.ChangeEnergy(energyAmount);
    }
}
