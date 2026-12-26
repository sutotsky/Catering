namespace Catering;

public static class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter your revenue");

        string userRevenueText = Console.ReadLine();
        double userRevenue = double.Parse(userRevenueText);
        double taxSum = IndividualEnterpreneurTaxCalculator.Simplified(userRevenue);

        Console.WriteLine("You should pay " + taxSum);
    }
}