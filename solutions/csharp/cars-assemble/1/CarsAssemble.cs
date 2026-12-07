static class AssemblyLine
{
    public static double SuccessRate(int speed)
    {
        double successRate = 0.0;
        if(speed >=0 && speed <= 10){
            if (speed >= 1 && speed <= 4){
                successRate = 1.0;
            }else if (speed >= 5 && speed <= 8){
                successRate = 0.9;
            }else if (speed == 9){
                successRate = 0.8;
            }else if (speed == 10){
                successRate = 0.77;
            }
        }
        return successRate;
    }
    
    public static double ProductionRatePerHour(int speed) => speed * 221 * (AssemblyLine.SuccessRate(speed));

    public static int WorkingItemsPerMinute(int speed) => (int)( AssemblyLine.ProductionRatePerHour(speed) / 60);

}
