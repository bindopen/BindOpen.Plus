namespace BindOpen.Databases.Relational;
    /// <summary>
    /// This interface represents a union clause of a database query.
    /// </summary>
    public interface IDbQueryUnionClause :
        IDbObject,
        IDbQueryClause
    {
        /// <summary>
        /// The kind of this instance.
        /// </summary>
        DbQueryUnionKind Kind { get; set; }

        /// <summary>
        /// Sets the kind of this instance.
        /// </summary>
        IDbQueryUnionClause WithKind(DbQueryUnionKind kind);

        /// <summary>
        /// The query of this instance.
        /// </summary>
        IDbSingleQuery Query { get; set; }

        /// <summary>
        /// Sets the kind of this instance.
        /// </summary>
        IDbQueryUnionClause WithQuery(IDbSingleQuery query);
    }
