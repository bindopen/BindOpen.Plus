using BindOpen.Bpm.Activities;
using BindOpen.Data;
using BindOpen.Data.Meta;
using BindOpen.Logging;

namespace BindOpen.Bpm.Jobs
{
    /// <summary>
    /// This class represents a activity kind extension.
    /// </summary>
    public static class IBdoJobExtensions
    {
        /// <summary>
        /// Sets the priority of the given job.
        /// </summary>
        /// <typeparam name="T">The type of the job.</typeparam>
        /// <param name="obj">The job to consider.</param>
        /// <param name="priority">The priority to consider.</param>
        /// <returns>Returns the job with its priority set.</returns>
        public static T WithPriority<T>(
            this T obj,
            ActionPriorities priority)
            where T : IBdoJob
        {
            if (obj != null)
            {
                obj.Priority = priority;
            }
            return obj;
        }

        /// <summary>
        /// Sets the activity of the given job.
        /// </summary>
        /// <typeparam name="T">The type of the job.</typeparam>
        /// <param name="obj">The job to consider.</param>
        /// <param name="activity">The activity to consider.</param>
        /// <returns>Returns the job with its activity set.</returns>
        public static T WithActivity<T>(
            this T obj,
            IBdoActivity activity)
            where T : IBdoJob
        {
            if (obj != null)
            {
                obj.Activity = activity;
            }
            return obj;
        }

        /// <summary>
        /// Sets the activity reference of the given job.
        /// </summary>
        /// <typeparam name="T">The type of the job.</typeparam>
        /// <param name="obj">The job to consider.</param>
        /// <param name="reference">The activity reference to consider.</param>
        /// <returns>Returns the job with its activity reference set.</returns>
        public static T WithActivityReference<T>(
            this T obj,
            IBdoReference reference)
            where T : IBdoJob
        {
            if (obj != null)
            {
                obj.ActivityReference = reference;
            }
            return obj;
        }

        /// <summary>
        /// Sets the log of the given job.
        /// </summary>
        /// <typeparam name="T">The type of the job.</typeparam>
        /// <param name="obj">The job to consider.</param>
        /// <param name="log">The log to consider.</param>
        /// <returns>Returns the job with its log set.</returns>
        public static T WithLog<T>(
            this T obj,
            IBdoLog log)
            where T : IBdoJob
        {
            if (obj != null)
            {
                obj.Log = log;
            }
            return obj;
        }

        /// <summary>
        /// Sets the log reference of the given job.
        /// </summary>
        /// <typeparam name="T">The type of the job.</typeparam>
        /// <param name="obj">The job to consider.</param>
        /// <param name="reference">The log reference to consider.</param>
        /// <returns>Returns the job with its log reference set.</returns>
        public static T WithLogReference<T>(
            this T obj,
            IBdoReference reference)
            where T : IBdoJob
        {
            if (obj != null)
            {
                obj.LogReference = reference;
            }
            return obj;
        }

        /// <summary>
        /// Sets the input details of the given job.
        /// </summary>
        /// <typeparam name="T">The type of the job.</typeparam>
        /// <param name="obj">The job to consider.</param>
        /// <param name="inputDetail">The input details to consider.</param>
        /// <returns>Returns the job with its input details set.</returns>
        public static T WithInputs<T>(
            this T obj,
            IBdoMetaSet inputDetail)
            where T : IBdoJob
        {
            if (obj != null)
            {
                obj.InputDetail = inputDetail;
            }
            return obj;
        }

    }
}