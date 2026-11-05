namespace Catering;

public static class Program
{
    public static void Main(string[] args)
    {
        DateTime birthday = new DateTime(1982, 3, 10);
        LifeCalculator calculator = new LifeCalculator();
        int result = calculator.CalculatesDayLifeDuration(birthday);

        Console.WriteLine(result);

        Show show = new Show();

        Int32 result1 = show.TotalTicketSold(19500, 20000);

        Console.WriteLine(result1);
        Console.WriteLine(show.EstimatedAttendance);
    }
}