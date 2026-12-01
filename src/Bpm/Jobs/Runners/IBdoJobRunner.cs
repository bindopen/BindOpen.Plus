using BindOpen.Bpm.Activities;
using BindOpen.Bpm.Services;
using System.Threading;
using System.Threading.Tasks;

namespace BindOpen.Bpm.Jobs
{
    /// <summary>
    /// This class represents a job.
    /// </summary>
    public interface IBdoJobRunner : IBdoRunner
    {
        // ------------------------------------------
        // PROPERTIES
        // ------------------------------------------

        #region Properties

        /// <summary>
        /// The description of this instance.
        /// </summary>
        IBdoJob Job { get; set; }

        #endregion

        // ------------------------------------------
        // METHODS
        // ------------------------------------------

        #region Methods

        /// <summary>
        /// Restarts the job.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token to consider.</param>
        Task RestartAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Resumes the job.
        /// </summary>
        Task ResumeAsync();

        /// <summary>
        /// Pauses the job.
        /// </summary>
        Task PauseAsync();

        #endregion

        /// <summary>
        /// Subscribes the given runner to this instance.
        /// </summary>
        /// <param name="runner">The runner to consider.</param>
        void Subscribe(IBdoActivityRunner runner);

        /// <summary>
        /// Unsubscribes the given runner from this instance.
        /// </summary>
        /// <param name="runner">The runner to consider.</param>
        void Unsubscribe(IBdoActivityRunner runner);

        /// <summary>
        /// Clears all subscriptions of this instance.
        /// </summary>
        void ClearSubscriptions();

    }
}
