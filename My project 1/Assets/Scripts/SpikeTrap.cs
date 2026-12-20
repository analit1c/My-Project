using UnityEngine;

public class SpikeTrap : MonoBehaviour
{
    [SerializeField] private int energyLoss = 20;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<PlayerController>(out var player))
            player.ChangeEnergy(-energyLoss);
    }
}
