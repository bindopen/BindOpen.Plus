using BindOpen.Commands.Tests;
using NUnit.Framework;
using System.Diagnostics;

namespace BindOpen.Commands;

[TestFixture]
public class HelpTests
{
    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
    }

    [Test]
    public void FlatOptionsTest()
    {
        var options = OptionSetFaker.CreateFlat();

        var help = SystemData.Scope.GetHelpText(options);

        Trace.WriteLine(help);

        Assert.That(!string.IsNullOrEmpty(help), "Could not generate help text");
    }
}
