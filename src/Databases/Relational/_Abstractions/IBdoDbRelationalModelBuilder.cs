using System;
using System.Linq.Expressions;

namespace BindOpen.Databases.Relational;
    /// <summary>
    /// This interface defines a relational database model builder.
    /// </summary>
    public interface IBdoDbRelationalModelBuilder : IBdoDbModelBuilder
    {
        // Mutators ------------------

        /// <summary>
        /// Adds a table to the model.
        /// </summary>
        /// <param name="name">The name of the table.</param>
        /// <param name="table">The table to add.</param>
        /// <param name="fields">The fields of the table.</param>
        /// <returns>Returns the builder.</returns>
        IBdoDbRelationalModelBuilder AddTable(string name, IDbTable table, params IDbField[] fields);

        /// <summary>
        /// Adds a table to the model.
        /// </summary>
        /// <param name="table">The table to add.</param>
        /// <param name="fields">The fields of the table.</param>
        /// <returns>Returns the builder.</returns>
        IBdoDbRelationalModelBuilder AddTable(IDbTable table, params IDbField[] fields);

        /// <summary>
        /// Adds a table to the model.
        /// </summary>
        /// <param name="table">The table to add.</param>
        /// <param name="expressions">The expressions that define the fields of the table.</param>
        /// <returns>Returns the builder.</returns>
        IBdoDbRelationalModelBuilder AddTable<T>(IDbTable table, params Expression<Func<T, object>>[] expressions) where T : class;

        /// <summary>
        /// Adds a table to the model.
        /// </summary>
        /// <param name="expressions">The expressions that define the fields of the table.</param>
        /// <returns>Returns the builder.</returns>
        IBdoDbRelationalModelBuilder AddTable<T>(params Expression<Func<T, object>>[] expressions) where T : class;


        /// <summary>
        /// Adds a relationship to the model.
        /// </summary>
        /// <param name="name">The name of the relationship.</param>
        /// <param name="table1">The first table of the relationship.</param>
        /// <param name="table2">The second table of the relationship.</param>
        /// <param name="fieldMappings">The field mappings of the relationship.</param>
        /// <returns>Returns the builder.</returns>
        IBdoDbRelationalModelBuilder AddRelationship(string name, IDbTable table1, IDbTable table2, params (string field1Name, string field2Name)[] fieldMappings);

        /// <summary>
        /// Adds a relationship to the model.
        /// </summary>
        /// <param name="table1">The first table of the relationship.</param>
        /// <param name="table2">The second table of the relationship.</param>
        /// <param name="fieldMappings">The field mappings of the relationship.</param>
        /// <returns>Returns the builder.</returns>
        IBdoDbRelationalModelBuilder AddRelationship(IDbTable table1, IDbTable table2, params (string field1Name, string field2Name)[] fieldMappings);

        /// <summary>
        /// Adds a relationship to the model.
        /// </summary>
        /// <param name="name">The name of the relationship.</param>
        /// <param name="maapingsmappings">The field mappings of the relationship.</param>
        /// <returns>Returns the builder.</returns>
        IBdoDbRelationalModelBuilder AddRelationship<T1, T2>(string name, params (Expression<Func<T1, object>> field1, Expression<Func<T2, object>> field2)[] maapingsmappings);

        /// <summary>
        /// Adds a relationship to the model.
        /// </summary>
        /// <param name="mappings">The field mappings of the relationship.</param>
        /// <returns>Returns the builder.</returns>
        IBdoDbRelationalModelBuilder AddRelationship<T1, T2>(params (Expression<Func<T1, object>> field1, Expression<Func<T2, object>> field2)[] mappings);


        /// <summary>
        /// Adds a tuple to the model.
        /// </summary>
        /// <param name="name">The name of the tuple.</param>
        /// <param name="fields">The fields of the tuple.</param>
        /// <returns>Returns the builder.</returns>
        IBdoDbRelationalModelBuilder AddTuple(string name, params IDbField[] fields);

        /// <summary>
        /// Adds a query to the model.
        /// </summary>
        /// <param name="name">The name of the query.</param>
        /// <param name="query">The query to add.</param>
        /// <returns>Returns the builder.</returns>
        IBdoDbRelationalModelBuilder AddQuery(string name, IDbQuery query);

        /// <summary>
        /// Adds a query to the model.
        /// </summary>
        /// <param name="query">The query to add.</param>
        /// <returns>Returns the builder.</returns>
        IBdoDbRelationalModelBuilder AddQuery(IDbQuery query);
    }
