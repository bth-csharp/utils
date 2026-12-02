using System.Text.RegularExpressions;

namespace Dice100.Tests;

public class GeneralTest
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
            this._targetDir = Path.Combine(workflowDir, "kmom05", "MiniStream");
        }
        else
        
        {
            var testDir = TestContext.CurrentContext.TestDirectory;
            var rootDir = Path.GetFullPath(Path.Combine(testDir, "..", "..", "..", ".."));
            this._targetDir = Path.Combine(rootDir, "MiniStream") ?? "";
        }
    }

    [Test]
    public void RequiredFiles()
    {
        Assert.That(Directory.Exists(_targetDir), Is.True, $"Katalogen saknas: {_targetDir}");

        var requiredFiles = new[]
        {
            "Program.cs",
            "media.txt",
            "src/IMedia.cs",
            "src/IRateable.cs",
            "src/FileHandler.cs",
            "src/Media.cs",
            "src/Podcast.cs",
            "src/Video.cs",
            "src/Movie.cs",
            "src/Series.cs",
            "src/MediaFactory.cs",
            "src/MediaLibrary.cs",
            "src/Menu.cs"
        };

        foreach (var file in requiredFiles)
        {
            var fullPath = Path.Combine(_targetDir, file);
            Assert.That(File.Exists(fullPath), Is.True, $"Filen saknas: {file}");
        }
        TestContext.Out.WriteLine("✅ Alla filer för kmom05 finns");
    }

    [Test]
    public void TextFileContainingAtLeastThreeStrings()
    {
        var filePath = Path.Combine(this._targetDir, "media.txt");

        Assert.That(File.Exists(filePath), Is.True, $"Filen saknas: {filePath}");

        var lines = File.ReadAllLines(filePath);
        var nonEmptyLines = lines.Where(l => !string.IsNullOrWhiteSpace(l)).ToList();

        Assert.That(nonEmptyLines, Has.Count.GreaterThanOrEqualTo(3),
            $"Filen måste innehålla minst 3 strängar, hittade {nonEmptyLines.Count}.");
        TestContext.Out.WriteLine("✅ Filen media.txt innehåller minst 3 rader");
    }

    [Test]
    public void RequiredClassDiagram()
    {
        Assert.That(Directory.Exists(_targetDir), Is.True, $"Katalogen saknas: {_targetDir}");

        var fullPath1 = Path.Combine(_targetDir, "..", "classdiagram.pdf");
        var fullPath2 = Path.Combine(_targetDir, "..", "classdiagram.png");

        bool exists = File.Exists(fullPath1) || File.Exists(fullPath2);

        Assert.That(exists, Is.True, "Klassdiagram saknas! Har du rätt filnamn?");
        Assert.That(
            (File.Exists(fullPath1) && !string.IsNullOrWhiteSpace(File.ReadAllText(fullPath1))) ||
            (File.Exists(fullPath2) && !string.IsNullOrWhiteSpace(File.ReadAllText(fullPath2))),
            Is.True, "Aj då, tom fil.");

        TestContext.Out.WriteLine("✅ Klassdiagram finns");
    }

    [Test]
    public void FilesNotContainingIO()
    {
        Assert.That(Directory.Exists(_targetDir), Is.True, $"Katalogen saknas: {_targetDir}");

        var requiredFiles = new[]
        {
            "Program.cs",
            "src/IMedia.cs",
            "src/IRateable.cs",
            "src/Media.cs",
            "src/Podcast.cs",
            "src/Video.cs",
            "src/Movie.cs",
            "src/Series.cs",
            "src/MediaFactory.cs",
            "src/MediaLibrary.cs"
        };

        foreach (var file in requiredFiles)
        {
            var filePath = Path.Combine(_targetDir, file);
            Assert.That(File.Exists(filePath), Is.True, $"Filen saknas: {file}");
            var content = File.ReadAllText(filePath) ?? "";
            bool hasForbiddenWords = content.Contains("Console.Write") || content.Contains("Console.Read");
            Assert.That(hasForbiddenWords, Is.False,
            $"Filen {file} får INTE innehålla in- och utmatning.");
        }
        TestContext.Out.WriteLine("✅ Bara Menu innehåller I/O (ok att FileHandler skriver ut vid Exception)");
    }

    [TestCase("MediaLibrary")]
    [TestCase("Menu.Run(")]
    [TestCase("new MediaLibrary(")]
    [TestCase("using MiniStream.src")]
    public void MainProgramContaining(string name)
    {
        var filePath = Path.Combine(this._targetDir, "Program.cs");

        Assert.That(File.Exists(filePath), Is.True, $"Filen saknas: {filePath}");

        var content = File.ReadAllText(filePath) ?? "";

        Assert.That(content, Does.Contain(name),
        $"{name} ska endast användas i huvudprogrammet 'Program.cs'.");

        TestContext.Out.WriteLine($"✅ Program.cs innehåller klasserna MediaLibrary och Menu ok");
    }

    [TestCase("IMedia ")]
    [TestCase("IRateable ")]
    [TestCase("Media ")]
    [TestCase("Podcast ")]
    [TestCase("Video ")]
    [TestCase("Movie ")]
    [TestCase("Series ")]
    [TestCase("MediaFactory ")]
    [TestCase("FileHandler ")]
    [TestCase("static")]
    [TestCase("void")]
    [TestCase("main")]
    public void MainProgramNotContaining(string name)
    {
        var filePath = Path.Combine(this._targetDir, "Program.cs");

        Assert.That(File.Exists(filePath), Is.True, $"Filen saknas: {filePath}");

        var content = File.ReadAllText(filePath) ?? "";

        Assert.That(content, Does.Not.Contain(name),
        $"{name} ska INTE användas i huvudprogrammet 'Program.cs'.");

        TestContext.Out.WriteLine($"✅ Program.cs har ok innehåll");
    }

    [Test]
    public void MediaContainingThis()
    {
        var filePath = Path.Combine(this._targetDir, "src/Media.cs");

        Assert.That(File.Exists(filePath), Is.True, $"Filen saknas: {filePath}");

        var content = File.ReadAllText(filePath) ?? "";

        var totalTitleCount = Regex.Matches(content, "_title").Count;
        var thisTitleCount = Regex.Matches(content, "this\\._title").Count;

        Assert.That(totalTitleCount, Is.EqualTo(thisTitleCount + 1),
        "_title ska endast användas direkt vid deklarationen — alla andra användningar ska vara this._title.");

        var totalYearCount = Regex.Matches(content, "_year").Count;
        var thisYearCount = Regex.Matches(content, "this\\._year").Count;

        Assert.That(totalYearCount, Is.EqualTo(thisYearCount + 1),
        "_year ska endast användas direkt vid deklarationen — alla andra användningar ska vara this._year.");

        TestContext.Out.WriteLine("✅ Använd this för att referera till attribut i klassen Media ok");
    }

    [Test]
    public void PodcastContainingThis()
    {
        var filePath = Path.Combine(this._targetDir, "src/Podcast.cs");

        Assert.That(File.Exists(filePath), Is.True, $"Filen saknas: {filePath}");

        var content = File.ReadAllText(filePath) ?? "";

        var totalHostCount = Regex.Matches(content, "_host").Count;
        var thisHostCount = Regex.Matches(content, "this\\._host").Count;

        Assert.That(totalHostCount, Is.EqualTo(thisHostCount + 1),
        "_host ska endast användas direkt vid deklarationen — alla andra användningar ska vara this._host.");

        var totalEpisodeCount = Regex.Matches(content, "_numberOfEpisodes").Count;
        var thisEpisodeCount = Regex.Matches(content, "this\\._numberOfEpisodes").Count;

        Assert.That(totalEpisodeCount, Is.EqualTo(thisEpisodeCount + 1),
        "_numberOfEpisodes ska endast användas direkt vid deklarationen — alla andra användningar ska vara this._numberOfEpisodes .");

        TestContext.Out.WriteLine("✅ Använd this för att referera till attribut i klassen Podcast ok");
    }

    [TestCase("Video")]
    [TestCase("Movie")]
    [TestCase("Series")]
    [TestCase("Podcast")]
    public void ClassContainingOk(string className)
    {
        var filePath = Path.Combine(this._targetDir, $"src/{className}.cs");

        Assert.That(File.Exists(filePath), Is.True, $"Filen saknas: {filePath}");

        var content = File.ReadAllText(filePath) ?? "";
        var thisCount = Regex.Matches(content, "this\\._").Count;
        var baseCount = Regex.Matches(content, "base\\.").Count;
        var staticNewCount = Regex.Matches(content, "public static new List<string> Prompts()").Count;

        Assert.That(thisCount, Is.GreaterThanOrEqualTo(3), $"Använd this i {className}");
        Assert.That(baseCount, Is.GreaterThanOrEqualTo(2), $"Använd base i {className}");
        Assert.That(staticNewCount, Is.EqualTo(1), $"Använd public static new List<string> Prompts() i {className}");

        TestContext.Out.WriteLine("✅ Video, Movie, Series och Podcast innehåll ok");
    }

    [TestCase("Video", "Video : Media")]
    [TestCase("Movie", "Movie : Video")]
    [TestCase("Series", "Series : Video")]
    [TestCase("Podcast", "Podcast : Media")]
    public void ClassInheritanceOk(string className, string str)
    {
        var filePath = Path.Combine(this._targetDir, $"src/{className}.cs");

        Assert.That(File.Exists(filePath), Is.True, $"Filen saknas: {filePath}");

        var content = File.ReadAllText(filePath) ?? "";
        var thisCount = Regex.Matches(content, "this\\._").Count;
        var baseCount = Regex.Matches(content, "base\\.").Count;
        var staticNewCount = Regex.Matches(content, "public static new List<string> Prompts()").Count;

        Assert.That(content, Does.Contain($"{str}"), $"{className} ska ha arvet {str}");

        TestContext.Out.WriteLine("✅ Video, Movie, Series och Podcast arv ok (tips kör dotnet format om fel)");
    }


    [TestCase("public interface IMedia")]
    [TestCase("List<string> GetMediaInfo();")]
    [TestCase("string GetInformation();")]
    [TestCase("string Play();")]
    [TestCase("string ToFileFormat();")]
    public void IMedialContainingOk(string str)
    {
        var filePath = Path.Combine(this._targetDir, "src/IMedia.cs");

        Assert.That(File.Exists(filePath), Is.True, $"Filen saknas: {filePath}");

        var content = File.ReadAllText(filePath) ?? "";

        Assert.That(content, Does.Contain($"{str}"), $"Ska ha strängen {str}");

        TestContext.Out.WriteLine("✅ IMedia innehåll ok");
    }

    [TestCase("public interface IRateable")]
    [TestCase("int GetRating();")]
    [TestCase("bool Rate(int rating);")]
    public void IRateableContainingOk(string str)
    {
        var filePath = Path.Combine(this._targetDir, "src/IRateable.cs");

        Assert.That(File.Exists(filePath), Is.True, $"Filen saknas: {filePath}");

        var content = File.ReadAllText(filePath) ?? "";

        Assert.That(content, Does.Contain($"{str}"), $"Ska ha strängen {str}");

        TestContext.Out.WriteLine("✅ IRateable innehåll ok");
    }

    [TestCase("Media")]
    [TestCase("Podcast")]
    [TestCase("FileHandler")]
    [TestCase("Video")]
    [TestCase("Movie")]
    [TestCase("Series")]
    [TestCase("MediaFactory")]
    [TestCase("MediaLibrary")]
    [TestCase("Menu")]
    public void ClassNotContainingLambda(string className)
    {
        var filePath = Path.Combine(this._targetDir, $"src/{className}.cs");

        Assert.That(File.Exists(filePath), Is.True, $"Filen saknas: {filePath}");
        var content = File.ReadAllText(filePath) ?? "";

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
        TestContext.Out.WriteLine($"✅ {className} innehåller inte lambdafunktioner ok");
    }

    [TestCase("Media")]
    [TestCase("Podcast")]
    [TestCase("FileHandler")]
    [TestCase("Video")]
    [TestCase("Movie")]
    [TestCase("Series")]
    [TestCase("MediaFactory")]
    [TestCase("MediaLibrary")]
    [TestCase("Menu")]
    public void ClassesMayNotContainLinq(string className)
    {
        var filePath = Path.Combine(this._targetDir, $"src/{className}.cs");

        Assert.That(File.Exists(filePath), Is.True, $"Filen saknas: {filePath}");

        var content = File.ReadAllText(filePath) ?? "";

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
        TestContext.Out.WriteLine($"✅ {className} innehåller inte Linq ok");
    }
}
