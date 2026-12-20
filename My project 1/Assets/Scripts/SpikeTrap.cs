using UnityEngine;

public class SpikeTrap : ArenaEffect
{
    [SerializeField] private int energyLoss = 20;

    public override void ApplyTo(PlayerController player)
    {
        player.ChangeEnergy(-energyLoss);
    }
}
