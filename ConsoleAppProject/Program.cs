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
        // Configuration sources, in override order: appsettings.json, appsettings.{Environment}.json,
        // user secrets (Development only), environment variables, command-line args.
        var builder = Host.CreateApplicationBuilder(args);

        var logging = builder.Configuration.GetSection(LoggingOptions.SectionName).Get<LoggingOptions>() ?? new();
        logging.FilePath = Path.GetFullPath(Path.Combine(logging.Directory, $"log-{DateTime.Now:yyyyMMdd-HHmmss}.txt"));

        builder.Services.AddSingleton(logging);
        builder.Services.AddSerilog(config =>
        {
            config.ReadFrom.Configuration(builder.Configuration);

            if (logging.ToConsole)
            {
                config.WriteTo.Console();
            }

            if (logging.ToFile)
            {
                config.WriteTo.File(logging.FilePath);
            }
        });

        builder.Services.AddApplicationServices(builder.Configuration);

        using var host = builder.Build();
        await host.Services.GetRequiredService<Application>().RunAsync();
    }
}
