namespace BindOpen.Databases.Relational;
    public partial interface IBdoDbRelationalModel
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="alias"></param>
        /// <returns></returns>
        IDbField[] Tuple(string name, string alias);

        /// <summary>
        /// Gets the fields of the tuple with the specified name and aliases.
        /// </summary>
        /// <param name="name">The name of the tuple.</param>
        /// <param name="aliases">The table aliases to consider.</param>
        /// <returns>Returns the fields.</returns>
        IDbField[] Tuple(string name, params (string tableName, string tableAlias)[] aliases);
    }
