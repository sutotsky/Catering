namespace Catering;

/// <summary>
/// Where artists present their work to fans.
/// </summary>
public class Show
{
    /// <summary>
    /// Presents the amount of ticket sold.
    /// </summary>
    public Int32 TicketSold { get; set; }
    
    /// <summary>
    /// Clarify the expected fans.
    /// </summary>
    public Int32 EstimatedAttendance { get; set; }
    
    /// <summary>
    /// The location of the show is announced.
    /// </summary>
    public string Venue { get; set; }

    public void venue()
    {
        
    }

    /// <summary>
    /// Calculate the amount of ticket sold.
    /// </summary>
    /// <param name="amountOfTicketSold">The number.</param>
    /// <param name="estimatedAttendance">The number.</param>
    /// <returns>The result of the logic is returned.</returns>
    /// <exception cref="Exception">This is shown when the logic comes back false.</exception>
    public Int32 TotalTicketSold(Int32 amountOfTicketSold, Int32 estimatedAttendance)
    {
        EstimatedAttendance = estimatedAttendance;

        if (amountOfTicketSold < 18000)
        {
            throw new Exception("the show is canceled");
        }

        TicketSold = amountOfTicketSold;

        return TicketSold;
    }
}