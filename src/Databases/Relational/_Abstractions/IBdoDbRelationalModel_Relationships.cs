using BindOpen.Data;
using BindOpen.Data.Objects;

namespace BindOpen.Databases.Relational;
    public partial interface IBdoDbRelationalModel
    {
        // Join conditions ---------------------------------------

        /// <summary>
        /// Gets the join condition for the named relationship.
        /// </summary>
        /// <param name="name">The name of the relationship.</param>
        /// <param name="table1Alias">The optional alias for the first table.</param>
        /// <param name="table2Alias">The optional alias for the second table.</param>
        /// <returns>The join condition expression.</returns>
        IBdoExpression JoinCondition(
            string name,
            string table1Alias = null,
            string table2Alias = null);

        /// <summary>
        /// Gets the join condition for the relationship between <typeparamref name="T1"/> and <typeparamref name="T2"/>.
        /// </summary>
        /// <typeparam name="T1">The type of the first related entity.</typeparam>
        /// <typeparam name="T2">The type of the second related entity.</typeparam>
        /// <param name="table1Alias">The optional alias for the first table.</param>
        /// <param name="table2Alias">The optional alias for the second table.</param>
        /// <returns>The join condition expression.</returns>
        IBdoExpression JoinCondition<T1, T2>(
            string table1Alias = null,
            string table2Alias = null);

        // Relationships ---------------------------------------

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        IDbTableRelationship Relationship(string name);

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T1"></typeparam>
        /// <typeparam name="T2"></typeparam>
        /// <returns></returns>
        IDbTableRelationship Relationship<T1, T2>();
    }
