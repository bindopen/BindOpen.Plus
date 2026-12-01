namespace BindOpen.Databases.Relational;
    /// <summary>
    /// This class represents an extension of the IDbTableExtension enumeration.
    /// </summary>
    public static partial class IDbTableExtension
    {
        /// <summary>
        /// Sets the alias of the specified table.
        /// </summary>
        /// <param name="table">The table to consider.</param>
        /// <param name="alias">The alias to consider.</param>
        /// <returns>Returns the table.</returns>
        public static T WithAlias<T>(this T table, string alias)
            where T : IDbTable
        {
            if (table != null)
            {
                table.Alias = alias;
            }

            return table;
        }

        /// <summary>
        /// Sets the data module of the specified table.
        /// </summary>
        /// <param name="table">The table to consider.</param>
        /// <param name="dataModule">The data module to consider.</param>
        /// <returns>Returns the table.</returns>
        public static T WithDataModule<T>(this T table, string dataModule)
            where T : IDbTable
        {
            if (table != null)
            {
                table.DataModule = dataModule;
            }

            return table;
        }

        /// <summary>
        /// Sets the schema of the specified table.
        /// </summary>
        /// <param name="table">The table to consider.</param>
        /// <param name="schema">The schema to consider.</param>
        /// <returns>Returns the table.</returns>
        public static T WithSchema<T>(this T table, string schema)
            where T : IDbTable
        {
            if (table != null)
            {
                table.Schema = schema;
            }

            return table;
        }
    }
