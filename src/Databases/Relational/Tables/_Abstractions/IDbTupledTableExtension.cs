using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Databases.Relational;
    /// <summary>
    /// This class represents an extension of the IDbTableExtension enumeration.
    /// </summary>
    public static partial class IDbTupledTableExtension
    {
        /// <summary>
        /// Sets the tuples of the specified tupled table.
        /// </summary>
        /// <param name="table">The table to consider.</param>
        /// <param name="tuples">The tuples to consider.</param>
        /// <returns>Returns the table.</returns>
        public static T WithTuples<T>(this T table, params IDbTuple[] tuples)
            where T : IDbTupledTable
        {
            if (table != null)
            {
                table.Tuples = tuples?.ToList();
            }

            return table;
        }

        /// <summary>
        /// Adds the specified tuples to the tupled table.
        /// </summary>
        /// <param name="table">The table to consider.</param>
        /// <param name="tuples">The tuples to consider.</param>
        /// <returns>Returns the table.</returns>
        public static T AddTuples<T>(this T table, params IDbTuple[] tuples)
            where T : IDbTupledTable
        {
            if (table != null)
            {
                table.Tuples ??= new List<IDbTuple>();
                table.Tuples.AddRange(tuples);
            }

            return table;
        }
    }
