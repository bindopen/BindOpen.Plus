using BindOpen.Bpm.Jobs;
using BindOpen.Data;
using BindOpen.Data.Meta;
using BindOpen.Logging;
using BindOpen.Logging.Loggers;
using BindOpen.Scoping;
using Microsoft.Extensions.Hosting;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BindOpen.Bpm.Activities
{
    /// <summary>
    /// This class represents a job.
    /// </summary>
    public abstract class BdoActivityRunner : BackgroundService, IBdoActivityRunner
    {
        // ------------------------------------------
        // PROPERTIES
        // ------------------------------------------

        #region Properties

        /// <summary>
        /// The unique identifier of this instance.
        /// </summary>
        public string Identifier { get; set; }

        /// <summary>
        /// The current execution state of this instance.
        /// </summary>
        protected ProcessExecutionState _state = ProcessExecutionState.None;

        /// <summary>
        /// The current execution state of this instance.
        /// </summary>
        public ProcessExecutionState State { get => _state; protected set { _state = value; } }

        /// <summary>
        /// The scope of this instance.
        /// </summary>
        public IBdoScope Scope { get; set; }

        /// <summary>
        /// The logger of this instance.
        /// </summary>
        public IBdoLogger Logger { get; set; }

        /// <summary>
        /// The loggers of this instance.
        /// </summary>
        public List<IBdoLogger> Loggers { get; set; }

        /// <summary>
        /// The description of this instance.
        /// </summary>
        public IBdoActivity Activity { get; set; }

        /// <summary>
        /// The execution mode of this instance.
        /// </summary>
        public RuntimeModes RuntimeMode { get; set; }

        /// <summary>
        /// The input details of this instance.
        /// </summary>
        public IBdoMetaSet InputDetail { get; set; }

        /// <summary>
        /// The variable set of this instance.
        /// </summary>
        public IBdoMetaSet VariableSet { get; set; }

        /// <summary>
        /// The parent of this instance.
        /// </summary>
        public IBdoJobRunner Parent { get; set; }

        #endregion

        // ------------------------------------------
        // CONSTRUCTORS
        // ------------------------------------------

        #region Constructors

        /// <summary>
        /// Instantiates a new instance of the BdoActivityRunner class.
        /// </summary>
        public BdoActivityRunner()
        {
        }

        #endregion

        /// <summary>
        /// Returns the unique key of this instance.
        /// </summary>
        /// <returns>Returns the unique key of this instance.</returns>
        public string Key() => Identifier;

        // ------------------------------------------
        // METHODS
        // ------------------------------------------

        #region Methods

        /// <summary>
        /// Stops the activity.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token to consider.</param>
        /// <param name="status">The process execution status to consider.</param>
        public virtual async Task StopAsync(
            CancellationToken cancellationToken,
            ProcessExecutionStatus status = ProcessExecutionStatus.Completed)
        {
            if (!ProcessExecutionState.Ended.ToStatuses().Contains(status)) return;

            // we set the execution as ended

            _state = ProcessExecutionState.Ended;

            //var transaction = Logger?.NewTransaction();

            //transaction
            //    .PatchExecution(q => q.State, _state)
            //    .PatchExecution(q => q.Status, status);
            //await transaction.Commit();

            // we stop the task

            await base.StopAsync(cancellationToken);

            // we update log

            switch (status)
            {
                case ProcessExecutionStatus.Completed:
                    //transaction
                    //    .PatchExecution(q => q.Index, progressMax ?? 100)
                    //    .CreateEvent(EventKinds.Checkpoint, "Task completed");
                    break;
                case ProcessExecutionStatus.NothingDone:
                    //transaction
                    //    .PatchExecution(q => q.Index, progressMax ?? 100)
                    //    .CreateEvent(EventKinds.Checkpoint, "Task completed with nothing done");
                    break;
                case ProcessExecutionStatus.Stopped_Exception:
                    //transaction.CreateEvent(EventKinds.Checkpoint, "Task stopped by exception");
                    break;
                case ProcessExecutionStatus.Stopped_User:
                    //transaction.CreateEvent(EventKinds.Checkpoint, "Task stopped by user");
                    break;
                default:
                    //transaction.CreateEvent(EventKinds.Checkpoint, "Task stopped");
                    break;
            }

            //await transaction.Commit();
        }

        #endregion
    }
}
