using System.Runtime.CompilerServices;

public static class ConsoleEx
{
    public static void Log(
        object? value,
        string? format = null,
        IFormatProvider? formatProvider = null,
        [CallerArgumentExpression(nameof(value))] string? expr = null)
    {
        string s = value is IFormattable f
            ? f.ToString(format, formatProvider)
            : value == null
                ? "null"
                : value.ToString() ?? string.Empty;

        Console.WriteLine($"{expr}: {s}");
    }

    public static void WriteArray(Array array)
    {
        Inner(array);
        Console.WriteLine();

        static void Inner(Array array)
        {
            Console.Write("[");
            object?[] arr = [.. array];
            for (int i = 0; i < arr.Length; i++)
            {
                object? obj = arr[i];
                if (obj is object?[] a)
                    Inner(a);
                else
                    Console.Write(obj ?? "null");

                if (i < arr.Length - 1)
                    Console.Write(", ");
            }
            Console.Write("]");
        }
    }
}
