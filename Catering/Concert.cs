namespace Catering;

/// <summary>
/// A music gathering planed to take place at a particular date.
/// </summary>
public class Concert
{
    
    /// <summary>
    /// The name given to this concert.
    /// </summary>
    public string Name { get; set; }
    
    /// <summary>
    /// The agreed location for the concert.
    /// </summary>
    public string Venue { get; set; }
    
    /// <summary>
    /// Amount of people expected to show up.
    /// </summary>
    /// <remarks>Estimation made based on the previous concert and is a predictive analysis.</remarks>
    public Int32 EstimatedAttendance { get; set; }
    
    public Int32 AmountOfTicketSold { get; set; }
    
    /// <summary>
    /// The chosen date for the gathering.
    /// </summary>
    public DateTime Date { get; set; }
    
    /// <summary>
    /// Executes the beginning of the concert.
    /// </summary>
    public void StartConcert()
    {
        Console.WriteLine("Let the concert begin");
    }
}