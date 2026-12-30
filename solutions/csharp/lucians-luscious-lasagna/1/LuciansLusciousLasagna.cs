class Lasagna
{
    // TODO: define the 'ExpectedMinutesInOven()' method
    public int ExpectedMinutesInOven()
    {
        return 40;
    }
    // TODO: define the 'RemainingMinutesInOven()' method
    public int RemainingMinutesInOven(int MinutesInOven)
    {
        var lasagna = new Lasagna();
        var RemainingMintuesInOven = lasagna.ExpectedMinutesInOven() - MinutesInOven;
        return RemainingMintuesInOven;
    }
    // TODO: define the 'PreparationTimeInMinutes()' method
    public int PreparationTimeInMinutes(int layers)
    {
        var lasagna = new Lasagna();
        var preptime = layers * 2;
        return preptime;
    }
    // TODO: define the 'ElapsedTimeInMinutes()' method
    public int ElapsedTimeInMinutes(int layers, int MinutesInOven)
    {
        var lasagna = new Lasagna();
        var MinutesWorkingOnLasagna = layers * 2 + MinutesInOven;
        return MinutesWorkingOnLasagna;
    }
}
