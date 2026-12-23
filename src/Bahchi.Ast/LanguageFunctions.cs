namespace Bahchi.Ast;

public static class LanguageFunctions
{
    public const string Main = "main";
    public const string Abs = "abs";
    public const string Min = "min";
    public const string Max = "max";

    public static bool IsMinMax(string? name)
    {
        return name is Min or Max;
    }

    public static bool IsReservedName(string? name)
    {
        return name == Main || name == Abs || IsMinMax(name);
    }
}