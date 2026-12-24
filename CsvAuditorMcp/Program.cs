using CsvAuditor.Application.Interfaces;
using CsvAuditor.Application.Services;
using CsvAuditor.Infrastructure.Csv;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;


var builder = Host.CreateApplicationBuilder(
    new HostApplicationBuilderSettings
    {
        Args = args,
        ContentRootPath = AppContext.BaseDirectory
    });

builder.Logging.AddConsole(consoleLogOptions =>
{
    consoleLogOptions.LogToStandardErrorThreshold = LogLevel.Trace;
});

// Read configuration
var approvedDirectory = builder.Configuration["Statements:Directory"];

// Validate configuration
if(string.IsNullOrWhiteSpace(approvedDirectory) ||
   !Directory.Exists(approvedDirectory) || !Path.IsPathFullyQualified(approvedDirectory))
{
    throw new InvalidOperationException(
        "Invalid Statements:Directory configuration.");
}

// Infrastructure
builder.Services.AddSingleton<IStatementReader>(
    new CsvStatementReader(approvedDirectory));

// Application
builder.Services.AddTransient<
    IAuditorService, AuditorService>();

// MCP Server
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();
