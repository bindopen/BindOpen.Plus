using BindOpen.Commands.Tests;
using NUnit.Framework;
using System.Diagnostics;

namespace BindOpen.Commands;

/// <summary>
/// Tests the help text generation.
/// </summary>
[TestFixture]
public class HelpTests
{
    /// <summary>
    /// One-time setup for the fixture.
    /// </summary>
    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
    }

    /// <summary>
    /// Tests the <see cref="BdoCommands.GetHelpText"/> method with flat options.
    /// </summary>
    [Test]
    public void FlatOptionsTest()
    {
        var options = OptionSetFaker.CreateFlat();

        var help = SystemData.Scope.GetHelpText(options);

        Trace.WriteLine(help);

        Assert.That(!string.IsNullOrEmpty(help), "Could not generate help text");
    }
}
