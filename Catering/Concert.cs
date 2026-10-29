namespace Catering;

public class Concert
{
    public string Name { get; set; }
    public string Vanue { get; set; }
    public Int32 Attendance { get; set; }
    public DateTime ConcertDay { get; set; }

    public void StartConcert()
    {
        Console.WriteLine("Let the consert begin");
    }
}