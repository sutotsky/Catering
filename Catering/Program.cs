namespace Catering;

public static class Program
{
    public static void Main(string[] args)
    {
        DateTime birthday = new DateTime(1982, 03, 10);
        Int32 amountOfDaysLived = LifeCalculator.CalculatesDayLifeDuration(birthday);

        Console.WriteLine(amountOfDaysLived);
    }
}