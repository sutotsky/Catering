namespace Catering;

/// <summary>
/// Human lifecycle calculator.
/// </summary>
public class LifeCalculator
{
    /// <summary>
    /// Calculates amount of days lived.
    /// </summary>
    /// <param name="birthday">Human date of birth.</param>
    /// <returns>Amount of days passed from the day of birth.</returns>
    public Int32 CalculatesDayLifeDuration(DateTime birthday)
    {
        if (birthday.Kind == DateTimeKind.Local)
        {
            birthday = birthday.ToUniversalTime();
        }
            
        DateTime now = DateTime.UtcNow;

        if (birthday > now)
        {
            throw new Exception("you inserted unacceptable date");
        }

        TimeSpan timeSpan = now - birthday;
        Int32 days = timeSpan.Days;

        return days;
    }
}