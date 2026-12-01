namespace BindOpen.Bpm.Activities
{
    /// <summary>
    /// This class represents a activity kind extension.
    /// </summary>
    public static class IBdoActivityExtensions
    {
        /// <summary>
        /// Sets the kind of the given activity.
        /// </summary>
        /// <typeparam name="T">The type of the activity.</typeparam>
        /// <param name="obj">The activity to consider.</param>
        /// <param name="kind">The activity kind to consider.</param>
        /// <returns>Returns the activity with its kind set.</returns>
        public static T WithKind<T>(
            this T obj,
            ActivityKinds kind)
            where T : IBdoActivity
        {
            if (obj != null)
            {
                obj.Kind = kind;
            }
            return obj;
        }

        /// <summary>
        /// Sets the maximum index of the given activity.
        /// </summary>
        /// <typeparam name="T">The type of the activity.</typeparam>
        /// <param name="obj">The activity to consider.</param>
        /// <param name="index">The maximum index to consider.</param>
        /// <returns>Returns the activity with its maximum index set.</returns>
        public static T WithMaximumIndex<T>(
            this T obj,
            float index)
            where T : IBdoActivity
        {
            if (obj != null)
            {
                obj.MaximumIndex = index;
            }
            return obj;
        }
    }
}