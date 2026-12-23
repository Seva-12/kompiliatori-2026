namespace Bahchi.Ast;

public static class LanguageFunctions
{
    public const string Main = "main";
    public const string Abs = "abs";
    public const string Min = "min";
    public const string Max = "max";
    public const string ReadDouble = "readDouble";
    public const string ToDouble = "toDouble";
    public const string ToInt = "toInt";

    public static bool IsMinMax(string? name)
    {
        return name is Min or Max;
    }

    public static bool IsReservedName(string? name)
    {
        return name is Main or Abs or ReadDouble or ToDouble or ToInt || IsMinMax(name);
    }
}