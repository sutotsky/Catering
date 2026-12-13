namespace Catering;

public class Singer : Person
{

    /// <summary>
    /// Executes song release.
    /// </summary>
    /// <returns>New released song.</returns>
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

    /// <summary>
    /// Initializes a new instance of the <see cref="Singer"/> class.
    /// </summary>
    /// <param name="name">Singer name.</param>
    /// <param name="sex">Singer sex.</param>
    /// <param name="age">Singer age.</param>
    public Singer(string name, Sex sex, int age)
    {
        Name = name;
        Sex = sex;
        Age = age;
    }


}  