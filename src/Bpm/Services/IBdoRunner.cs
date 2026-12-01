using BindOpen.Data;
using BindOpen.Data.Meta;
using BindOpen.Logging;
using BindOpen.Logging.Loggers;
using BindOpen.Scoping;
using Microsoft.Extensions.Hosting;
using System.Threading;
using System.Threading.Tasks;

namespace BindOpen.Bpm.Services
{
    /// <summary>
    /// This class represents a job.
    /// </summary>
    public interface IBdoRunner : IBdoScoped, IHostedService, IReferenced, IIdentified, IBdoLoggerTracked
    {
        // ------------------------------------------
        // PROPERTIES
        // ------------------------------------------

        #region Properties

        /// <summary>
        /// The current execution state of this instance.
        /// </summary>
        ProcessExecutionState State { get; }

        /// <summary>
        /// The description of this instance.
        /// </summary>
        IBdoMetaSet VariableSet { get; set; }

        #endregion

        // ------------------------------------------
        // METHODS
        // ------------------------------------------

        #region Methods

        /// <summary>
        /// Stops the runner.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token to consider.</param>
        /// <param name="status">The process execution status to consider.</param>
        Task StopAsync(
            CancellationToken cancellationToken,
            ProcessExecutionStatus status = ProcessExecutionStatus.Completed);

        #endregion
    }
}
