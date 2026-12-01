namespace BindOpen.Databases.Relational;
    /// <summary>
    /// This class represents an extension of the IDbTableExtension enumeration.
    /// </summary>
    public static partial class IDbDerivedTableExtension
    {
        /// <summary>
        /// Sets the query of the specified derived table.
        /// </summary>
        /// <param name="table">The table to consider.</param>
        /// <param name="query">The query to consider.</param>
        /// <returns>Returns the table.</returns>
        public static T WithQuery<T>(this T table, IDbQuery query)
            where T : IDbDerivedTable
        {
            if (table != null)
            {
                table.Query = query;
            }

            return table;
        }
    }
