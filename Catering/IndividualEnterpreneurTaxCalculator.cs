namespace Catering;

public static class IndividualEnterpreneurTaxCalculator
{
    public const double TaxRate = 6.0;
    
    public static double Simplified(double revenue)
    {
        double result = revenue * TaxRate / 100.0;

        return result;
    }
}