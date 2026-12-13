namespace Catering;

/// <summary>
/// A music gathering planed to take place at a particular date.
/// </summary>
public class Concert
{
    
    /// <summary>
    /// Indication that the concert is in progress.
    /// </summary>
    /// <remarks>true - is in progress; false - isn't in progress</remarks>
    private bool _isInProgress;
    
    /// <summary>
    /// Venue of concert. 
    /// </summary>
    public ConcertHall Hall { get; set; }
    
    /// <summary>
    /// The name given to this concert.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Amount of people expected to show up.
    /// </summary>
    /// <remarks>Estimation made based on the previous concert and is a predictive analysis.</remarks>
    private Int32 _estimatedAttendance;

    /// <summary>
    /// Amount of people expected to show up.
    /// </summary>
    /// <remarks>Estimation made based on the previous concert and is a predictive analysis.</remarks>
    public Int32 EstimatedAttendance
    {
        get
        {
            return _estimatedAttendance;
        }
        set
        {
            if (value >= 0)
            {
                _estimatedAttendance = value;
            }
        }
    }

    /// <summary>
    /// Amount of tickets sold.
    /// </summary>
    private Int32 _amountOfTicketSold;

    /// <summary>
    /// Amount of tickets sold.
    /// </summary>
    public Int32 AmountOfTicketSold
    {
        get
        {
            return _amountOfTicketSold;
        }
        set
        {
            // check if the value is above or equal to Zero. AND check whether that the value isn't above the Hall capacity.

            if (value >= 0 && value <= Hall.Capacity)
            {
                _amountOfTicketSold = value;
            }
        }
    }

    /// <summary>
    /// The chosen date for the gathering.
    /// </summary>
    private DateTime _date;

    /// <summary>
    /// The chosen date for the gathering.
    /// </summary>
    public DateTime Date
    {
        get
        {
            return _date;
        }
        set
        {
            DateTime concertDt = value; // CONCERT_DT

            if (concertDt.Kind == DateTimeKind.Unspecified)
            {
                throw new ArgumentException("Unspecified date/time unapprovable.");
            }
            
            if (concertDt.Kind == DateTimeKind.Local)
            {
                concertDt = concertDt.ToUniversalTime();
            }
            
            // 1. Get today's UTC datetime (NOW_DT).
            DateTime nowDt = DateTime.UtcNow;

            // 2. Get concert date from CONCERT_DT (CONCERT_D).
            DateTime concertD = concertDt.Date;

            // 3. Get date from NOW_DT (NOW_D).
            DateTime nowD = nowDt.Date;

            // 4. Compare CONCERT_D with NOW_D; to determine CONCERT_D isn't earlier and isn't equal to NOW_D.
            if (concertD > nowD)
            {
                _date = concertDt;
            }
        }
    }

    /// <summary>
    /// Executes the beginning of the concert.
    /// </summary>
    public void StartConcert()
    {
        if (_isInProgress)
        {
            return;
        }

        if (Hall is null)
        {
            return;
        }

        if (Date.Date != DateTime.UtcNow.Date)
        {
            return;
        }

        _isInProgress = true;

        Console.WriteLine("The concert is in progress.");
    }
    
}