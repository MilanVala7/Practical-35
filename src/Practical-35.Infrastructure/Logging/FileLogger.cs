namespace Practical_35.Infrastructure.Logging;

/// <summary>
/// An <see cref="ILogger"/> implementation that appends log entries to a text file.
/// </summary>
public class FileLogger(string categoryName, string filePath) : ILogger
{
    private static readonly Lock _lock = new();

    /// <inheritdoc/>
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

    /// <inheritdoc/>
    public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Information;

    /// <inheritdoc/>
    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter)
    {
        if (!IsEnabled(logLevel)) return;

        var message = $"{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} [{logLevel}] {categoryName}: {formatter(state, exception)}";
        if (exception is not null)
            message += $"{Environment.NewLine}{exception}";

        lock (_lock)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
            File.AppendAllText(filePath, message + Environment.NewLine);
        }
    }
}
