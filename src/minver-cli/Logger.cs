using MinVer.Lib;

namespace MinVer;

internal sealed class Logger(Verbosity verbosity) : ILogger
{
    public bool IsTraceEnabled => verbosity >= Verbosity.Trace;

    public bool IsDebugEnabled => verbosity >= Verbosity.Debug;

    public bool IsInfoEnabled => verbosity >= Verbosity.Info;

    public bool IsWarnEnabled => verbosity >= Verbosity.Warn;

    public bool Trace(string message) => IsTraceEnabled && Message(message);

    public bool Debug(string message) => IsDebugEnabled && Message(message);

    public bool Info(string message) => IsInfoEnabled && Message(message);

    public bool Warn(int code, string message) => IsWarnEnabled && Message($"warning : {message}");

    internal static void ErrorInvalidEnvVar(string name, string value, string validValueString) =>
        Error(validValueString.Length == 0
            ? $"Invalid environment variable '{name}' '{value}'."
            : $"Invalid environment variable '{name}' '{value}'. Valid values are {validValueString}");

    internal static void ErrorWorkDirDoesNotExist(string workDir) =>
        Error($"Working directory '{workDir}' does not exist.");

    internal static void ErrorInvalidAutoIncrement(string autoIncrement) =>
        Error($"Invalid auto increment '{autoIncrement}'. Valid values are {VersionPartExtensions.ValidValues}");

    internal static void ErrorInvalidMinMajorMinor(string minMajorMinor) =>
        Error($"Invalid minimum MAJOR.MINOR '{minMajorMinor}'. Valid values are {MajorMinor.ValidValues}");

    internal static void ErrorInvalidVerbosity(string verbosity) =>
        Error($"Invalid verbosity '{verbosity}'. Valid values are {VerbosityMap.ValidValues}.");

    internal static void ErrorNoGit(string message) =>
        Error(message);

    private static void Error(string message) => Message($"error : {message}");

    private static bool Message(string message)
    {
        if (message.Contains('\r', StringComparison.OrdinalIgnoreCase) || message.Contains('\n', StringComparison.OrdinalIgnoreCase))
        {
            var lines = message.Replace("\r\n", "\n", StringComparison.OrdinalIgnoreCase).Split('\r', '\n');
            message = string.Join($"{Environment.NewLine}MinVer: ", lines);
        }

        Console.Error.WriteLine($"MinVer: {message}");

        return true;
    }
}
