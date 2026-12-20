public class GameSettings
{
    private int targetEnergy;
    private int pickupAmount;

    public int TargetEnergy
    {
        get => targetEnergy;
        private set => targetEnergy = value < 1 ? 1 : value > 100 ? 100 : value;
    }

    public int PickupAmount
    {
        get => pickupAmount;
        private set => pickupAmount = value < 1 ? 1 : value > 50 ? 50 : value;
    }

    public GameSettings(int targetEnergy, int pickupAmount)
    {
        TargetEnergy = targetEnergy;
        PickupAmount = pickupAmount;
    }
}
