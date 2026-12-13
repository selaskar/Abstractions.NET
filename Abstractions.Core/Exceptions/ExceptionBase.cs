using Microsoft.Extensions.Logging;

namespace selaskar.Abstractions.Core.Exceptions;

public abstract class ExceptionBase(ExceptionSeverity severity, string message, Exception? inner) : Exception(message, inner)
{
    public ExceptionBase(string message, ExceptionSeverity severity) : this(severity, message, null)
    {
    }

    public ExceptionSeverity Severity { get; } = severity;

    public LogLevel ToSuggestedLogLevel()
    {
        return Severity switch
        {
            ExceptionSeverity.Information => LogLevel.Information,
            ExceptionSeverity.Error => LogLevel.Error,
            _ => LogLevel.Critical,
        };
    }
}

public enum ExceptionSeverity
{
    Information,
    Error
}
