using BindOpen.Data;
using BindOpen.Data.Meta;
using BindOpen.Data.Objects;
using BindOpen.Logging;
using BindOpen.Scoping;
using System;

namespace BindOpen.Commands;

/// <summary>
/// This class contains the IOption extension methods.
/// </summary>
public static class IOptionExtensions
{
    /// <summary>
    /// Executes the specified action.
    /// </summary>
    /// <param name="option">The option to consider.</param>
    /// <param name="action">The action to execute.</param>
    /// <returns>Returns the option.</returns>
    public static T Execute<T>(
        this T option,
        Action action)
        where T : IOption
        => option.Execute(null, action);

    /// <summary>
    /// Executes the specified action when the specified predicate matches.
    /// </summary>
    /// <param name="option">The option to consider.</param>
    /// <param name="predicate">The predicate to consider.</param>
    /// <param name="action">The action to execute.</param>
    /// <returns>Returns the option.</returns>
    public static T Execute<T>(
        this T option,
        Predicate<IBdoMetaData> predicate,
        Action action)
        where T : IOption
    {
        if (option != null)
        {
            option.Executions ??= new();
            option.Executions.Add((predicate, action));
        }

        return option;
    }

    /// <summary>
    /// Executes the specified action when the expression evaluation matches.
    /// </summary>
    /// <param name="option">The option to consider.</param>
    /// <param name="scope">The scope to consider.</param>
    /// <param name="expression">The expression to evaluate.</param>
    /// <param name="action">The action to execute.</param>
    /// <param name="varSet">The variable set to consider.</param>
    /// <param name="log">The log to consider.</param>
    /// <returns>Returns the option.</returns>
    public static T Execute<T>(
        this T option,
        IBdoScope scope,
        IBdoExpression expression,
        Action action,
        IBdoMetaSet varSet = null,
        IBdoLog log = null)
        where T : IOption
    {
        if (option != null && expression != null)
        {
            option.Executions ??= [];
            option.Executions.Add(((IBdoMetaData param) =>
            {
                var localVarSet = BdoData.NewSet(varSet)
                    .Add(BdoData.__VarName_This, param);

                var invoke = scope.Interpreter.Evaluate<bool?>(expression, localVarSet, log);

                return invoke ?? false;
            }, action));
        }

        return option;
    }
}