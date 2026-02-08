Commands.Init();
while (true)
{
    Console.Write(">>> ");
    string line = Console.ReadLine() ?? string.Empty;
    Commands.Invoke(line);
}
