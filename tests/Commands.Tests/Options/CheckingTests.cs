using BindOpen.Commands.Tests;
using NUnit.Framework;

namespace BindOpen.Commands;

/// <summary>
/// Tests the checking of parsed arguments.
/// </summary>
[TestFixture]
public class CheckingTests
{
    private IOption _option;

    /// <summary>
    /// One-time setup for the fixture.
    /// </summary>
    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _option = OptionSetFaker.CreateFlat();
    }

    /// <summary>
    /// Tests the <see cref="ArgumentHelper.ParseArguments"/> method without checking.
    /// </summary>
    [Test]
    public void CheckArgumentsWithoutCheckTest()
    {
        var args = new[] { "--version", "1.0", "-h", "-i 123" };

        var parameters = SystemData.Scope.ParseArguments(args, _option, false);
        Assert.That(parameters?.Count == 3, "Bad argument parsing");

    }

    /// <summary>
    /// Tests the <see cref="ArgumentHelper.ParseArguments"/> method with checking.
    /// </summary>
    [Test]
    public void CheckArgumentsTest()
    {
        var args = new[] { "--version", "1.0", "-h", "-i 123" };

        var log = SystemData.CreateLog();

        var parameters = SystemData.Scope.ParseArguments(args, _option, log: log);
        Assert.That(parameters?.Count == 3, "Bad argument parsing");
    }
}
