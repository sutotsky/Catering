namespace Catering;

/// <summary>
/// Human lifecycle calculator.
/// </summary>
public static class LifeCalculator
{
    
    /// <summary>
    /// Calculates amount of days lived.
    /// </summary>
    /// <param name="birthday">Human date of birth.</param>
    /// <returns>Amount of days passed from the day of birth.</returns>
    public static Int32 CalculateDayLifeDuration(DateTime birthday)
    {
        if (birthday.Kind == DateTimeKind.Local)
        {
            birthday = birthday.ToUniversalTime();
        }
            
        DateTime now = DateTime.UtcNow;

        if (birthday > now)
        {
            throw new Exception("You inserted unacceptable date.");
        }

        TimeSpan timeSpan = now - birthday;
        Int32 days = (Int32) timeSpan.TotalDays;

        return days;
    }

    public static int CalculateDayLifeDuration(int day, int month, int year)
    {
        DateTime birthday = new DateTime(year, month, day);
        int lifeDuration = CalculateDayLifeDuration(birthday);

        return lifeDuration;
    }
    
}