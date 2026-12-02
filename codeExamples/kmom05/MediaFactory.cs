namespace MiniStream.src;

public static class MediaFactory
{
    // Method creates a media objekt based on the media type.
    // The media type is in parts[0].
    // The rest of the parts contains values of the attributes.
    public static IMedia? CreateMedia(List<string> parts)
    {
        IMedia? media = null;
        
        try
        {
            switch (parts[0]) // parts[0] contains media type
            {
                case Movie.MEDIA_TYPE:
                    media = CreateMovie(parts);
                    break;
                case Series.MEDIA_TYPE:
                    media = CreateSeries(parts);
                    break;
                case Podcast.MEDIA_TYPE:
                    media = CreatePodcast(parts);
                    break;
            }
        }
        catch (FormatException)
        {
            media = null;
        }
        catch (ArgumentOutOfRangeException)
        {
            media = null;
        }

        return media;
    }

    // Tänk på att du kanske har fler attribut här, det här är bara ett exempel på hur det kan se ut
    private static Movie CreateMovie(List<string> parts)
    {
        Movie movie = new Movie(parts[1], int.Parse(parts[2]), int.Parse(parts[3]), int.Parse(parts[5]));
        movie.Rate(int.Parse(parts[4]));

        return movie;
    }

    // Tänk på att du kanske har fler attribut här, det här är bara ett exempel på hur det kan se ut
    private static Series CreateSeries(List<string> parts)
    {
        Series series = new Series(parts[1], int.Parse(parts[2]), int.Parse(parts[3]), int.Parse(parts[5]));
        series.Rate(int.Parse(parts[4]));
        
        return series;
    }

    private static Podcast CreatePodcast(List<string> parts)
    {
        return new Podcast(parts[1], int.Parse(parts[2]), parts[3], int.Parse(parts[4]));
    }

    // Collects the prompts for all attributes required by the specified
    // media type in the inheritance hierarchy.
    // Returns a list of prompt strings. 
    public static List<string> MediaPrompts(string type)
    {
        List<string> mediaPrompts = new List<string>();

        switch (type)
        {
            case Movie.MEDIA_TYPE:
                mediaPrompts = Movie.Prompts();
                break;
            case Series.MEDIA_TYPE:
                mediaPrompts = Series.Prompts();
                break;
            case Podcast.MEDIA_TYPE:
                mediaPrompts = Podcast.Prompts();
                break;
        }

        return mediaPrompts;
    }
}
