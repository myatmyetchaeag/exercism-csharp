using System;
public class Player
{
    public int RollDie() => System.Random.Shared.Next(1, 19);

    public double GenerateSpellStrength() => new Random().NextDouble() * 100.0;
}
