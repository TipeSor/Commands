public static class Logger
{
    public static void Log(LogLevel level, object obj, string? format = null, IFormatProvider? formatProvider = null)
    {
        ConsoleColor bg = Console.BackgroundColor;
        ConsoleColor fg = Console.ForegroundColor;
        Console.BackgroundColor = ConsoleColor.Black;
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("[");
        Console.ForegroundColor = level switch
        {
            LogLevel.Info => ConsoleColor.Blue,
            LogLevel.Warning => ConsoleColor.Yellow,
            LogLevel.Error => ConsoleColor.DarkRed,
            _ => ConsoleColor.White,
        };
        Console.Write(level.ToString().ToUpperInvariant());
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write("]: ");
        Console.WriteLine(obj is IFormattable f ? f.ToString(format, formatProvider) : obj);
        Console.BackgroundColor = bg;
        Console.ForegroundColor = fg;
    }

    public static void LogInfo(object obj, string? format = null, IFormatProvider? formatProvider = null)
    {
        Log(LogLevel.Info, obj, format, formatProvider);
    }

    public static void LogWarning(object obj, string? format = null, IFormatProvider? formatProvider = null)
    {
        Log(LogLevel.Warning, obj, format, formatProvider);
    }

    public static void LogError(object obj, string? format = null, IFormatProvider? formatProvider = null)
    {
        Log(LogLevel.Error, obj, format, formatProvider);
    }
}

public enum LogLevel
{
    Info,
    Warning,
    Error,
}
