class Lasagna
{
    // TODO: define the 'ExpectedMinutesInOven()' method
    public int ExpectedMinutesInOven(){
        var min = 40;
        return min;
    }

    // TODO: define the 'RemainingMinutesInOven()' method
    public int RemainingMinutesInOven(int min){
        var lasagna = new Lasagna();
        return lasagna.ExpectedMinutesInOven() - min;
    }

    // TODO: define the 'PreparationTimeInMinutes()' method
    public int PreparationTimeInMinutes(int layers){
        int preparation = 2;
        return layers * preparation;
    }

    // TODO: define the 'ElapsedTimeInMinutes()' method
    public int ElapsedTimeInMinutes(int layers, int minInOven){
        var lasagna = new Lasagna();
        return lasagna.PreparationTimeInMinutes(layers) + minInOven;
    }
}
