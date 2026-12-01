using BindOpen.Data;
using BindOpen.Data.Objects;

namespace BindOpen.Databases.Relational;
    /// <summary>
    /// This class represents an extension of the IDbTableExtension enumeration.
    /// </summary>
    public static partial class IDbJoinedTableExtension
    {
        /// <summary>
        /// Sets the kind of the specified joined table.
        /// </summary>
        /// <param name="table">The table to consider.</param>
        /// <param name="kind">The kind to consider.</param>
        /// <returns>Returns the table.</returns>
        public static T WithKind<T>(this T table, DbQueryJoinKind kind)
            where T : IDbJoinedTable
        {
            if (table != null)
            {
                table.Kind = kind;
            }

            return table;
        }

        /// <summary>
        /// Sets the table of the specified joined table.
        /// </summary>
        /// <param name="table">The table to consider.</param>
        /// <param name="subTable">The sub table to consider.</param>
        /// <returns>Returns the table.</returns>
        public static T WithTable<T>(this T table, IDbTable subTable)
            where T : IDbJoinedTable
        {
            if (table != null)
            {
                table.Table = subTable;
            }

            return table;
        }

        /// <summary>
        /// Sets the condition of the specified joined table.
        /// </summary>
        /// <param name="table">The table to consider.</param>
        /// <param name="exp">The condition to consider.</param>
        /// <returns>Returns the table.</returns>
        public static T WithCondition<T>(this T table, IBdoExpression exp)
            where T : IDbJoinedTable
        {
            if (table != null)
            {
                table.Condition = exp;
            }

            return table;
        }
    }
