namespace Catering;

public class Music
{
    public Genre Genre { get; private set; }
    public string Style { get; private set; }

    public Music(Genre genre, string style)
    {
        Genre = genre;
        Style = style;
    }
}