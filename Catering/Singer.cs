namespace Catering;

public class Singer : Person
{

    public Song ReleaseSong()
    {
        Song song = new Song();

        song.Author = this;

        return song;
    }

    public Music ProduceMusic()
    {
        Music music = new Music(Genre.Classical, "calm");

        return music;
    } 
        
    public void Sing()
    {
        Console.WriteLine("Sing really well");
    }

    public Singer(string name, Sex sex, int age)
    {
        Name = name;
        Sex = sex;
        Age = age;
    }


}  