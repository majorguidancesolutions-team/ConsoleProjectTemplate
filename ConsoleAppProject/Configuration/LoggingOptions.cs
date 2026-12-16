namespace ConsoleAppProject.Configuration;

/// <summary>
/// Controls where Serilog writes, bound from the "AppLogging" configuration section.
/// Override from the environment with e.g. <c>AppLogging__ToFile=true</c>.
/// </summary>
/// <remarks>
/// Minimum levels and any extra sinks can also be set in the standard "Serilog" section.
/// </remarks>
public sealed class LoggingOptions
{
    public const string SectionName = "AppLogging";

    /// <summary>Write log events to the console. Off by default because it interleaves with menus.</summary>
    public bool ToConsole { get; set; }

    /// <summary>Write log events to a file in <see cref="Directory"/>.</summary>
    public bool ToFile { get; set; }

    /// <summary>Folder for log files. Relative paths resolve against the current directory.</summary>
    public string Directory { get; set; } = "logs";

    /// <summary>Full path of this run's log file. Set at startup.</summary>
    public string FilePath { get; set; } = string.Empty;
}
