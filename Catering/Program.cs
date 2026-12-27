namespace Catering;

public static class Program
{
    public static void Main(string[] args)
    {
        int lifeDuration = LifeCalculator.CalculateDayLifeDuration(20, 5, 1990);

        Console.WriteLine(lifeDuration);
    }
}