using BindOpen.Commands.Tests;
using BindOpen.Data;
using BindOpen.Data.Schema;
using NUnit.Framework;
using System.Threading.Tasks;

namespace BindOpen.Commands;

/// <summary>
/// Tests the invocation of parsed arguments.
/// </summary>
[TestFixture]
public class InvokingTests
{
    /// <summary>
    /// One-time setup for the fixture.
    /// </summary>
    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
    }

    /// <summary>
    /// Tests the <see cref="IBdoMetaSetExtensions.Invoke{T}"/> method with standard arguments.
    /// </summary>
    [Test]
    public void InvokeArgumentsTest()
    {
        var st = "";

        var options = BdoCommands.NewOption(
            BdoCommands.NewOption()
                .WithAliases("--version")
                .WithDataType(DataValueTypes.Text)
                .WithLabel(LabelFormats.NameSpaceValue)
                .Execute(() => { st = "default"; })
                .Execute(q => q.GetData<string>() == "1.0", () => { st = "1.0"; })
        );

        var scope = SystemData.Scope;

        var args = new[] { "--version", "1.2" };
        scope.ParseArguments(args, options).Invoke();
        Assert.That(st == "default", "Error with Invoke method");

        args = new[] { "--version", "1.0" };
        scope.ParseArguments(args, options).Invoke();
        Assert.That(st == "1.0", "Error with Invoke method");
    }

    /// <summary>
    /// Tests the <see cref="IBdoMetaSetExtensions.Invoke{T}"/> method with a custom invocation.
    /// </summary>
    [Test]
    public void CustomInvokeArgumentsTest()
    {
        var options = OptionSetFaker.CreateFlat();

        var args = new[] { "--version", "1.0", "-h", "-i 123" };

        var b = false;
        var scope = SystemData.Scope;

        var log = SystemData.CreateLog();

        scope.ParseArguments(args, options, log: log)
            .Invoke(q => q.GetData<string>("version") == "1.0", () => { b = true; });
        Assert.That(b, "Error with Invoke method");
    }

    /// <summary>
    /// Tests the <see cref="IBdoMetaSetExtensions.InvokeAsync{T}"/> method with standard arguments.
    /// </summary>
    [Test]
    public async Task InvokeAsyncArgumentsTest()
    {
        var options = OptionSetFaker.CreateFlat();

        var args = new[] { "--version", "1.0", "-h", "-i 123" };

        var b = false;
        var parameters = SystemData.Scope.ParseArguments(args, options);
        await parameters.InvokeAsync(q => q.GetData<string>("version") == "1.0", () => { b = true; return Task.CompletedTask; });
        Assert.That(b, "Error with Invoke method");
    }
}
