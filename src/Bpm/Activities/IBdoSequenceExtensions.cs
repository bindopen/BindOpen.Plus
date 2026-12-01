namespace BindOpen.Bpm.Activities
{
    /// <summary>
    /// This class represents a activity kind extension.
    /// </summary>
    public static class IBdoSequenceExtensions
    {
        /// <summary>
        /// Sets the parent of the given sequence.
        /// </summary>
        /// <typeparam name="T">The type of the sequence.</typeparam>
        /// <param name="seq">The sequence to consider.</param>
        /// <param name="parent">The parent to consider.</param>
        /// <returns>Returns the sequence with its parent set.</returns>
        public static T WithParent<T>(
            this T seq,
            IBdoSequence parent)
            where T : IBdoSequence
        {
            if (seq != null)
            {
                seq.Parent = parent;
            }

            return seq;
        }
    }
}