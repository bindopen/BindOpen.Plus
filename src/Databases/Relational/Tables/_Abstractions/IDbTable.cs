using BindOpen.Data;
using BindOpen.Scoping.Entities;

namespace BindOpen.Databases.Relational;
    /// <summary>
    /// Defines the members of a relational database table.
    /// </summary>
    public interface IDbTable : IBdoEntity, IDbObject, INamed
    {
        /// <summary>
        /// Gets or sets the alias of the table.
        /// </summary>
        string Alias { get; set; }

        /// <summary>
        /// Gets or sets the name of the schema to which the table belongs.
        /// </summary>
        string Schema { get; set; }

        /// <summary>
        /// Gets or sets the name of the data module that owns the table.
        /// </summary>
        string DataModule { get; set; }
    }
