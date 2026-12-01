using BindOpen.Data;
using BindOpen.Data.Schema;
using System.Linq;

namespace BindOpen.Bpm.Activities
{
    /// <summary>
    /// This class represents a activity kind extension.
    /// </summary>
    public static class BdoSequenceExtensions
    {
        // Activities

        /// <summary>
        /// Sets the activities of the given sequence.
        /// </summary>
        /// <typeparam name="T">The type of the sequence.</typeparam>
        /// <param name="activity">The sequence to consider.</param>
        /// <param name="activities">The activities to consider.</param>
        /// <returns>Returns the sequence with its activities set.</returns>
        public static T WithActivities<T>(
            this T activity,
            params IBdoActivity[] activities)
            where T : IBdoSequence
        {
            if (activity == null) return default;

            activity._Children = BdoData.NewItemSet([.. activities.Select(q => q as IBdoSchema)]);

            return activity;
        }

        /// <summary>
        /// Adds the activities to the given sequence.
        /// </summary>
        /// <typeparam name="T">The type of the sequence.</typeparam>
        /// <param name="activity">The sequence to consider.</param>
        /// <param name="activities">The activities to consider.</param>
        /// <returns>Returns the sequence with its activities added.</returns>
        public static T AddActivities<T>(
            this T activity,
            params IBdoActivity[] activities)
            where T : class, IBdoSequence
        {
            if (activity == null) return default;

            activity?._Children.AddItems([.. activities.Select(q => q as IBdoSchema)]);

            return activity;
        }
    }
}