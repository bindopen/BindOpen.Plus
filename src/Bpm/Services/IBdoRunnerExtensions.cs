using BindOpen.Data.Meta;

namespace BindOpen.Bpm.Services
{
    /// <summary>
    /// This class represents a activity kind extension.
    /// </summary>
    public static class IBdoRunnerExtensions
    {
        /// <summary>
        /// Sets the variable set of the given runner.
        /// </summary>
        /// <typeparam name="T">The type of the runner.</typeparam>
        /// <param name="obj">The runner to consider.</param>
        /// <param name="set">The variable set to consider.</param>
        /// <returns>Returns the runner with its variable set set.</returns>
        public static T WithVariableSet<T>(
            this T obj,
            IBdoMetaSet set)
            where T : IBdoRunner
        {
            if (obj != null)
            {
                obj.VariableSet = set;
            }
            return obj;
        }
    }
}