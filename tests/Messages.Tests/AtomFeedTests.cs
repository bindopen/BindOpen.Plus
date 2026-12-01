using BindOpen.Messages.Tests;
using NUnit.Framework;

namespace BindOpen.Messages.Atom;

/// <summary>
/// Tests for Atom feed loading and item retrieval.
/// </summary>
[TestFixture]
public class AtomFeedTests
{
    private string feedUri = SystemData.StorageUri + "news/atom/releases.atom";

    /// <summary>
    /// Initializes the test fixture.
    /// </summary>
    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
    }

    /// <summary>
    /// Tests loading an Atom feed from a local file.
    /// </summary>
    [Test]
    public void LoadAtomFeedTest_Local()
    {
        var feed = AtomFeedHandler.GetFeed(
            feedUri,
            titleMaxCharacterNumber: 25,
            descriptionMaxCharacterNumber: 25);
    }

    /// <summary>
    /// Tests loading an Atom feed from a web URL.
    /// </summary>
    [Test]
    public void LoadAtomFeedTest_Web()
    {
    }

    /// <summary>
    /// Tests getting an Atom feed item.
    /// </summary>
    [Test]
    public void GetAtomFeedItemTest()
    {
    }
}
