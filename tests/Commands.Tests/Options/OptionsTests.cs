using BindOpen.Commands.Tests;
using NUnit.Framework;

namespace BindOpen.Commands;

[TestFixture]
public class OptionsTests
{
    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
    }

    [Test]
    public void FromClassTest()
    {
        var optionSet = BdoCommands.NewOptionFrom<OptionFake>();

        Assert.That(optionSet._Children?.Count == 3, "Bad argument parsing");
    }
}
