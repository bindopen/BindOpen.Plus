namespace BindOpen.Bpm.Activities
{
    /// <summary>
    /// This class represents a sequence activity design.
    /// </summary>
    public interface IBdoSequence : IBdoActivity
    {
        /// <summary>
        /// The sequence kind of this instance.
        /// </summary>
        SequenceKinds SequenceKind { get; set; }
    }
}
