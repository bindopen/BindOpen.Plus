using BindOpen.Data.Meta;
using BindOpen.Data.Schema;
using System;
using System.Collections.Generic;

namespace BindOpen.Commands;

/// <summary>
/// This interface represents an option specification.
/// </summary>
public interface IOption : IBdoSchema
{
    /// <summary>
    /// Gets or sets the option executions.
    /// </summary>
    List<(Predicate<IBdoMetaData> Condition, Action Action)> Executions { get; set; }
}