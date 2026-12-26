namespace Catering;

/// <summary>
/// The utilities for temperature calculation.
/// </summary>
public static class TemperatureCalculator
{
    /// <summary>
    /// Returns temperature feeling.
    /// </summary>
    /// <param name="temperature">The actual temperature.</param>
    /// <returns></returns>
    public static string ThermometerEvaluate(double temperature)
    {
        if (temperature <= -15)
        {
            return "Very cold";
        }
        
        if (temperature > -15 && temperature < 0)
        {
            return "Cold";
        }
        
        if (temperature > 0 && temperature < 15)
        {
            return "Warm";
        }
        
        if (temperature >= 15)
        {
            return "Very Hot";
        }
        
        return "Neutral Temperature";
    }
}