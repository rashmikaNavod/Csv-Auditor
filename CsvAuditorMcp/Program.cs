using CsvAuditor.Application.Interfaces;
using CsvAuditor.Application.Services;
using CsvAuditor.Infrastructure.Csv;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;


var builder = Host.CreateApplicationBuilder(args);

builder.Logging.AddConsole(consoleLogOptions =>
{
    consoleLogOptions.LogToStandardErrorThreshold = LogLevel.Trace;
});

builder.Services.AddSingleton
    <IStatementReader, CsvStatementReader>();

builder.Services.AddTransient
    <IAuditorService, AuditorService>();

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();
