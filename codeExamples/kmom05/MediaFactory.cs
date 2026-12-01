namespace MiniStream.src;

public static class MediaFactory
{
    // The only place where the type is checked: text data must become an object.
    public static IMedia? CreateMedia(List<string> parts)
    {
        try
        {
            switch (parts[0])
            {
                case Movie.FILE_TYPE:
                    return CreateMovie(parts);
                case Series.FILE_TYPE:
                    return CreateSeries(parts);
                case Podcast.FILE_TYPE:
                    return new Podcast(parts[1], int.Parse(parts[2]), parts[3], int.Parse(parts[4]));
                default:
                    return null;
            }
        }
        catch (FormatException)
        {
            return null;
        }
        catch (ArgumentOutOfRangeException)
        {
            return null;
        }
    }

    private static Movie CreateMovie(List<string> parts)
    {
        Movie movie = new Movie(parts[1], int.Parse(parts[2]), int.Parse(parts[3]), int.Parse(parts[5]));
        movie.Rate(int.Parse(parts[4]));

        return movie;
    }

    private static Series CreateSeries(List<string> parts)
    {
        Series series = new Series(parts[1], int.Parse(parts[2]), int.Parse(parts[3]), int.Parse(parts[5]));
        series.Rate(int.Parse(parts[4]));
        
        return series;
    }
}
