using System.Reflection;

internal static class Extentions
{
    public static string FullName(this MethodInfo m)
    {
        return string.Join(".", m.DeclaringType?.FullName ?? null, m.Name);
    }
}
