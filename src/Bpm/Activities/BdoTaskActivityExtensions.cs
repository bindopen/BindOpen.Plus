using BindOpen.Data;
using BindOpen.Scoping;

namespace BindOpen.Bpm.Activities
{
    /// <summary>
    /// This class represents a activity kind extension.
    /// </summary>
    public static class BdoTaskActivityExtensions
    {
        /// <summary>
        /// Sets the data type of the given task activity.
        /// </summary>
        /// <typeparam name="T">The type of the task activity.</typeparam>
        /// <param name="dataTyped">The task activity to consider.</param>
        /// <param name="definitionUniqueName">The definition unique name to consider.</param>
        /// <returns>Returns the task activity with its data type set.</returns>
        public static T WithDataType<T>(this T dataTyped, string definitionUniqueName) where T : IBdoTaskActivity
        {
            if (dataTyped != null)
            {
                dataTyped.DataType = BdoData.NewDataType(BdoExtensionKinds.Task, definitionUniqueName);
            }

            return dataTyped;
        }

    }
}