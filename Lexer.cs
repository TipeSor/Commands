public class Lexer(string text)
{
    public readonly string Text = text;
    public int Position { get; private set; }
    private readonly Stack<int> Marks = new();

    public bool IsAtEnd => Position >= Text.Length;

    public void Save() => Marks.Push(Position);
    public void Restore() => Position = Marks.Pop();
    public void Commit() => Marks.Pop();

    public char Peek()
        => IsAtEnd ? '\0' : Text[Position];

    public char Advance()
        => IsAtEnd ? '\0' : Text[Position++];

    public bool Match(char expected)
    {
        if (Peek() != expected)
            return false;

        Position++;
        return true;
    }

    public bool Match(Predicate<char> predicate, out char c)
    {
        c = Peek();
        if (!predicate(c))
            return false;

        Position++;
        return true;
    }

    public bool Match(
        string str,
        StringComparison comparison = StringComparison.CurrentCulture)
    {
        if (Position + str.Length > Text.Length)
            return false;

        if (!Text.AsSpan(Position).StartsWith(str, comparison))
            return false;

        Position += str.Length;
        return true;
    }

    public ReadOnlySpan<char> While(Predicate<char> predicate)
    {
        int start = Position;
        while (Position < Text.Length && predicate(Text[Position]))
            Position++;
        return Text.AsSpan(start, Position - start);
    }

    public ReadOnlySpan<char> Until(Predicate<char> predicate)
    {
        int start = Position;
        while (Position < Text.Length && !predicate(Text[Position]))
            Position++;
        return Text.AsSpan(start, Position - start);
    }
}
