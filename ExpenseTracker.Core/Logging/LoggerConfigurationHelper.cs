using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Extensions.Logging;

namespace ExpenseTracker.Core.Logging;

public static class LoggerConfigurationHelper
{
    private const string ContextPropertyName = "SourceContextName";
    private const string ContextPropertyExpression =
        "Substring(SourceContext, LastIndexOf(SourceContext, '.') + 1)";

    private const string OutputTemplate =
        "{Timestamp:HH:mm:ss} [{Level:u3}] ({SourceContextName}) {Message:lj} {Exception}{NewLine}";

    public static ILoggerProvider CreateLoggerProvider()
    {
        return new SerilogLoggerProvider();
    }

    public static ILoggerFactory CreateLoggerFactory()
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Verbose()
            .Enrich.FromLogContext()
            .Enrich.WithComputed(ContextPropertyName, ContextPropertyExpression)
            .WriteTo.Debug(outputTemplate: OutputTemplate)
            .CreateLogger();

        return new SerilogLoggerFactory();
    }
}
