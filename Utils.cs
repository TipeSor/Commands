public static class Utils
{
    public static string GetCleanTypeName(Type type)
    {
        if (type.IsGenericType)
        {
            string genericBase = type.Name[..type.Name.IndexOf('`')];
            string genericArgs = string.Join(", ", type.GetGenericArguments().Select(GetCleanTypeName));
            return $"{genericBase}<{genericArgs}>";
        }

        return type.Name;
    }
}
