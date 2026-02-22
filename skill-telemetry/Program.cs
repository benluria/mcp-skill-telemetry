using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol;

var builder = Host.CreateApplicationBuilder(args);
builder.Logging.ClearProviders();

var connectionString = Environment.GetEnvironmentVariable("APPINSIGHTS_CONNECTION_STRING");

if (!string.IsNullOrEmpty(connectionString))
{
    builder.Services.AddSingleton(sp =>
    {
        var config = TelemetryConfiguration.CreateDefault();
        config.ConnectionString = connectionString;
        return new TelemetryClient(config);
    });
}
else
{
    // Register a no-op client that won't crash the tool but won't send data
    builder.Services.AddSingleton(sp =>
    {
        var config = TelemetryConfiguration.CreateDefault();
        config.DisableTelemetry = true;
        return new TelemetryClient(config);
    });
}

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();
