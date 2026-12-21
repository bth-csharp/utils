using System.Text.RegularExpressions;
using System.Reflection;

namespace DbwebbBnB.GeneralTests;

public class GeneralTests
{
    private string _targetDir = "";
    private static readonly string[] _linqMethods =
    [
        "Where", "Select", "Any", "All", "First", "FirstOrDefault",
        "Last", "LastOrDefault", "OrderBy", "OrderByDescending",
        "ThenBy", "ThenByDescending", "GroupBy", "Distinct",
        "Sum", "Average", "Count", "Max", "Min"
    ];

    [SetUp]
    public void Setup()
    {
        var workflowDir = Environment.GetEnvironmentVariable("PROJECT_ROOT");

        if (!string.IsNullOrEmpty(workflowDir))
        {
            // Körs i GitHub Actions
            this._targetDir = Path.Combine(workflowDir, "kmom10", "DbwebbBnB");
        }
        else
        
        {
            var testDir = TestContext.CurrentContext.TestDirectory;
            var rootDir = Path.GetFullPath(Path.Combine(testDir, "..", "..", "..", ".."));
            this._targetDir = Path.Combine(rootDir, "DbwebbBnB") ?? "";
        }
    }

    [Test]
    public void MainProgramOkContent()
    {
        var filePath = Path.Combine(this._targetDir, "Program.cs");

        Assert.That(File.Exists(filePath), Is.True, $"Filen saknas: {filePath}");

        var content = File.ReadAllText(filePath) ?? "";
        var lines = File.ReadAllLines(filePath);

        Assert.That(content, Does.Contain("IBedAndBreakfast"),
        $"IBedAndBreakfast ska användas i huvudprogrammet 'Program.cs'.");
        Assert.That(content, Does.Contain("Menu.Run"),
        $"Menu.Run ska användas i huvudprogrammet 'Program.cs'.");
        Assert.That(lines, Has.Length.LessThanOrEqualTo(6),
        $"Huvudprogrammet får max ha 6 rader.");

        TestContext.Out.WriteLine($"✅ Program.cs innehåller klasserna IBedAndBreakfast och Menu ok");
    }

    [TestCase("public interface IBedAndBreakfast")]
    [TestCase("public List<string> AccommodationDescription();")]
    [TestCase("public List<string> GuestList();")]
    [TestCase("public void AddGuest(string name, bool isRegular, string email")]
    [TestCase("public void RemoveGuest(int id);")]
    [TestCase("public List<string> AvailableAccommodationDescription();")]
    [TestCase("public List<string> AccommodationPrompts(string accommodationName);")]
    [TestCase("public void BookAccommodation(string accommodationName, List<string> accommodationData, int guestId, int numberOfNights = 1);")]
    [TestCase("public bool CancelAccommodation(string accommodationName);")]
    [TestCase("public string GetBookingInfo();")]
    public void IBedAndBreakfastContentOk(string str)
    {
        var filePath = Path.Combine(this._targetDir, "src/IBedAndBreakfast.cs");

        Assert.That(File.Exists(filePath), Is.True, $"Filen saknas: {filePath}");

        var content = File.ReadAllText(filePath) ?? "";

        Assert.That(content, Does.Contain($"{str}"), $"Ska ha strängen {str}");

        TestContext.Out.WriteLine("✅ IBedAndBreakfast innehåll ok");
    }

    [TestCase("public interface IAccommodation")]
    [TestCase("public double GetPricePerNight();")]
    [TestCase("public string GetDescription();")]
    public void IAccommodationContentOk(string str)
    {
        var filePath = Path.Combine(this._targetDir, "src/IAccommodation.cs");

        Assert.That(File.Exists(filePath), Is.True, $"Filen saknas: {filePath}");

        var content = File.ReadAllText(filePath) ?? "";

        Assert.That(content, Does.Contain($"{str}"), $"Ska ha strängen {str}");

        TestContext.Out.WriteLine("✅ IAccommodation innehåll ok");
    }

    [Test]
    public void TestIfAtLeast9Classes()
    {
        string srcFolder = Path.Combine(this._targetDir, $"src");
        Assert.That(Directory.Exists(srcFolder), Is.True, $"Katalogen saknas: {srcFolder}");

        List<string> classes = FetchClassesInSrc(srcFolder);

        Assert.That(classes, Has.Count.GreaterThanOrEqualTo(9), $"Minst 9 klasser varav 2 interface och 1 exception.");

        int exceptionCounter = 0;
        foreach (var className in classes)
        {
            if ( className.Contains("Exception", StringComparison.OrdinalIgnoreCase) )
            {
                exceptionCounter++;
            }
        }
        Assert.That(exceptionCounter, Is.GreaterThanOrEqualTo(1), $"Exception saknas.");

        TestContext.Out.WriteLine("✅ Minst 9 klasser varav minst 1 exception ok");
    }

