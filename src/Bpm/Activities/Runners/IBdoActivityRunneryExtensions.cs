using BindOpen.Bpm.Jobs;
using BindOpen.Data.Meta;

namespace BindOpen.Bpm.Activities
{
    /// <summary>
    /// This class represents a activity kind extension.
    /// </summary>
    public static class IBdoActivityRunneryExtensions
    {
        /// <summary>
        /// Sets the activity of the given runner.
        /// </summary>
        /// <typeparam name="T">The type of the runner.</typeparam>
        /// <param name="obj">The runner to consider.</param>
        /// <param name="activity">The activity to consider.</param>
        /// <returns>Returns the runner with its activity set.</returns>
        public static T WithActivity<T>(
            this T obj,
            IBdoActivity activity)
            where T : IBdoActivityRunner
        {
            if (obj != null)
            {
                obj.Activity = activity;
            }
            return obj;
        }

        /// <summary>
        /// Sets the parent of the given runner.
        /// </summary>
        /// <typeparam name="T">The type of the runner.</typeparam>
        /// <param name="obj">The runner to consider.</param>
        /// <param name="runner">The parent runner to consider.</param>
        /// <returns>Returns the runner with its parent set.</returns>
        public static T WithParent<T>(
            this T obj,
            IBdoJobRunner runner)
            where T : IBdoActivityRunner
        {
            if (obj != null)
            {
                obj.Parent = runner;
                runner?.Subscribe(obj);
            }
            return obj;
        }

        /// <summary>
        /// Sets the input details of the given runner.
        /// </summary>
        /// <typeparam name="T">The type of the runner.</typeparam>
        /// <param name="obj">The runner to consider.</param>
        /// <param name="inputDetail">The input details to consider.</param>
        /// <returns>Returns the runner with its input details set.</returns>
        public static T WithInputs<T>(
            this T obj,
            IBdoMetaSet inputDetail)
            where T : IBdoActivityRunner
        {
            if (obj != null)
            {
                obj.InputDetail = inputDetail;
            }
            return obj;
        }
    }
}