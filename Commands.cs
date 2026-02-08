using System.Reflection;
using System.Text;

public class Commands
{
    private static readonly Dictionary<string, Command> commands = [];

    public static void Register(Type type)
    {
        BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

        MethodInfo[] methods = type.GetMethods(flags);

        foreach (MethodInfo m in methods)
        {
            CommandAttribute? attribute = m.GetCustomAttribute<CommandAttribute>();
            if (attribute == null)
                continue;

            if (m.IsPrivate)
            {
                Logger.LogWarning($"Command is not public: `{m.FullName()}`");
                continue;
            }

            if (!m.IsStatic)
            {
                Logger.LogError($"Command is not static: `{m.FullName()}`");
                continue;
            }

            if (attribute.Name.Any(char.IsWhiteSpace))
            {
                Logger.LogError($"Command name cannot contain whitespaces: `{m.FullName()}`");
                continue;
            }

            if (m.ReturnType != typeof(void))
            {
                Logger.LogError($"Command must return void: `{m.FullName()}`");
                continue;
            }

            Command command = new Command()
            {
                Name = attribute.Name,
                Help = attribute.Help,
                Method = m,
                Parameters = m.GetParameters()
            };

            if (!commands.TryAdd(command.Name, command))
            {
                Logger.LogWarning($"Duplicate command: `{command.Name}` (method: `{m.FullName()}`)");
                continue;
            }
            Logger.LogInfo($"Command registered: `{command.Name}` (method: `{m.FullName()}`)");
        }
    }

    public static void Init()
    {
        Register(typeof(Commands));
    }

    public static void Invoke(string text)
    {
        string name;

        Lexer lex = new(text);

        name = new string(lex.Until(char.IsWhiteSpace));
        lex.While(char.IsWhiteSpace);

        if (!commands.TryGetValue(name, out Command cmd))
        {
            Logger.LogWarning($"Command not found: {name}");
            return;
        }

        Type[] types = [.. cmd.Method.GetParameters().Select(static p => p.ParameterType)];

        if (types.Length == 0 && lex.IsAtEnd)
        {
            cmd.Method.Invoke(null, null);
            return;
        }

        if (!Parser.Parse(lex, types, out object?[] args))
        {
            Logger.LogError($"Invalid arguments");
            return;
        }

        lex.While(char.IsWhiteSpace);
        if (!lex.IsAtEnd)
        {
            Logger.LogError($"Too many argumnets");
            return;
        }

        cmd.Method.Invoke(null, args);
    }

    [Command("print", "prints text")]
    public static void Print(string text)
    {
        Console.WriteLine($"> {text}");
    }

    [Command("add", "outputs the sum of a and b")]
    public static void Add(int a, float b)
    {
        Console.WriteLine($"{a} + {b} = {a + b}");
    }

    [Command("test")]
    public static void Test(int[][] map)
    {
        for (int i = 0; i < map.Length; i++)
        {
            Console.Write(i == 0 ? "[" : " ");
            Console.Write($"[{string.Join(", ", map[i])}]");
            Console.WriteLine(i == map.Length - 1 ? "]" : ",");
        }
    }

    [Command("quit")]
    public static void Quit()
    {
        Environment.Exit(0);
    }

    [Command("help")]
    public static void Help(string command)
    {
        if (!commands.TryGetValue(command, out Command cmd))
        {
            Logger.LogError("Command `{command}` not found");
            return;
        }

        StringBuilder sb = new();
        sb.Append($"Command: `{cmd.Name}");
        foreach (ParameterInfo param in cmd.Parameters)
        {
            sb.Append($" [{Utils.GetCleanTypeName(param.ParameterType)} {param.Name}]");
        }
        sb.Append("`");

        if (!string.IsNullOrEmpty(cmd.Help))
        {
            sb.Append($"\nHelp: {cmd.Help}");
        }

        Console.WriteLine(sb.ToString());
    }

    private struct Command
    {
        public string Name;
        public string? Help;
        public MethodInfo Method;

        public ParameterInfo[] Parameters;
    }
}

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class CommandAttribute(string name, string? help = null) : Attribute
{
    public string Name = name;
    public string? Help = help;
}
