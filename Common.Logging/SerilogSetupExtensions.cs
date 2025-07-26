using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Serilog;

namespace Common.Logging;

public static class SerilogSetupExtensions
{
    public static WebApplicationBuilder UseSerilogKafkaLogging(this WebApplicationBuilder builder, string applicationName)
    {
        var basePath = AppContext.BaseDirectory;
        builder.Configuration.AddJsonFile(Path.Combine(basePath, "appsettings.kafka.log.json"), optional: false, reloadOnChange: true);

        builder.Host.UseSerilog((context, services, configuration) =>
        {
            configuration
                .ReadFrom.Configuration(context.Configuration)
                .ReadFrom.Services(services)
                .Enrich.FromLogContext()
                .Enrich.WithMachineName()
                .Enrich.WithEnvironmentUserName()
                .Enrich.WithThreadId()
                .Enrich.WithProperty("Application", applicationName)
                .WriteTo.Console();
        });

        Log.Logger.Information($"{applicationName} logging initialized with Serilog.");

        return builder;
    }
}

