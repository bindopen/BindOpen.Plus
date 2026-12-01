using BindOpen.Data.Services;
using BindOpen.Databases.Connectors;
using BindOpen.Logging;
using System;

namespace BindOpen.Databases;
    /// <summary>
    /// 
    /// </summary>
    public interface IBdoDbRepository : IBdoDbConnected, IBdoRepository
    {
        /// <summary>
        /// The connector of this instance.
        /// </summary>
        new IBdoDbConnector Connector { get; set; }

        /// <summary>
        /// Performs the action using a database connection.
        /// </summary>
        /// <param name="action">The action to perform.</param>
        /// <param name="autoConnect">A value indicating whether to automatically connect.</param>
        /// <param name="log">The log to consider.</param>
        void UsingConnection(Action<IBdoDbConnection, IBdoLog> action, bool autoConnect = true, IBdoLog log = null);
    }
