using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour, IEnergyStatus
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private int maxEnergy = 100;
    [SerializeField] private int startEnergy = 70;

    private Vector2 movement;
    private int energy;

    public int Energy
    {
        get => energy;
        private set => energy = Mathf.Clamp(value, 0, maxEnergy);
    }

    public bool IsAlive => Energy > 0;

    private void Start()
    {
        Energy = startEnergy;
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;
        movement = Vector2.zero;
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) movement.y += 1;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) movement.y -= 1;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) movement.x -= 1;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) movement.x += 1;
        transform.position += (Vector3)(movement.normalized * moveSpeed * Time.deltaTime);
    }

    public void ChangeEnergy(int amount) => Energy += amount;
}
