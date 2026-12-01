using BindOpen.Data;
using BindOpen.Data.Schema;

namespace BindOpen.Commands;

/// <summary>
/// This class represents a option factory.
/// </summary>
public static partial class BdoCommands
{
    /// <summary>
    /// Instantiates a new instance of the OptionSpec class.
    /// </summary>
    /// <param name="name">The name of the option to add.</param>
    public static IOption NewOption(
        string name = null)
        => NewOption(LabelFormats.OnlyName, RequirementLevels.Optional, name);

    /// <summary>
    /// Instantiates a new instance of the OptionSpec class.
    /// </summary>
    /// <param name="format">The label format to consider.</param>
    /// <param name="name">The name of the option to add.</param>
    public static IOption NewOption(
        LabelFormats format,
        string name = null)
        => NewOption(format, DataValueTypes.Any, RequirementLevels.Optional, name);

    /// <summary>
    /// Instantiates a new instance of the OptionSpec class.
    /// </summary>
    /// <param name="valueType">The data value type to consider.</param>
    /// <param name="name">The name of the option to add.</param>
    public static IOption NewOption(
        DataValueTypes valueType,
        string name = null)
        => NewOption(LabelFormats.NameSpaceValue, valueType, RequirementLevels.Optional, name);

    /// <summary>
    /// Instantiates a new instance of the OptionSpec class.
    /// </summary>
    /// <param name="requirementLevel">The requirement level to consider.</param>
    /// <param name="name">The name of the option to add.</param>
    public static IOption NewOption(
        RequirementLevels requirementLevel,
        string name = null)
        => NewOption(LabelFormats.OnlyName, requirementLevel, name);

    /// <summary>
    /// Instantiates a new instance of the OptionSpec class.
    /// </summary>
    /// <param name="format">The label format to consider.</param>
    /// <param name="requirementLevel">The requirement level to consider.</param>
    /// <param name="name">The name of the option to add.</param>
    public static IOption NewOption(
        LabelFormats format,
        RequirementLevels requirementLevel,
        string name = null)
        => NewOption(format, DataValueTypes.Any, requirementLevel, name);

    /// <summary>
    /// Instantiates a new instance of the OptionSpec class.
    /// </summary>
    /// <param name="valueType">The data value type to consider.</param>
    /// <param name="requirementLevel">The requirement level to consider.</param>
    /// <param name="name">The name of the option to add.</param>
    public static IOption NewOption(
        DataValueTypes valueType,
        RequirementLevels requirementLevel,
        string name = null)
        => NewOption(LabelFormats.NameSpaceValue, valueType, requirementLevel, name);

    /// <summary>
    /// Instantiates a new instance of the OptionSpec class.
    /// </summary>
    /// <param name="format">The label format to consider.</param>
    /// <param name="valueType">The data value type to consider.</param>
    /// <param name="name">The name of the option to add.</param>
    public static IOption NewOption(
        LabelFormats format,
        DataValueTypes valueType,
        string name = null)
        => NewOption(format, valueType, RequirementLevels.Optional, name);

    /// <summary>
    /// Instantiates a new instance of the OptionSpec class.
    /// </summary>
    /// <param name="format">The label format to consider.</param>
    /// <param name="valueType">The data value type to consider.</param>
    /// <param name="requirementLevel">The requirement level to consider.</param>
    /// <param name="name">The name of the option to add.</param>
    public static IOption NewOption(
        LabelFormats format,
        DataValueTypes valueType,
        RequirementLevels requirementLevel,
        string name = null)
    {
        var option = BdoData.NewSchema<Option>();

        option
            .WithLabel(format)
            .WithName(name)
            .WithDataType(valueType)
            .AddRequirement(requirementLevel);

        return option;
    }

    // Section

    /// <summary>
    /// Instantiates a new instance of the OptionSpec class.
    /// </summary>
    /// <param name="requirementLevel">The requirement level to consider.</param>
    /// <param name="name">The name of the option to add.</param>
    /// <param name="children">The child options to add.</param>
    public static IOption NewOption(
        RequirementLevels requirementLevel,
        string name = null,
        params IOption[] children)
        => NewOption(LabelFormats.Any, DataValueTypes.Any, requirementLevel)
            .WithName(name)
            .WithChildren(children);

    /// <summary>
    /// Instantiates a new instance of the OptionSpec class.
    /// </summary>
    /// <param name="name">The name of the option to add.</param>
    /// <param name="children">The child options to add.</param>
    public static IOption NewOption(
        string name,
        params IOption[] children)
        => NewOption(RequirementLevels.Optional, name, children);

    /// <summary>
    /// Instantiates a new instance of the OptionSpec class.
    /// </summary>
    /// <param name="children">The child options to add.</param>
    public static IOption NewOption(
        params IOption[] children)
        => NewOption(null as string, children);

    // From

    /// <summary>
    /// Instantiates a new instance of the OptionSpec class.
    /// </summary>
    /// <param name="name">The name of the option to add.</param>
    public static TOption NewOptionFrom<TType, TOption>(string name = null)
        where TOption : IOption, new()
    {
        var options = BdoData.NewSchemaFrom<TType, TOption>(name);

        return options;
    }

    /// <summary>
    /// Instantiates a new instance of the OptionSpec class.
    /// </summary>
    public static IOption NewOptionFrom<TType>()
        => NewOptionFrom<TType, Option>(null);
}
