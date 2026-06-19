namespace Practical_35.Infrastructure.Logging;

/// <summary>
/// An <see cref="ILoggerProvider"/> that creates <see cref="FileLogger"/> instances writing to a shared file path.
/// </summary>
public class FileLoggerProvider(string filePath) : ILoggerProvider
{
    /// <inheritdoc/>
    public ILogger CreateLogger(string categoryName) => new FileLogger(categoryName, filePath);

    /// <inheritdoc/>
    public void Dispose() { }
}
