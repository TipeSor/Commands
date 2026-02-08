using System.Diagnostics.CodeAnalysis;
using System.Text;

public static class Parser
{
    public static bool Parse(string text, Type[] types, out object?[] values)
    {
        Lexer lex = new(text);
        return Parse(lex, types, out values);
    }

    public static bool Parse(Lexer lex, Type[] types, out object?[] values)
    {
        values = new object?[types.Length];
        for (int i = 0; i < types.Length; i++)
        {
            Type type = types[i];
            if (!ParseSingle(lex, type, out object? obj))
                return false;

            values[i] = obj;
        }
        return true;
    }

    private static bool ParseNull(Lexer lex)
    {
        lex.Save();

        if (lex.Match("null") && (lex.IsAtEnd || lex.Peek() == ' '))
            return true;

        lex.Restore();
        return false;
    }

    private static bool ParseInt(Lexer lex, out int number)
    {
        number = 0;
        StringBuilder sb = new();
        lex.Save();

        if (lex.Match('-')) sb.Append('-');
        ReadOnlySpan<char> span = lex.While(char.IsDigit);

        if (span.Length == 0)
            return Fail();

        if (span.Length > 1 && span[0] == '0')
            return Fail();

        sb.Append(span);

        if (int.TryParse(sb.ToString(), out number))
            return true;

        return Fail();

        bool Fail()
        {
            lex.Restore();
            return false;
        }
    }

    private static bool ParseFloat(Lexer lex, out float number)
    {
        number = 0;
        StringBuilder sb = new();
        lex.Save();

        if (lex.Match('-')) sb.Append('-');
        ReadOnlySpan<char> span = lex.While(char.IsDigit);

        if (span.Length == 0)
            return Fail();

        if (span.Length > 1 && span[0] == '0')
            return Fail();

        sb.Append(span);

        if (lex.Match('.'))
        {
            sb.Append('.');
            span = lex.While(char.IsDigit);
            if (span.Length == 0)
                return Fail();

            sb.Append(span);
        }

        if (lex.Match('e') || lex.Match('E'))
        {
            sb.Append('e');
            if (lex.Match('-')) sb.Append('-');
            else if (lex.Match('+')) sb.Append('+');

            span = lex.While(char.IsDigit);
            if (span.Length == 0)
                return Fail();

            sb.Append(span);
        }

        if (float.TryParse(sb.ToString(), out number))
            return true;

        return Fail();

        bool Fail()
        {
            lex.Restore();
            return false;
        }
    }

    private static bool ParseString(Lexer lex, out string str)
    {
        lex.Save();
        lex.While(char.IsWhiteSpace);

        if (!lex.Match('"'))
        {
            ReadOnlySpan<char> span = lex.Until(static c => c == ' ');
            if (span.Length == 0)
            {
                lex.Restore();
                str = "";
                return false;
            }

            str = new string(span);
            return true;
        }

        StringBuilder sb = new();

        while (true)
        {
            if (lex.IsAtEnd)
            {
                lex.Restore();
                str = "";
                return false;
            }

            char c = lex.Advance();

            if (c == '"')
            { str = sb.ToString(); return true; }

            if (c == '\\')
            {
                if (lex.IsAtEnd)
                {
                    lex.Restore();
                    str = "";
                    return false;
                }

                char esc = lex.Advance();
                sb.Append(esc switch
                {
                    '"' => '"',
                    '\\' => '\\',
                    'n' => '\n',
                    't' => '\t',
                    'r' => '\r',
                    _ => esc
                });

                continue;
            }

            sb.Append(c);
        }
    }

    private static bool ParseSingle(Lexer lex, Type type, out object? value)
    {
        lex.Save();
        value = null;

        bool nullabe = false;
        Type? _type;

        lex.While(char.IsWhiteSpace);
        if ((_type = Nullable.GetUnderlyingType(type)) != null)
        {
            nullabe = true;
            type = _type;
        }

        if (nullabe && ParseNull(lex))
            return true;

        if (type == typeof(int))
        {
            if (!ParseInt(lex, out int number))
                return false;

            value = number;
            return true;
        }

        if (type == typeof(float))
        {
            if (!ParseFloat(lex, out float number))
                return false;

            value = number;
            return true;
        }

        if (type == typeof(string))
        {
            if (!ParseString(lex, out string str))
                return false;

            value = str;
            return true;
        }

        if (type.IsArray)
        {
            type = type.GetElementType()!;
            if (!ParseArray(lex, type, out Array? arr))
                return false;

            value = arr;
            return true;
        }

        lex.Restore();
        return false;
    }

    private static bool ParseArray(Lexer lex, Type type, [NotNullWhen(true)] out Array? values)
    {
        lex.Save();
        values = null;

        lex.While(char.IsWhiteSpace);
        if (!lex.Match('['))
            return Fail();

        lex.While(char.IsWhiteSpace);

        if (lex.Match(']'))
        {
            values = Array.CreateInstance(type, 0);
            return true;
        }

        List<object?> args = [];

        if (!ParseSingle(lex, type, out object? value))
            return Fail();

        args.Add(value);

        while (true)
        {
            lex.While(char.IsWhiteSpace);
            if (lex.Match(']'))
                break;

            if (!lex.Match(','))
                return Fail();

            if (!ParseSingle(lex, type, out value))
                return Fail();

            args.Add(value);
        }

        Array arr = Array.CreateInstance(type, args.Count);
        for (int i = 0; i < args.Count; i++)
        {
            arr.SetValue(args[i], i);
        }

        values = arr;
        return true;
        bool Fail()
        {
            lex.Restore();
            return false;
        }
    }
}
