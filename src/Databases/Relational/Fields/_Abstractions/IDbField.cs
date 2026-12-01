using BindOpen.Data;
using BindOpen.Data.Objects;
using BindOpen.Scoping.Entities;

namespace BindOpen.Databases.Relational;
    /// <summary>
    /// Defines the members of a relational database field.
    /// </summary>
    public interface IDbField : IBdoEntity, IDbObject, INamed
    {
        /// <summary>
        /// Gets or sets the value expression of the field.
        /// </summary>
        IBdoExpression Value { get; set; }

        /// <summary>
        /// Gets or sets the alias of the field.
        /// </summary>
        string Alias { get; set; }

        /// <summary>
        /// Gets or sets the name of the data module that owns the field.
        /// </summary>
        string DataModule { get; set; }

        /// <summary>
        /// Gets or sets the name of the table to which the field belongs.
        /// </summary>
        string DataTable { get; set; }

        /// <summary>
        /// Gets or sets the alias of the table to which the field belongs.
        /// </summary>
        string DataTableAlias { get; set; }

        /// <summary>
        /// Gets or sets the name of the schema to which the field belongs.
        /// </summary>
        string Schema { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the field represents all columns (<c>*</c>).
        /// </summary>
        bool IsAll { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the field is a primary key.
        /// </summary>
        bool IsKey { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the field is a foreign key.
        /// </summary>
        bool IsForeignKey { get; set; }

        /// <summary>
        /// Gets or sets the size of the field, when applicable.
        /// </summary>
        int? Size { get; set; }

        /// <summary>
        /// Gets or sets the value type of the field.
        /// </summary>
        DataValueTypes ValueType { get; set; }

        /// <summary>
        /// Gets or sets the query associated with the field.
        /// </summary>
        IDbQuery Query { get; set; }

        /// <summary>
        /// Gets the full, qualified name of the field.
        /// </summary>
        /// <returns>The name of the field.</returns>
        string GetName();
    }
