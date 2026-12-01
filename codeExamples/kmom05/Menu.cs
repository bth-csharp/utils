namespace MiniStream.src;

public static class Menu
{
    private const string MOVIE = "MOVIE";
    private const string SERIES = "SERIES";
    private const string PODCAST = "PODCAST";
    private const string NOT_RATED = "0";

    public static void Run(MediaLibrary library)
    {
        bool running = true;

        while (running)
        {
            PrintMenu();
            string choice = ReadText("Välj: ");

            switch (choice)
            {
                case "1":
                    ShowAll(library);
                    break;
                case "2":
                    AddMedia(library);
                    break;
                case "3":
                    RemoveMedia(library);
                    break;
                case "4":
                    PlayMedia(library);
                    break;
                case "5":
                    RateMedia(library);
                    break;
                case "e":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Ogiltigt val, försök igen.");
                    break;
            }
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("===== MiniStream =====");
        Console.WriteLine("1 - Visa all media");
        Console.WriteLine("2 - Lägg till media");
        Console.WriteLine("3 - Ta bort media");
        Console.WriteLine("4 - Spela upp media");
        Console.WriteLine("5 - Betygsätt media");
        Console.WriteLine("e - Avsluta programmet");
    }

    private static bool ShowAll(MediaLibrary library)
    {
        if (library.GetCount() == 0)
        {
            Console.WriteLine("Det finns inga media i biblioteket.");
            return false;
        }
        Console.WriteLine();
        Console.Write(library.GetAllInformation());

        return true;
    }

    private static void AddMedia(MediaLibrary library)
    {
        string type = ReadMediaType();

        if (type == "")
        {
            Console.WriteLine("Ogiltig typ.");
            return;
        }

        List<string> mediaData = ReadMediaData(type);
        if (library.Add(mediaData))
        {
            Console.WriteLine($"{mediaData[1]} har lagts till.");
        }
        else
        {
            Console.WriteLine("Mediet kunde inte läggas till.");
        }
    }

    private static string ReadMediaType()
    {
        Console.WriteLine("1 - Film");
        Console.WriteLine("2 - Serie");
        Console.WriteLine("3 - Podd");
        switch (ReadText("Välj typ: "))
        {
            case "1":
                return MOVIE;
            case "2":
                return SERIES;
            case "3":
                return PODCAST;
            default:
                return "";
        }
    }

    // Same order as a line in the file, e.g. MOVIE;Interstellar;2014;11;0;169
    private static List<string> ReadMediaData(string type)
    {
        List<string> mediaData = new List<string>();

        mediaData.Add(type);
        mediaData.Add(ReadText("Titel: "));
        mediaData.Add(ReadInt("År: ").ToString());
        if (type == PODCAST)
        {
            mediaData.Add(ReadText("Programledare: "));
            mediaData.Add(ReadInt("Antal avsnitt: ").ToString());
            return mediaData;
        }
        mediaData.Add(ReadInt("Åldersgräns: ").ToString());
        mediaData.Add(NOT_RATED);
        string lastPrompt = type == MOVIE ? "Längd i minuter: " : "Antal säsonger: ";
        mediaData.Add(ReadInt(lastPrompt).ToString());
        
        return mediaData;
    }

    private static void RemoveMedia(MediaLibrary library)
    {
        if (!ShowAll(library))
        {
            return;
        }
        if (library.Remove(ReadInt("Nummer att ta bort: ")))
        {
            Console.WriteLine("Mediet har tagits bort.");
        }
        else
        {
            Console.WriteLine("Det finns inget media med det numret.");
        }
    }

    private static void PlayMedia(MediaLibrary library)
    {
        if (!ShowAll(library))
        {
            return;
        }
        string result = library.Play(ReadInt("Nummer att spela upp: "));
        if (result == "")
        {
            Console.WriteLine("Det finns inget media med det numret.");
            return;
        }
        Console.WriteLine(result);
    }

    private static void RateMedia(MediaLibrary library)
    {
        if (!ShowAll(library))
        {
            return;
        }
        int number = ReadInt("Nummer att betygsätta: ");
        int rating = ReadInt("Betyg (1-5): ");
        if (library.Rate(number, rating))
        {
            Console.WriteLine("Betyget har sparats.");
        }
        else
        {
            Console.WriteLine("Ogiltigt nummer eller betyg, eller så kan mediet inte betygsättas.");
        }
    }

    private static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();
            if (input != "" && !input.Contains(';'))
            {
                return input;
            }
            Console.WriteLine("Du måste skriva något och får inte använda tecknet ';'.");
        }
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            string input = ReadText(prompt);
            if (int.TryParse(input, out int number))
            {
                return number;
            }
            Console.WriteLine("Du måste skriva ett heltal.");
        }
    }
}
