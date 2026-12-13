namespace selaskar.Abstractions.Core.Exceptions;

/// <remarks>This exception isn't supposed to be nested into other exceptions. 
/// It should be handled at the boundary of the application.
/// For example, by a corresponding action filter in an ASP.NET application.
/// 
/// This typically holds unexpected exceptions, 
/// therefore, the embedded information shouldn't be exposed to the consumers of the application.
/// </remarks>
public sealed class BoundedException(string message, Exception inner) : Exception(message, inner)
{
}
