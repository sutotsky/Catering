namespace Catering;

public static class Program
{
    public static void Main(string[] args)
    {
        Singer singer = new Singer("Chris", Sex.Male, 36);
        Song song = singer.ReleaseSong();

        Console.WriteLine(song.Name);
        Console.WriteLine(song.Author.Name);

        Music music = singer.ProduceMusic();

        GC.Collect();

        Console.WriteLine(music.Genre);
        Console.WriteLine(music.Style);

        Concert concert = new Concert();
        
        concert.StartConcert();
    }
}