namespace BindOpen.Bpm.Jobs
{
    /// <summary>
    /// This class represents a activity kind extension.
    /// </summary>
    public static class IBdoJobRunnerExtensions
    {
        /// <summary>
        /// Sets the job of the given runner.
        /// </summary>
        /// <typeparam name="T">The type of the runner.</typeparam>
        /// <param name="obj">The runner to consider.</param>
        /// <param name="job">The job to consider.</param>
        /// <returns>Returns the runner with its job set.</returns>
        public static T WithJob<T>(
            this T obj,
            IBdoJob job)
            where T : IBdoJobRunner
        {
            if (obj != null)
            {
                obj.Job = job;
            }
            return obj;
        }
    }
}