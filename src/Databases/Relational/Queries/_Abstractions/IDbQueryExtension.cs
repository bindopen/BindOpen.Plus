using System;
using System.Collections.Generic;
using System.Linq;

namespace BindOpen.Databases.Relational;
    /// <summary>
    /// This class represents an extension of the IDbQueryExtension enumeration.
    /// </summary>
    public static partial class IDbQueryExtension
    {
        /// <summary>
        /// Sets the data module of the specified query.
        /// </summary>
        /// <param name="query">The query to consider.</param>
        /// <param name="dataModule">The data module to consider.</param>
        /// <returns>Returns the query.</returns>
        public static T WithDataModule<T>(this T query, string dataModule)
            where T : IDbQuery
        {
            if (query != null)
            {
                query.DataModule = dataModule;
            }

            return query;
        }

        /// <summary>
        /// Sets the data table of the specified query.
        /// </summary>
        /// <param name="query">The query to consider.</param>
        /// <param name="table">The data table to consider.</param>
        /// <returns>Returns the query.</returns>
        public static T WithDataTable<T>(this T query, string table)
            where T : IDbQuery
        {
            if (query != null)
            {
                query.DataTable = table;
            }

            return query;
        }

        /// <summary>
        /// Sets the data table alias of the specified query.
        /// </summary>
        /// <param name="query">The query to consider.</param>
        /// <param name="tableAlias">The table alias to consider.</param>
        /// <returns>Returns the query.</returns>
        public static T WithDataTableAlias<T>(this T query, string tableAlias)
            where T : IDbQuery
        {
            if (query != null)
            {
                query.DataTableAlias = tableAlias;
            }

            return query;
        }

        /// <summary>
        /// Sets the schema of the specified query.
        /// </summary>
        /// <param name="query">The query to consider.</param>
        /// <param name="schema">The schema to consider.</param>
        /// <returns>Returns the query.</returns>
        public static T WithSchema<T>(this T query, string schema)
            where T : IDbQuery
        {
            if (query != null)
            {
                query.Schema = schema;
            }

            return query;
        }

        /// <summary>
        /// Sets the kind of the specified query.
        /// </summary>
        /// <param name="query">The query to consider.</param>
        /// <param name="kind">The kind to consider.</param>
        /// <returns>Returns the query.</returns>
        public static T WithKind<T>(this T query, DbQueryKind kind)
            where T : IDbQuery
        {
            if (query != null)
            {
                query.Kind = kind;
            }

            return query;
        }

        /// <summary>
        /// Sets the Common Table Expressions of the specified query.
        /// </summary>
        /// <param name="query">The query to consider.</param>
        /// <param name="tables">The tables to consider.</param>
        /// <returns>Returns the query.</returns>
        public static T WithCTE<T>(this T query, params IDbTable[] tables)
            where T : IDbQuery
        {
            if (query != null)
            {
                query.CTETables = tables.ToList();
            }

            return query;
        }

        /// <summary>
        /// Sets the Common Table Expressions of the specified query.
        /// </summary>
        /// <param name="query">The query to consider.</param>
        /// <param name="isRecursive">A value indicating whether the CTE is recursive.</param>
        /// <param name="tables">The tables to consider.</param>
        /// <returns>Returns the query.</returns>
        public static T WithCTE<T>(this T query, bool isRecursive, params IDbTable[] tables)
            where T : IDbQuery
        {
            if (query != null)
            {
                query.IsCTERecursive = isRecursive;
                query.CTETables ??= new List<IDbTable>();
                query.CTETables.AddRange(tables);
            }

            return query;
        }

        /// <summary>
        /// Adds sub queries to the specified query.
        /// </summary>
        /// <param name="query">The query to consider.</param>
        /// <param name="queries">The sub queries to consider.</param>
        /// <returns>Returns the query.</returns>
        public static T UseSubQueries<T>(this T query, params IDbQuery[] queries)
            where T : IDbQuery
        {
            throw new NotImplementedException();
        }
    }