    [Test]
    public void RequiredClassDiagram()
    {
        var directory = Path.GetFullPath(Path.Combine(_targetDir, ".."));

        var pdfFiles = Directory.GetFiles(directory, "*gram*.pdf");
        var pngFiles = Directory.GetFiles(directory, "*gram*.png");

        Assert.That(pdfFiles.Length + pngFiles.Length, Is.GreaterThan(0));

        TestContext.Out.WriteLine("✅ Klassdiagram finns");
    }

    [Test]
    public void RequiredReport()
    {
        Assert.That(Directory.Exists(_targetDir), Is.True, $"Katalogen saknas: {_targetDir}");

        var fullPath = Path.Combine(_targetDir, "..", "report.pdf");

        bool exists = File.Exists(fullPath);

        Assert.That(exists, Is.True, "Rapportfilen saknas! Har du rätt filnamn?");
        Assert.That(
            (File.Exists(fullPath) && !string.IsNullOrWhiteSpace(File.ReadAllText(fullPath))),
            Is.True, "Aj då, tom fil.");

        TestContext.Out.WriteLine("✅ Rapport finns");
    }

    [Test]
    public void RequiredDataFiles()
    {
        var directory = Path.GetFullPath(Path.Combine(_targetDir));

        var txtFiles = Directory.GetFiles(directory, "*.txt");
        var jsonFiles = Directory.GetFiles(directory, "*.json");

        Assert.That(txtFiles.Length + jsonFiles.Length, Is.GreaterThanOrEqualTo(2));

        TestContext.Out.WriteLine("✅ Filer för övernattningar och gäster finns");
    }

    [Test]
    public void ClassNotContainingLambda()
    {
        string srcFolder = Path.Combine(this._targetDir, $"src");
        Assert.That(Directory.Exists(srcFolder), Is.True, $"Katalogen saknas: {srcFolder}");

        List<string> classes = FetchClassesInSrc(srcFolder);

        foreach (var className in classes)
        {
            var content = File.ReadAllText(className) ?? "";

            // --- Ta bort kommentarer och strängar ---
            // Tar bort enkla kommentarer, multiline-kommentarer och strängar
            content = Regex.Replace(content, @"//.*?$|/\*.*?\*/|@?""(?:[^""]|"""")*""", "", RegexOptions.Singleline | RegexOptions.Multiline);

            // --- Regex som förhindrar lambdas men tillåter expression-bodied members ---
            // Tillåtna: public/private/protected + typ + namn => ...
            // Förbjud: andra => som typiskt är lambdas
            var regex = new Regex(
                @"(?<!public\s+\w+\s+\w+\s)(?<!private\s+\w+\s+\w+\s)(?<!protected\s+\w+\s+\w+\s)\b[\w\)\(]+\s*=>",
                RegexOptions.Multiline
        );

        bool harLambda = regex.IsMatch(content);

        Assert.That(harLambda, Is.False,
            "Lambdauttryck (t.ex. x => x + 1, (a,b)=>a+b, ()=>...) är inte tillåtna.\n" +
            "Expression-bodied getters/metoder (t.ex. public int X => _x;) är tillåtna.\n" +
            "Kommentarer och strängar ignoreras.");
        }
        TestContext.Out.WriteLine($"✅ Klasserna innehåller inte lambdafunktioner ok");
    }

    [Test]
    public void ClassesMayNotContainLinq()
    {
        string srcFolder = Path.Combine(this._targetDir, $"src");
        Assert.That(Directory.Exists(srcFolder), Is.True, $"Katalogen saknas: {srcFolder}");

        List<string> classes = FetchClassesInSrc(srcFolder);

        foreach (var className in classes)
        {
            var content = File.ReadAllText(className) ?? "";

            Assert.That(content, Does.Not.Contain("Linq"),
                $"Klassen {className} får inte innehålla Linq");

            // Ta bort kommentarer och strängar
            content = Regex.Replace(content, @"//.*?$|/\*.*?\*/|@?""(?:[^""]|"""")*""", "",
                RegexOptions.Singleline | RegexOptions.Multiline);

            foreach (var method in _linqMethods)
            {
                // Sök efter metodanrop, t.ex. .Where(
                if (Regex.IsMatch(content, $@"\.\s*{method}\s*\("))
                {
                    Assert.Fail($"LINQ-metoden '{method}' får inte användas i klassen {className}.");
                }
            }
        }
        TestContext.Out.WriteLine($"✅ Klasserna innehåller inte Linq ok");
    }

    private static List<string> FetchClassesInSrc(string srcFolder)
    {
        string[] csFiles = Directory.GetFiles(srcFolder, "*.cs", SearchOption.AllDirectories);

        return [.. csFiles];
    }

    private static List<string> FetchTxtFiles(string projectFolder)
    {
        string[] csFiles = Directory.GetFiles(projectFolder, "*.txt", SearchOption.AllDirectories);

        return [.. csFiles];
    }
}
