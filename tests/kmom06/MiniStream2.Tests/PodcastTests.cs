using MiniStream2.src;

namespace MiniStream2.Tests;

[TestFixture]
public class PodcastTests
{
    private Podcast _podcast = new Podcast("Teknikpodden", 2025, "Anna Svensson", 42);

    [SetUp]
    public void SetUp()
    {
        // Arrange
        this._podcast = new Podcast("Teknikpodden", 2025, "Anna Svensson", 42);
    }

    [Test]
    public void TestCreateContainsBaseInfoAndOwnInfo()
    {
        // Act
        List<string> info = this._podcast.GetMediaInfo();

        //Assert
        Assert.That(info.Count, Is.EqualTo(4));
        Assert.That(info[0], Is.EqualTo("Titel: Teknikpodden").Or.EqualTo("Title: Teknikpodden"));
        Assert.That(info[1], Is.EqualTo("År: 2025").Or.EqualTo("Year: 2025"));
        Assert.That(info[2], Does.Contain("Anna Svensson"));
        Assert.That(info[3], Does.Contain("42"));
    }

    [Test]
    public void TestAddNumberOfEpisodesOk()
    {
        // Act

        // Assert
    }

    [Test]
    public void TestAddNumberOfEpisodesNotOk()
    {
        // Act

        // Assert
    }
}
