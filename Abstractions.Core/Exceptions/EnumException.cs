namespace selaskar.Abstractions.Core.Exceptions;

public abstract class EnumException<T>(ExceptionSeverity severity, T error, string message, Exception? inner) : ExceptionBase(severity, message, inner)
    where T : Enum
{
    public EnumException(ExceptionSeverity severity, T error, string message) : this(severity, error, message, null)
    { }

    public EnumException(ExceptionSeverity severity, T error) : this(severity, error, error.ToString(), null)
    { }

    public T Error { get; } = error;
}
