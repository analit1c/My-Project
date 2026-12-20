using UnityEngine;

public class EnergyPickup : MonoBehaviour
{
    [SerializeField] private int energyAmount = 25;

    public void SetAmount(int amount) => energyAmount = amount;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<PlayerController>(out var player))
        {
            player.ChangeEnergy(energyAmount);
            Destroy(gameObject);
        }
    }
}
