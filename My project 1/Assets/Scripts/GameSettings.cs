public class GameSettings
{
    public int TargetEnergy { get; }
    public int PickupAmount { get; }

    public GameSettings(int targetEnergy, int pickupAmount)
    {
        TargetEnergy = targetEnergy;
        PickupAmount = pickupAmount;
    }
}
