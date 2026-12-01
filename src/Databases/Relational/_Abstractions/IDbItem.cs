using BindOpen.Data;
using BindOpen.Data.Objects;

namespace BindOpen.Databases.Relational;
    /// <summary>
    /// 
    /// </summary>
    public interface IDbObject : IBdoObject
    {
        /// <summary>
        /// The expression of this instance.
        /// </summary>
        IBdoExpression Expression { get; set; }

        /// <summary>
        /// Returns the string representation of this instance.
        /// </summary>
        /// <returns>Returns the string representation of this instance.</returns>
        string ToString();
    }
