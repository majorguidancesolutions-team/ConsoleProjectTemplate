using ConsoleAppProject.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

namespace ConsoleAppProject;

public class Program
{
    public static async Task Main(string[] args)
    {
        // The builder loads configuration in this order (later sources override earlier ones):
        // appsettings.json, appsettings.{Environment}.json, user secrets (Development only),
        // environment variables, and command-line arguments.
        HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

        LoggingOptions loggingOptions = ReadLoggingOptions(builder.Configuration);
        Log.Logger = CreateLogger(builder.Configuration, loggingOptions);

        try
        {
            builder.Services.AddSerilog();
            builder.Services.AddSingleton(loggingOptions);
            ServiceRegistration.AddApplicationServices(builder.Services, builder.Configuration);

            using IHost host = builder.Build();

            Application app = host.Services.GetRequiredService<Application>();
            await app.RunAsync();
        }
        finally
        {
            // Make sure every log message is written before the program ends.
            Log.CloseAndFlush();
        }
    }

    private static LoggingOptions ReadLoggingOptions(IConfiguration configuration)
    {
        IConfigurationSection section = configuration.GetSection(LoggingOptions.SectionName);
        LoggingOptions? options = section.Get<LoggingOptions>();
        if (options == null)
        {
            options = new LoggingOptions();
        }

        string fileName = "log-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".txt";
        options.FilePath = Path.GetFullPath(Path.Combine(options.Directory, fileName));
        return options;
    }

    private static Serilog.ILogger CreateLogger(IConfiguration configuration, LoggingOptions options)
    {
        LoggerConfiguration loggerConfig = new LoggerConfiguration();

        // Minimum levels (and any extra sinks) come from the "Serilog" section of appsettings.json.
        loggerConfig.ReadFrom.Configuration(configuration);

        if (options.ToConsole)
        {
            loggerConfig.WriteTo.Console();
        }

        if (options.ToFile)
        {
            loggerConfig.WriteTo.File(options.FilePath);
        }

        return loggerConfig.CreateLogger();
    }
}
