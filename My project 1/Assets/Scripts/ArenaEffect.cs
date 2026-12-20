using UnityEngine;

public abstract class ArenaEffect : MonoBehaviour
{
    protected abstract int EnergyChange { get; }

    protected void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent<PlayerController>(out var player)) return;
        Apply(player);
        Destroy(gameObject);
    }

    protected virtual void Apply(PlayerController player)
    {
        player.ChangeEnergy(EnergyChange);
    }
}

