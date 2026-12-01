using BindOpen.Bpm.Activities;
using BindOpen.Data.Meta;
using BindOpen.Scoping.Script;

namespace BindOpen.Bpm
{
    /// <summary>
    /// This class represents an activity factory.
    /// </summary>
    public static partial class BdoScript_Bpm
    {
        /// <summary>
        /// Adds a new activity to the given parent.
        /// </summary>
        /// <param name="parent">The parent to consider.</param>
        /// <param name="name">The name to consider.</param>
        /// <returns>The created activity.</returns>
        public static BdoScriptword_Activity Activity(this ITBdoScriptword<IBdoSequence> parent, string name)
        {
            return BdoScript.To<BdoScriptword_Activity>(parent.Func<BdoScriptword_Activity>("activity", name));
        }

        /// <summary>
        /// Adds a new sequence to the given parent.
        /// </summary>
        /// <param name="parent">The parent to consider.</param>
        /// <param name="name">The name to consider.</param>
        /// <returns>The created sequence.</returns>
        public static BdoScriptword_Sequence Sequence(this ITBdoScriptword<IBdoSequence> parent, string name)
        {
            return BdoScript.To<BdoScriptword_Sequence>(parent.Func<IBdoSequence>("sequence", name));
        }


        /// <summary>
        /// Adds a new input to the given activity.
        /// </summary>
        /// <param name="parent">The parent to consider.</param>
        /// <param name="name">The name to consider.</param>
        /// <returns>The created input.</returns>
        public static ITBdoScriptword<IBdoMetaData> Input(this ITBdoScriptword<IBdoActivity> parent, string name)
        {
            return parent.Func<IBdoMetaData>("input", name);
        }

        /// <summary>
        /// Adds a new output to the given activity.
        /// </summary>
        /// <param name="parent">The parent to consider.</param>
        /// <param name="name">The name to consider.</param>
        /// <returns>The created output.</returns>
        public static ITBdoScriptword<IBdoMetaData> Output(this ITBdoScriptword<IBdoActivity> parent, string name)
        {
            return parent.Func<IBdoMetaData>("output", name);
        }

        /// <summary>
        /// Adds a new variable to the given activity.
        /// </summary>
        /// <param name="parent">The parent to consider.</param>
        /// <param name="name">The name to consider.</param>
        /// <returns>The created variable.</returns>
        public static ITBdoScriptword<IBdoMetaData> Variable(this ITBdoScriptword<IBdoActivity> parent, string name)
        {
            return parent.Func<IBdoMetaData>("variable", name);
        }
    }
}
