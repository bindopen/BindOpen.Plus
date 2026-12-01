namespace BindOpen.Databases;
    /// <summary>
    /// This interface defines a database model builder.
    /// </summary>
    public interface IBdoDbModelBuilder
    {
        /// <summary>
        /// Raises an event that is called when the model is being created.
        /// </summary>
        void OnCreating();
    }
