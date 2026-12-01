using BindOpen.Commands.Tests;
using NUnit.Framework;

namespace BindOpen.Commands;

/// <summary>
/// Tests the option creation.
/// </summary>
[TestFixture]
public class OptionsTests
{
    /// <summary>
    /// One-time setup for the fixture.
    /// </summary>
    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
    }

    /// <summary>
    /// Tests the <see cref="BdoCommands.NewOptionFrom{TType}"/> method from a class.
    /// </summary>
    [Test]
    public void FromClassTest()
    {
        var optionSet = BdoCommands.NewOptionFrom<OptionFake>();

        Assert.That(optionSet._Children?.Count == 3, "Bad argument parsing");
    }
}
