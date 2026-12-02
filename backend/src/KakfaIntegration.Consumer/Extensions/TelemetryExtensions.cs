using System.Diagnostics;
using System.Reflection;
using KafkaIntegration.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using Serilog.Core;
using Serilog.Events;

namespace KakfaIntegration.Consumer.Extensions;

public static class TelemetryExtensions
{
    public static HostApplicationBuilder AddTelemetry(this HostApplicationBuilder builder)
    {
        builder.Services.AddTelemetries();

        var sp = builder.Services.BuildServiceProvider();
        var settings = sp.GetRequiredService<IOptions<AppSettings>>().Value.Telemetry;

        var serviceName = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyTitleAttribute>()!.Title ?? "Unknown Service";
        var serviceVersion = Assembly.GetExecutingAssembly().GetName().Version?.ToString();
        var endpoint = settings.Endpoint;

        var activitySource = new ActivitySource(serviceName);
        builder.Services.AddSingleton(activitySource);

        void configureResource(ResourceBuilder r) => r.AddService(
            serviceName: serviceName,
            serviceVersion: serviceVersion,
            serviceInstanceId: Environment.MachineName);

        builder.Services.AddSerilog((serviceProvider, loggerConfiguration) =>
        {
            var settings = serviceProvider
                .GetRequiredService<IOptions<AppSettings>>()
                .Value.Telemetry;

            loggerConfiguration.MinimumLevel.Is(GetLogLevel(settings.MinimumLevel))
                .MinimumLevel.ControlledBy(new LoggingLevelSwitch(GetLogLevel(settings.MinimumLevel)))
                .Enrich.FromLogContext()
                .Enrich.WithProperty("ServiceName", serviceName)
                .Enrich.WithProperty("ServiceVersion", serviceVersion)
                .Enrich.WithProperty("Environment", builder.Environment.EnvironmentName)
                .Enrich.WithProperty("HostName", Environment.MachineName)
                .Enrich.With(new OpenTelemetryEnricher(serviceProvider.GetRequiredService<IHttpContextAccessor>()))
                .WriteTo.OpenTelemetry(options =>
                {
                    options.Endpoint = endpoint;
                    options.Protocol = Serilog.Sinks.OpenTelemetry.OtlpProtocol.Grpc;
                    options.ResourceAttributes = new Dictionary<string, object>
                    {
                        ["service.name"] = serviceName
                    };
                })
                .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {SourceContext} - {Message:lj}{NewLine}{Exception}");
        });

        builder.Services.AddOpenTelemetry()
            .WithTracing(tracerProviderBuilder =>
                tracerProviderBuilder
                    .AddSource(serviceName)
                    .AddSource("Silverback*")
                    .ConfigureResource(configureResource)
                    .AddAspNetCoreInstrumentation()
                    .AddOtlpExporter(options =>
                    {
                        options.Endpoint = new Uri(endpoint);
                        options.Protocol = OtlpExportProtocol.Grpc;
                    }))
            .WithMetrics(metricsProviderBuilder =>
                metricsProviderBuilder
                    .AddAspNetCoreInstrumentation()
                    .ConfigureResource(configureResource)
                    .AddMeter(serviceName)
                    .AddMeter("Microsoft.AspNetCore.Http")
                    .AddMeter("Microsoft.AspNetCore.Hosting")
                    .AddMeter("Microsoft.AspNetCore.Server.Kestrel")
                    .AddMeter("Microsoft.Data.SqlClient")
                    .AddMeter("Microsoft.EntityFrameworkCore")
                    .AddOtlpExporter(options =>
                    {
                        options.Endpoint = new Uri(endpoint);
                        options.Protocol = OtlpExportProtocol.Grpc;
                    }));

        return builder;
    }

    private static LogEventLevel GetLogLevel(string minimumLevel)
    {
        var nivel = minimumLevel.ToUpperInvariant();

        return nivel switch
        {
            "VERBOSE" => LogEventLevel.Verbose,
            "DEBUG" => LogEventLevel.Debug,
            "INFORMATION" => LogEventLevel.Information,
            "WARNING" => LogEventLevel.Warning,
            "ERROR" => LogEventLevel.Error,
            "FATAL" => LogEventLevel.Fatal,
            _ => LogEventLevel.Information,
        };
    }

    private static IServiceCollection AddTelemetries(this IServiceCollection services)
    {
        // services.AddScoped<ConfirmEmailTelemetry>();

        return services;
    }
}