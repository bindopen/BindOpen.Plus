using BindOpen.Data.Helpers;
using BindOpen.Logging;
using BindOpen.Logging.Loggers;
using BindOpen.Scoping;
using BindOpen.Scoping.Script;

namespace BindOpen.Commands.Tests;

/// <summary>
/// Provides global test data.
/// </summary>
public static class SystemData
{
    /// <summary>
    /// Creates a new log.
    /// </summary>
    public static IBdoLog CreateLog() =>
        BdoLogging.NewLog()
            .WithLoggers(BdoLogging.NewLogger<BdoTraceLogger>());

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
                _appScope.LoadExtensions(q => q
                    .AddAssemblyFrom<OptionFake>());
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
            _workingFolder ??= (FileHelper.GetAppRootFolderPath() + @"temp\").ToPath();

            return _workingFolder;
        }
    }

    /// <summary>
    /// Gets or sets the global script interpreter.
    /// </summary>
    public static IBdoScriptInterpreter ScriptInterpreter
    {
        get
        {
            if (_scriptInterpreter == null)
            {
                _scriptInterpreter = Scope.Interpreter; ;
            }

            return _scriptInterpreter;
        }
    }
}