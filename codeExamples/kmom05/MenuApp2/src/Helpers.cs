namespace MenuApp2.src;

public class Helpers
{
    // Methods
    public static void GetTerminalReady(string title)
    {
        Console.Clear();
        Console.Title = title;
    }

    public static int GetRandomNumberFrom10To20()
    {
        // Create random class
        Random random = new Random();

        // Get random value from 10 (10 included) up to 21 (21 not included)
        return random.Next(10, 21);
    }

    public static int ReadIntFromTerminal(string info)
    {
        Console.WriteLine("\n" + info);
        string input = Console.ReadLine() ?? "1";

        return int.Parse(input);
    }

    public static string CheckIfAdult(int age)
    {
        if (age < 18)
        {
            return "Du är inte myndig";
        }
        else
        {
            return "Grattis - du är myndig";
        }
    }

    public static void PrintDateAndTime()
    {
        string[] sweWeekdays = { "Måndag", "Tisdag", "Onsdag", "Torsdag", "Fredag", "Lördag", "Söndag" };

        DateTime presentTime = DateTime.Now;
        Console.WriteLine("\nJust nu: " + presentTime.ToString());

        Console.WriteLine("\nEnligt ISO 8601: " + presentTime.ToString("yyyy-MM-dd"));

        Console.WriteLine("\nTiden: " + presentTime.ToString("HH:mm:ss"));

        DateTime newTime = new DateTime(2010, 10, 23);
        int dayNo = (int)newTime.DayOfWeek;
        Console.WriteLine("\nVeckodag 2010-10-23: " + sweWeekdays[dayNo]);

        newTime = newTime.AddYears(2);
        newTime = newTime.AddMonths(1);
        newTime = newTime.AddDays(7);
        dayNo = (int)newTime.DayOfWeek;
        Console.WriteLine("\nVeckodag 2012-11-30: " + sweWeekdays[dayNo].ToString());

        TimeSpan diff = presentTime - newTime;
        Console.WriteLine("\nTimeSpan: " + diff.Days.ToString() + " dagar");

        PrintDays(sweWeekdays);

        List<string> dayAsList = sweWeekdays.ToList();
        PrintDays(dayAsList);
    }

    private static void PrintDays(List<string> dayList)
    {
        Console.WriteLine("\nVeckodagarna på svenska:");
        foreach (string day in dayList)
        {
            Console.WriteLine(day);
        }
    }

    private static void PrintDays(string[] days)
    {
        // Console.WriteLine(string.Join(", ", days));
        Console.WriteLine("\nVeckodagarna på svenska:");
        for (int i = 0; i < days.Length; i++)
        {
            Console.WriteLine($"Dag nummer {i + 1}: {days[i]}");
        }
    }
}
