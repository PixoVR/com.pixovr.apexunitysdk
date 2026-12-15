using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace PixoVR.Apex
{
    /// <summary>
    /// Diagnostic logging for the Apex SDK.
    ///
    /// Every method is marked <see cref="ConditionalAttribute"/>, so unless the <c>PIXOVR_APEX_DEBUG</c>
    /// scripting define symbol is set (Project Settings > Player > Scripting Define Symbols) the compiler
    /// removes the calls entirely, including the evaluation of their arguments. Add the symbol when you
    /// need to debug the SDK; leave it out of release builds.
    /// </summary>
    internal static class ApexLog
    {
        public const string DefineSymbol = "PIXOVR_APEX_DEBUG";

        [Conditional(DefineSymbol)]
        public static void Log(string tag, object message)
        {
            Debug.unityLogger.Log(LogType.Log, tag, message);
        }

        [Conditional(DefineSymbol)]
        public static void Warning(string tag, object message)
        {
            Debug.unityLogger.Log(LogType.Warning, tag, message);
        }

        [Conditional(DefineSymbol)]
        public static void Error(string tag, object message)
        {
            Debug.unityLogger.Log(LogType.Error, tag, message);
        }
    }
}
