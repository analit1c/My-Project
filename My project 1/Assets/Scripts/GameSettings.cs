public class GameSettings
{
    private readonly int targetEnergy;
    private readonly int pickupAmount;

    public int TargetEnergy => targetEnergy;
    public int PickupAmount => pickupAmount;

    public GameSettings(int targetEnergy, int pickupAmount)
    {
        this.targetEnergy = targetEnergy;
        this.pickupAmount = pickupAmount;
    }
}
