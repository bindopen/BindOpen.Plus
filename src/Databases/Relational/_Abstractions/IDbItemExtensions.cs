using BindOpen.Data;
using BindOpen.Data.Objects;

namespace BindOpen.Databases.Relational;
    /// <summary>
    /// This class represents an extension of the IDbFieldExtension enumeration.
    /// </summary>
    public static class IDbItemExtensions
    {
        /// <summary>
        /// Associates the specified expression with the specified field.
        /// </summary>
        /// <param name="field">The field to consider.</param>
        /// <param name="exp">The expression to consider.</param>
        /// <returns>Returns the field.</returns>
        public static IDbField WithExpression(this IDbField field, IBdoExpression exp)
        {
            if (field != null)
            {
                field.Expression = exp;
            }

            return field;
        }
    }
