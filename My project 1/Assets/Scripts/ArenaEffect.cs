using UnityEngine;

public abstract class ArenaEffect : MonoBehaviour
{
    public abstract void ApplyTo(PlayerController player);

    protected void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent<PlayerController>(out var player)) return;
        ArenaGame.Instance.ActivateEffect(this, player);
        Destroy(gameObject);
    }
}
