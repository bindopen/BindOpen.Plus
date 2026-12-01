using BindOpen.Data.Meta;
using BindOpen.Scoping;

namespace BindOpen.Commands.Tests;

/// <summary>
/// This class represents a fake class.
/// </summary>
[BdoEntity()]
public class OptionFake
{
    // ------------------------------------------
    // PROPERTIES
    // ------------------------------------------

    #region Properties

    /// <summary>
    /// Gets or sets the help value.
    /// </summary>
    [BdoProperty("help")]
    public bool Help { get; set; }

    /// <summary>
    /// Gets or sets the version value.
    /// </summary>
    [BdoProperty("version")]
    public string Version { get; set; }

    /// <summary>
    /// Gets or sets the input value.
    /// </summary>
    [BdoProperty("input")]
    public int? Input { get; set; }

    #endregion

    /// <summary>
    /// Initializes a new instance of the <see cref="OptionFake"/> class.
    /// </summary>
    public OptionFake()
    {
    }
}