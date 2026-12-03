namespace MenuApp2.src;

public class Menu
{
    // Methods
    private void PrintMenu()
    {
        Console.WriteLine("\nVälj mellan dessa menyalternativ:");
        Console.WriteLine("1. Skriv hälsning");
        Console.WriteLine("2. Skriv ut en slumptal mellan 10 och 20");
        Console.WriteLine("3. Kolla myndighetsålder");
        Console.WriteLine("4. Datum/tid");
        Console.WriteLine("e. Avsluta");
    }

    public void Run()
    {
        // Setup
        Helpers.GetTerminalReady("KMOM02 MENY");
        string choice = "";

        while (choice != "e")
        {
            PrintMenu();
            Console.WriteLine("\nDitt val: ");
            choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    Console.WriteLine("\nHej på dig!\n");
                    AsciiArt.PrintDie(1);
                    AsciiArt.PrintDie(6);
                    break;
                case "2":
                    Console.WriteLine("\nRandom value: " + Helpers.GetRandomNumberFrom10To20());
                    break;
                case "3":
                    string message = Helpers.CheckIfAdult(Helpers.ReadIntFromTerminal("\nVilken är din ålder?"));
                    Console.WriteLine("\n" + message);
                    break;
                case "4":
                    Helpers.PrintDateAndTime();
                    break;
                case "e":
                    Console.WriteLine("\nDu har valt att avsluta! Hej då!");
                    break;
                default:
                    Console.WriteLine("\nOgiltigt menyval");
                    break;
            }
        }
    }
}
