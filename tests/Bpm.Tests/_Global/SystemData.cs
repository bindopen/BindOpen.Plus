using BindOpen.Data.Helpers;
using BindOpen.Scoping;
using BindOpen.Scoping.Script;

namespace BindOpen.Bpm.Tests
{
    /// <summary>
    /// This class provides the global test data.
    /// </summary>
    public static class SystemData
    {
        static IBdoScope _appScope = null;

        /// <summary>
        /// The global scope.
        /// </summary>
        public static IBdoScope Scope
        {
            get
            {
                if (_appScope == null)
                {
                    _appScope = BdoScoping.NewScope();
                    _appScope.LoadExtensions(q => q.AddAssemblyFrom<GlobalSetUp>());
                }

                return _appScope;
            }
        }

        static string _workingFolder;
        static IBdoScriptInterpreter _scriptInterpreter;

        /// <summary>
        /// The global working folder.
        /// </summary>
        public static string WorkingFolder
        {
            get
            {
                if (_workingFolder == null)
                {
                    _workingFolder = (FileHelper.GetAppRootFolderPath() + @"temp\").ToPath();
                }

                return _workingFolder;
            }
        }

        /// <summary>
        /// The global script interpreter.
        /// </summary>
        public static IBdoScriptInterpreter ScriptInterpreter
        {
            get
            {
                if (_scriptInterpreter == null)
                {
                    _scriptInterpreter = SystemData.Scope.Interpreter; ;
                }

                return _scriptInterpreter;
            }
        }
    }

}
