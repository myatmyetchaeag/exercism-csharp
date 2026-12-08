class RemoteControlCar
{
    public int Percentage = 100;
    public int Meters = 0;
    
    public static RemoteControlCar Buy() => new RemoteControlCar();

    public string DistanceDisplay() => $"Driven {Meters} meters";

    public string BatteryDisplay() => Percentage > 0 && Percentage <= 100 ? $"Battery at {Percentage}%" : "Battery empty";

    public void Drive()
    {
        if (Percentage > 0) {
            Meters += 20;
            Percentage -= 1;
        }
    }
}
