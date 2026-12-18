class RemoteControlCar
{
    public int Speed {get;}
    public int BatteryDrain { get; }
    public int Battery { get; private set; } = 100;

    private int metersDriven;
    
    public RemoteControlCar(int speed, int batteryDrain){
        Speed = speed;
        BatteryDrain = batteryDrain;
    }

    public bool BatteryDrained() => Battery < BatteryDrain;

    public int DistanceDriven()
    {
        return metersDriven;
    }

    public void Drive()
    {
        if (BatteryDrained()) return;

        metersDriven += Speed;
        Battery -= BatteryDrain;
    }

    public static RemoteControlCar Nitro() => new RemoteControlCar(50, 4);
}

class RaceTrack
{
    private int distance;
    
    public RaceTrack(int distance){
        this.distance = distance;
    }

    public bool TryFinishTrack(RemoteControlCar car)
    {
        int drivesLeft = car.Battery / car.BatteryDrain;
        long remainingRange = (long)drivesLeft * car.Speed;

        return remainingRange >= distance;
    }
}
