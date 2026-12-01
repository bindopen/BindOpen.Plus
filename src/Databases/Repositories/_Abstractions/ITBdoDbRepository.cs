using BindOpen.Databases.Connectors;
using BindOpen.Scoping;

namespace BindOpen.Databases;
    /// <summary>
    /// 
    /// </summary>
    public interface ITBdoDbRepository<TConnector, TModel> : IBdoDbRepository
        where TConnector : class, IBdoDbConnector
        where TModel : class, IBdoDbModel
    {
        /// <summary>
        /// The connector of this instance.
        /// </summary>
        new TConnector Connector { get; set; }

        /// <summary>
        /// The model of this instance.
        /// </summary>
        TModel Model { get; }

        /// <summary>
        /// Sets the scope of this instance.
        /// </summary>
        /// <param name="scope">The scope to consider.</param>
        /// <returns>Returns the repository.</returns>
        ITBdoDbRepository<TConnector, TModel> WithScope(IBdoScope scope);
    }
