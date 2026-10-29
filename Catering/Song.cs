namespace Catering;

public class Song
{
    public string Name { get; set; }
    public string Topic { get; set; }
    public Int32 ReleaseDate { get; private set; }

    public Singer Author { get; set; }

    public void Play()
    {
        Console.WriteLine("play the song");
        Console.Beep();
    }
}